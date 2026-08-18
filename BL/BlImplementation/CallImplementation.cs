namespace BlImplementation;
using Helpers;
using System.Collections.Generic;
using System.Net;

internal class CallImplementation: BlApi.ICall
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

    /// <summary>
    /// a function that adds a call to the system
    /// </summary>
    /// <param name="call"> a Call object</param>
    /// <exception cref="BO.BlWrongInputException">thrown when there is an issue with the input data for the call.</exception>
    public void AddCall(BO.Call call)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        try
        {
            CallManager.InputIntegrity(call);
        }
        catch (Exception ex)
        {
            throw new BO.BlWrongInputException(ex.Message);
        }
        // coordinates 0 means that they are not set yet
        call.Latitude = 0;
        call.Longitude = 0;
        DO.Call doCall = CallManager.FromBoCallToDoCall(call);
        lock (AdminManager.BlMutex)
            _dal.Call.Create(doCall);
        CallManager.Observers.NotifyListUpdated(); //stage 5
        IEnumerable<DO.Call> updateCoordinates;
        lock (AdminManager.BlMutex)
            updateCoordinates = _dal.Call.ReadAll();
        doCall = updateCoordinates.LastOrDefault()!;
        _ = CallManager.UpdateCoordinatesForCallAddressAsync(doCall);
    }

    /// <summary>
    /// a function that returns the details of a call
    /// </summary>
    /// <param name="id"> id of a call</param>
    /// <returns> Call object</returns>
    /// <exception cref="BO.BlDoesNotExistException">thrown when there is not a call with the given id</exception>
    public BO.Call CallDetails(int id)
    {
        DO.Call call;
        lock (AdminManager.BlMutex)
            call = _dal.Call.Read(id) ?? throw new BO.BlDoesNotExistException($"Call with ID={id} does Not exist");
        return CallManager.FromDoCallToBoCall(call);
        
           
    }
    /// <summary>
    /// a method of requesting a list of calls
    /// </summary>
    /// <param name="filter">filter to the list by the properties of CallInList object</param>
    /// <param name="value">  the value that the specified property should match</param>
    /// <param name="sort">sort value to the list of CallInList object's properties</param>
    /// <returns>a filtered and sorted list of calls</returns>
    public IEnumerable<BO.CallInList> CallsList(BO.CallInListProp? filter = null, object? value = null, BO.CallInListProp? sort = null)
    {
        IEnumerable<BO.CallInList> requiredList;
        lock (AdminManager.BlMutex)
        {
            requiredList = from call in _dal.Call.ReadAll()
                               select CallManager.FromDoCallToBoCallInList(call);
            if (filter != BO.CallInListProp.None /*is not null*/ && value is not null)
            {
                switch (filter)
                {
                    case BO.CallInListProp.CallType:
                        if (Enum.TryParse(typeof(BO.CallType), value.ToString(), out var result1))
                            requiredList = requiredList.Where(c => c.CallType == (BO.CallType)result1);
                        break;
                    case BO.CallInListProp.CallStatus:
                        if (Enum.TryParse(typeof(BO.CallStatus), value.ToString(), out var result2))
                            requiredList = requiredList.Where(c => c.CallStatus == (BO.CallStatus)result2);
                        break;
                    default:
                        break;
                }
            }
            requiredList = sort switch
            {
                BO.CallInListProp.AssignmentId => requiredList.OrderBy(c => c.AssignmentId),
                BO.CallInListProp.CallId => requiredList.OrderBy(c => c.CallId),
                BO.CallInListProp.CallType => requiredList.OrderBy(c => c.CallType),
                BO.CallInListProp.CallStatus => requiredList.OrderBy(c => c.CallStatus),
                BO.CallInListProp.Open => requiredList.OrderBy(c => c.Open),
                BO.CallInListProp.TimeLeft => requiredList.OrderBy(c => c.TimeLeft),
                BO.CallInListProp.LastVolunteer => requiredList.OrderBy(c => c.LastVolunteer),
                BO.CallInListProp.TotalTime => requiredList.OrderBy(c => c.TotalTime),
                BO.CallInListProp.TotalAssignments => requiredList.OrderBy(c => c.TotalAssignments),
                _ => requiredList.OrderBy(c => c.AssignmentId),
            };
            
        }
        return requiredList;
    }

    /// <summary>
    /// A method that cancels a call
    /// </summary>
    /// <param name="VolunteerId"> Id of the requester for the annulment</param>
    /// <param name="AssignmentId">The assignment number of the call currently being processed that he wants to cancel</param>
    /// <exception cref="BO.BlNotAuthorized">The applicant is not a manager or the volunteer on whom the assignment is registered</exception>
    /// <exception cref="BO.BlDoesNotExistException"> The assignment isn't exist</exception>
    public void CancelCall(int volunteerId, int assignmentId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        CallManager.CancelCall(volunteerId, assignmentId);
    }

    /// <summary>
    /// A method that assigns a call to a volunteer
    /// </summary>
    /// <param name="volunteerId">Id of the requester for the annulment</param>
    /// <param name="callId">The number of the call he wants to handle</param>
    /// <exception cref="BO.BlNotAuthorized">When the desired reading does not meet the required conditions</exception>
    /// <exception cref="BO.BlDoesNotExistException">When the desired reading does not exist</exception>
    public void ChooseCall(int volunteerId, int callId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        CallManager.ChooseCall(volunteerId, callId);
    }

    /// <summary>
    /// A method that closes a call
    /// </summary>
    /// <param name="volunteerId">volunteer id</param>
    /// <param name="assignmentId">The assignment number of the call on which he wants to report the end of treatment</param>
    /// <exception cref="BO.BlNotAuthorized">The applicant is not the volunteer on whom the assignment is registered</exception>
    /// <exception cref="BO.BlDoesNotExistException">The call is not exist</exception>
    public void CloseCall(int volunteerId, int assignmentId)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        CallManager.CloseCall(volunteerId, assignmentId);
    }

    /// <summary>
    /// A method that returns a list of closed calls
    /// </summary>
    /// <param name="id">Volunteer id</param>
    /// <param name="filter">A type of call to filter the list</param>
    /// <param name="sort">A ClosedCallInList property to sort the list by </param>
    /// <returns>Returns a sorted collection of logical ClosedCallInList data entity</returns>
    /// <exception cref="BO.BlDoesNotExistException"></exception>
    public IEnumerable<BO.ClosedCallInList> ClosedCallsInList(int id, BO.CallType? filter = null, BO.ClosedCallInListProp? sort = null)
    {
        var result = CallManager.GetClosedCallsList(id);
        if (result is null)
            throw new BO.BlDoesNotExistException("No closed calls");
        result = filter switch
        {
            BO.CallType.Babysitting => result.Where(c => c.CallType == BO.CallType.Babysitting),
            BO.CallType.Laundry => result.Where(c => c.CallType == BO.CallType.Laundry),
            BO.CallType.Ironing => result.Where(c => c.CallType == BO.CallType.Ironing),
            BO.CallType.GroceryShopping => result.Where(c => c.CallType == BO.CallType.GroceryShopping),
            BO.CallType.Cooking => result.Where(c => c.CallType == BO.CallType.Cooking),
            BO.CallType.Cleaning => result.Where(c => c.CallType == BO.CallType.Cleaning),
            BO.CallType.Transportation => result.Where(c => c.CallType == BO.CallType.Transportation),
            _ => result
        };
        result = sort switch
        {
            BO.ClosedCallInListProp.Id => result.OrderBy(c => c.Id),
            BO.ClosedCallInListProp.CallType => result.OrderBy(c => c.CallType),
            BO.ClosedCallInListProp.FullAdress => result.OrderBy(c => c.FullAddress),
            BO.ClosedCallInListProp.OpenTime => result.OrderBy(c => c.OpenTime),
            BO.ClosedCallInListProp.StartTime => result.OrderBy(c => c.StartTime),
            BO.ClosedCallInListProp.EndTime => result.OrderBy(c => c.EndTime),
            BO.ClosedCallInListProp.AssignmentEnd => result.OrderBy(c => c.AssignmentEnd),
            _ => result.OrderBy(c => c.Id)

        };
        return result;

    }

    /// <summary>
    /// A method that deletes a call
    /// </summary>
    /// <param name="id">Call id</param>
    /// <exception cref="BO.BlDeletionImpossible">The call is not open or the call has been assigned</exception>
    /// <exception cref="BO.BlDoesNotExistException">The call is not exist</exception>
    public void DeleteCall(int id)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        if (!CallManager.CanBeDeleted(id))
            throw new BO.BlDeletionImpossible("Call can't be deleted");
        try
        {
            lock (AdminManager.BlMutex)
                _dal.Call.Delete(id);
            CallManager.Observers.NotifyListUpdated(); //stage 5
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Call with ID={id} does Not exist", ex);
        }
    }

    /// <summary>
    /// A method that returns a list of open calls
    /// </summary>
    /// <param name="id">A volunteer's ID value - for which the list of open readings for selection and their distance from his current distance are returned</param>
    /// <param name="filter">A type of call to filter the list</param>
    /// <param name="sort">A OpenCallInList property to sort the list by</param>
    /// <returns>Returns a sorted collection of OpenCallInList logical data entity that includes the distance of each read from the volunteer</returns>
    /// <exception cref="BO.BlDoesNotExistException"></exception>
    public IEnumerable<BO.OpenCallInList> OpenCallsInList(int id, BO.CallType? filter = null, BO.OpenCallInListProp? sort = null)
    {
        var result = CallManager.GetOpenCallsList(id);
        if (result is null)
            throw new BO.BlDoesNotExistException("No open calls for this volunteer");
        result = filter switch
        {
            BO.CallType.Babysitting => result.Where(c => c.CallType == BO.CallType.Babysitting),
            BO.CallType.Laundry => result.Where(c => c.CallType == BO.CallType.Laundry),
            BO.CallType.Ironing => result.Where(c => c.CallType == BO.CallType.Ironing),
            BO.CallType.GroceryShopping => result.Where(c => c.CallType == BO.CallType.GroceryShopping),
            BO.CallType.Cooking => result.Where(c => c.CallType == BO.CallType.Cooking),
            BO.CallType.Cleaning => result.Where(c => c.CallType == BO.CallType.Cleaning),
            BO.CallType.Transportation => result.Where(c => c.CallType == BO.CallType.Transportation),
            _ => result
        };
        result = sort switch
        {
            BO.OpenCallInListProp.CallId => result.OrderBy(c => c.CallId),
            BO.OpenCallInListProp.CallType => result.OrderBy(c => c.CallType),
            BO.OpenCallInListProp.OpenTime => result.OrderBy(c => c.OpenTime),
            BO.OpenCallInListProp.MaxEnd => result.OrderBy(c => c.MaxEnd),
            BO.OpenCallInListProp.Distance => result.OrderBy(c => c.Distance),
            _ => result.OrderBy(c => c.CallId)
        };
        return result;
    }

    /// <summary>
    /// A method that returns the number of calls by status
    /// </summary>
    /// <returns> An array of quantities according to the reading status</returns>
    public int[] QuantityByStatus()
    {
        int[] result = new int[6];
        lock (AdminManager.BlMutex)
        {
            var callStatuses = from call in _dal.Call.ReadAll()
                               group call by (int)CallManager.GetCallStatus(call.Id) into g
                               select new { Status = g.Key, Amount = g.Count() };
            foreach (var callStatus in callStatuses)
                result[(int)callStatus.Status] = callStatus.Amount;
        }
        return result;
    }

    /// <summary>
    /// A method that updates a call
    /// </summary>
    /// <param name="call">BO.Call object full of values</param>
    /// <exception cref="BO.BlWrongInputException">Call's values ​​are not correct</exception>
    /// <exception cref="BO.BlDoesNotExistException">The call isn't exist</exception>
    public void UpdateCall(BO.Call call)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        try 
        {
            CallManager.InputIntegrity(call);
        }
        catch (Exception ex)
        {
            throw new BO.BlWrongInputException(ex.Message);
        }
        // coordinates 0 means that they are not set yet
        call.Latitude = 0;
        call.Longitude = 0;
        DO.Call doCall = CallManager.FromBoCallToDoCall(call);
        try
        {
            lock (AdminManager.BlMutex)
                _dal.Call.Update(doCall);
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Call with ID={doCall.Id} does Not exist", ex);
        }
        CallManager.Observers.NotifyListUpdated(); //stage 5
        CallManager.Observers.NotifyItemUpdated(doCall.Id); //stage 5
        _ = CallManager.UpdateCoordinatesForCallAddressAsync(doCall);


    }
    /// <summary>
    /// return the last assignment of a call
    /// </summary>
    public int? GetLastAssign(int callId)
    {
        return CallManager.GetLastAssignment(callId);
    }
    public string GetMapImageWithRoutes(string origin, string destination)
    {
        return Tools.GetMapImageWithRoutes(origin, destination);
    }
    public string MapWithOpenCalls(int volunteerId)
    {
        DO.Volunteer? volunteer;
        string? volunteerAddress;
        IEnumerable<BO.OpenCallInList>? openCalls;
        lock (AdminManager.BlMutex)
        {
            volunteer = _dal.Volunteer.Read(volunteerId);
            volunteerAddress = volunteer?.Address ?? throw new BO.BlDoesNotExistException("Volunteer does not exist");
            openCalls = CallManager.GetOpenCallsList(volunteerId);
        }
        return Tools.MapWithOpenCalls(volunteerAddress, CallManager.OpenCallsAddresses(openCalls));    
    }


    #region Stage 5
    public void AddObserver(Action listObserver) =>
    CallManager.Observers.AddListObserver(listObserver); //stage 5
    public void AddObserver(int id, Action observer) =>
    CallManager.Observers.AddObserver(id, observer); //stage 5
    public void RemoveObserver(Action listObserver) =>
    CallManager.Observers.RemoveListObserver(listObserver); //stage 5
    public void RemoveObserver(int id, Action observer) =>
    CallManager.Observers.RemoveObserver(id, observer); //stage 5
    #endregion Stage 5
}
