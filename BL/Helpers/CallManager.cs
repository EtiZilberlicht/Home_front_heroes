using BO;
using DalApi;
using DO;
using System.Reflection.Metadata.Ecma335;

namespace Helpers;

internal static class CallManager
{
    private static IDal s_dal = Factory.Get;
    internal static ObserverManager Observers = new(); //stage 5
    /// <summary>
    /// Returns the status of a call
    /// </summary>
    /// <param name="callId"></param>
    /// <returns></returns>
    /// <exception cref="BO.BlDoesNotExistException"></exception>
    internal static BO.CallStatus GetCallStatus(int callId)
    {
        DO.Call? call;
        DO.Assignment? assignment;
        lock (AdminManager.BlMutex)
        {
            call = s_dal.Call.Read(callId) ?? throw new BO.BlDoesNotExistException($"Call with {callId} does not exist");// זריקה שלא תפסנו
            assignment = s_dal.Assignment.ReadAll().LastOrDefault(c => c.CallId == callId);
        }
        BO.CallStatus status = BO.CallStatus.Open;
        if (assignment != null)
        {
            if (assignment.AssignmentEnd != null)
            {
                if (assignment.AssignmentEnd == DO.AssignmentEnd.ExpiredCanceled)
                    status = BO.CallStatus.Expired;
                else if (assignment.AssignmentEnd == DO.AssignmentEnd.Completed)
                    status = BO.CallStatus.Closed;
            }
            else if (assignment.Start <= AdminManager.Now)
            {
                status = BO.CallStatus.InHandling;
                if (call.MaxEnd != null && AdminManager.Now > call.MaxEnd - s_dal.Config.RiskRange)
                    status = BO.CallStatus.InHandlingAtRisk;
            }
        }
        lock (AdminManager.BlMutex)
            if (call.MaxEnd != null && AdminManager.Now > call.MaxEnd - s_dal.Config.RiskRange && status == BO.CallStatus.Open)
                status = BO.CallStatus.OpenAtRisk;
        return status;
        
    }
    /// <summary>
    /// Updates the status of expired calls
    /// </summary>
    internal static void UpdateExpiredCalls()
    {
        
        List<int> callIds = new List<int>();
        IEnumerable<DO.Call> expiredCalls;
        DO.Assignment? assignment;
        lock (AdminManager.BlMutex)
        {
            expiredCalls = from call in s_dal.Call.ReadAll()
                           where call.MaxEnd is null ? false : call.MaxEnd < AdminManager.Now
                           select call;
            
        }
        expiredCalls = expiredCalls.ToList();
        foreach (var call in expiredCalls)// A necessary foreach loop in order to distinguish between creation and update
        {
            lock (AdminManager.BlMutex) lock (AdminManager.BlMutex)
                    assignment = s_dal.Assignment.ReadAll().LastOrDefault(c => c.CallId == call.Id);
            var status = GetCallStatus(call.Id);
            if (status == BO.CallStatus.Open || status == BO.CallStatus.OpenAtRisk) // If there is no assignment and the call is open
            {
                lock (AdminManager.BlMutex)
                    s_dal.Assignment.Create(new DO.Assignment
                        (
                            0,
                            call.Id,
                            0,//defalut value for volunteer id
                            AdminManager.Now,
                            AdminManager.Now,
                            DO.AssignmentEnd.ExpiredCanceled
                        ));
                callIds.Add(call.Id);
            }
            else
            {
                if (assignment!.AssignmentEnd is null) // no option that is not open/openat risk without assignment
                {
                    lock (AdminManager.BlMutex)
                        s_dal.Assignment.Update(assignment with { End = AdminManager.Now, AssignmentEnd = DO.AssignmentEnd.ExpiredCanceled });
                    callIds.Add(call.Id);
                }
            }
        }
        
        if(callIds.Count()!=0)
        {
            Observers.NotifyListUpdated(); //stage 5
            VolunteerManager.Observers.NotifyListUpdated(); //stage 5
            foreach (var callId in callIds)
            {
                Observers.NotifyItemUpdated(callId); 
            }
        }
        
    }
    /// <summary>
    /// Returns the id of the last assignment of a call
    /// </summary>
    /// <param name="callId"></param>
    /// <returns></returns>
    internal static int? GetLastAssignment(int callId)
    {
        DO.Assignment? assignment;
        lock (AdminManager.BlMutex)
            assignment = s_dal.Assignment.ReadAll(s => s.CallId == callId).LastOrDefault();
        if (assignment is null)
            return null;
        return assignment.Id;
            
    }
    /// <summary>
    /// Returns the end time of the last assignment of a call
    /// </summary>
    /// <param name="callId"></param>
    /// <returns></returns>
    internal static DateTime? GetLastAssignmentEnd(int callId)
    {
        var assignmentId = GetLastAssignment(callId);
        DO.Assignment? assignment;
        if (assignmentId != null)
        {
            lock (AdminManager.BlMutex) lock (AdminManager.BlMutex)
                assignment = s_dal.Assignment.Read((int)assignmentId);
            if (assignment != null)
                return assignment.End;      
        }
        return null;
    }
    /// <summary>
    /// Returns the total number of assignments of a call
    /// </summary>
    /// <param name="callId"></param>
    /// <returns></returns>
    internal static int GetTotalAssignments(int callId)
    {
        int count;
        lock (AdminManager.BlMutex) 
            count= s_dal.Assignment.ReadAll(s => s.CallId == callId).Count();
        return count;
    }
    /// <summary>
    /// Returns the name of the last volunteer of a call
    /// </summary>
    /// <param name="assignmentId"></param>
    /// <returns></returns>
    internal static string? GetLastVounteer(int? assignmentId)
    {
        if (assignmentId == null) return null;
        DO.Assignment? lastAssignment;
        string? volunteerName;
        lock (AdminManager.BlMutex)
             lastAssignment = s_dal.Assignment.ReadAll(a => a.Id == assignmentId).LastOrDefault();
        if (lastAssignment is not null && lastAssignment.VolunteerId != 0)
        {
            lock (AdminManager.BlMutex)
                volunteerName = s_dal.Volunteer.Read(lastAssignment.VolunteerId)!.Name; // There is no need to check if the volunteer exists, because the assignment does not exist without an existing volunteer
            return volunteerName;
        }
        return null;
    }
    /// <summary>
    /// Converts a DO.Call to a BO.CallInList
    /// </summary>
    /// <param name="call"></param>
    /// <returns></returns>
    internal static BO.CallInList FromDoCallToBoCallInList(DO.Call call)
    {
        var end = GetLastAssignmentEnd(call.Id);
        return new BO.CallInList
        {
            AssignmentId = GetLastAssignment(call.Id),
            CallId = call.Id,
            CallType = (BO.CallType)call.CallType,
            Open = call.Open,
            TimeLeft = call.MaxEnd < AdminManager.Now ? null : call.MaxEnd - AdminManager.Now,
            LastVolunteer = GetLastVounteer(GetLastAssignment(call.Id)),
            TotalTime = end is not null? end - call.Open : null,
            CallStatus = GetCallStatus(call.Id),
            TotalAssignments = GetTotalAssignments(call.Id)
        };
    }
    /// <summary>
    /// Converts a DO.Call to a BO.CallAssignInList
    /// </summary>
    /// <param name="call"></param>
    /// <returns></returns>
    internal static List<BO.CallAssignInList>? FromDoCallToBoCallAssignList(DO.Call call)
    {
        IEnumerable<BO.CallAssignInList> result;
        lock (AdminManager.BlMutex)
        {
            result = from assignment in s_dal.Assignment.ReadAll(a => a.CallId == call.Id)
                         let volunteer = s_dal.Volunteer.Read(assignment.VolunteerId)
                         select new BO.CallAssignInList
                         {
                             VolunteerId = assignment.VolunteerId,
                             VolunteerName = volunteer is null ? null : volunteer.Name,
                             Start = assignment.Start,
                             End = assignment.End,
                             EndType = (BO.AssignmentEnd?)assignment.AssignmentEnd
                         };
        }
        return result.ToList();
        
    }
    /// <summary>
    /// Converts a DO.Call to a BO.Call
    /// </summary>
    /// <param name="call"></param>
    /// <returns></returns>
    internal static BO.Call FromDoCallToBoCall(DO.Call call)
    {
        return new BO.Call
        {
            CallId = call.Id,
            CallType = (BO.CallType)call.CallType,
            Description = call.Description,
            Address = call.Address,
            Latitude = call.Latitude,
            Longitude = call.Longitude,
            Open = call.Open,
            MaxEnd = call.MaxEnd,
            CallStatus = GetCallStatus(call.Id),
            CallAssignLst = FromDoCallToBoCallAssignList(call)
        };
    }
    /// <summary>
    /// Converts a BO.Call to a DO.Call
    /// </summary>
    /// <param name="call"></param>
    /// <returns></returns>
    internal static DO.Call FromBoCallToDoCall(BO.Call call)
    {
        return new DO.Call
        {
            Id = call.CallId,
            CallType = (DO.CallType)call.CallType,
            Description = call.Description,
            Address = (string)call.Address,
            Latitude = call.Latitude,
            Longitude = call.Longitude,
            Open = call.Open,
            MaxEnd = call.MaxEnd
        };
    }
    /// <summary>
    /// Checks the integrity of the input
    /// </summary>
    /// <param name="call"></param>
    /// <exception cref="BO.BlWrongInputException"></exception>
    internal static void InputIntegrity (BO.Call call)
    {
        if(call.CallId < 0 || call.Open > call.MaxEnd)
            throw new BO.BlWrongInputException("Invalid input");
    }
    /// <summary>
    /// Checks if a call can be deleted
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    internal static bool CanBeDeleted(int id)
    {
        bool result;
        lock (AdminManager.BlMutex)
            result = (s_dal.Assignment.ReadAll(a => a.CallId == id && a.AssignmentEnd == DO.AssignmentEnd.Completed && a.AssignmentEnd == DO.AssignmentEnd.ExpiredCanceled).Count() == 0)  && (GetCallStatus(id) == BO.CallStatus.Open || GetCallStatus(id) == BO.CallStatus.OpenAtRisk);
        return result;
    }
    /// <summary>
    /// Returns a list of closed calls of a volunteer
    /// </summary>
    /// <param name="volunteerId"></param>
    /// <returns></returns>
    internal static IEnumerable<BO.ClosedCallInList>? GetClosedCallsList(int volunteerId)
    {
        IEnumerable<BO.ClosedCallInList> closedCalls;
        lock (AdminManager.BlMutex)
        {
            closedCalls = from assignment in s_dal.Assignment.ReadAll(a => a.VolunteerId == volunteerId && a.End != null && a.AssignmentEnd != null)
                          let call = s_dal.Call.Read(assignment.CallId)
                          where call != null
                          select new BO.ClosedCallInList
                          {
                              Id = call.Id,
                              CallType = (BO.CallType)call.CallType,
                              FullAddress = call.Address,
                              OpenTime = call.Open,
                              StartTime = assignment.Start,
                              EndTime = (DateTime)assignment.End!, // the filter in ReadAll guarantees that End is not null
                              AssignmentEnd = (BO.AssignmentEnd)assignment.AssignmentEnd! // the filter in ReadAll guarantees that AssignmentEnd is not null
                          };
        }
        return closedCalls;
        
    }
    /// <summary>
    /// Returns a list of open calls of a volunteer
    /// </summary>
    /// <param name="volunteerId"></param>
    /// <returns></returns>
    internal static IEnumerable<BO.OpenCallInList>? GetOpenCallsList(int volunteerId)
    {
        DO.Volunteer? volunteer;
        lock (AdminManager.BlMutex)
            volunteer = s_dal.Volunteer.Read(volunteerId);       
        if (volunteer is null) return null;
        IEnumerable<BO.OpenCallInList> openCalls;
        lock (AdminManager.BlMutex) 
        { 
                openCalls = from call in s_dal.Call.ReadAll()
                        let callStatus = GetCallStatus(call.Id)
                        let distance = Tools.CalculateDistance(call.Latitude, call.Longitude, (double)volunteer.Latitude!, (double)volunteer.Longitude!, volunteer.DistanceType)
                        where (callStatus == BO.CallStatus.Open || callStatus == BO.CallStatus.OpenAtRisk) && distance <= volunteer.MaxDistance && distance >= 0
                        select new BO.OpenCallInList
                        {
                            CallId = call.Id,
                            CallType = (BO.CallType)call.CallType,
                            Description = call.Description,
                            Address = call.Address,
                            OpenTime = call.Open,
                            MaxEnd = call.MaxEnd,
                            Distance = Tools.CalculateDistance(call.Latitude, call.Longitude, (double)volunteer.Latitude!, (double)volunteer.Longitude!, volunteer.DistanceType)
                        };
        }
        return openCalls;
        
    }
    internal static IEnumerable<string>? OpenCallsAddresses(IEnumerable<BO.OpenCallInList>? openCalls)
    {
        if (openCalls != null)
            return openCalls.Select(c => c.Address);
        return null;
    }
    internal static void ChooseCall(int volunteerId, int callId)
    {
        //AdminManager.ThrowOnSimulatorIsRunning();
        DO.Call? call;
        DO.Assignment? assignment;
        lock (AdminManager.BlMutex)
            call = s_dal.Call.Read(callId);
        if (call is not null)
        {
            lock (AdminManager.BlMutex)
                assignment = s_dal.Assignment.ReadAll(a => a.CallId == callId).LastOrDefault();
            var status = CallManager.GetCallStatus(callId);
            if (assignment is not null && (status != BO.CallStatus.Open && status != BO.CallStatus.OpenAtRisk) || call.MaxEnd is not null ? call.MaxEnd < AdminManager.Now : false)
                throw new BO.BlNotAuthorized("Cant choose call");
            lock (AdminManager.BlMutex) lock (AdminManager.BlMutex)
                    s_dal.Assignment.Create(new DO.Assignment(0, callId, volunteerId, AdminManager.Now));
        }
        else
            throw new BO.BlDoesNotExistException($"Call with ID={callId} does Not exist");

        VolunteerManager.Observers.NotifyListUpdated();
        Observers.NotifyListUpdated();
        Observers.NotifyItemUpdated(callId);
        VolunteerManager.Observers.NotifyItemUpdated(volunteerId);
    }
    internal static void CancelCall(int volunteerId, int assignmentId)
    {
        DO.Volunteer? volunteer;
        DO.Assignment? assignment;
        lock (AdminManager.BlMutex)
        {
            volunteer = s_dal.Volunteer.Read(volunteerId);
            assignment = s_dal.Assignment.Read(assignmentId);
        }
        if (volunteer is not null && assignment is not null)
        {
            var volRole = volunteer.Role;
            var cancelType = volRole switch
            {
                DO.Role.Manager => DO.AssignmentEnd.ManagerCanceled,
                DO.Role.Volunteer => DO.AssignmentEnd.SelfCanceled,
                _ => throw new BO.BlNotAuthorized("Cant cancel assignment")
            };
            if ((assignment.VolunteerId != volunteerId && (volRole != DO.Role.Manager)) || assignment.End is not null || assignment.AssignmentEnd is not null)
                throw new BO.BlNotAuthorized("Cant cancel assignment");

            try
            {
                lock (AdminManager.BlMutex)
                    s_dal.Assignment.Update(assignment! with
                    {
                        End = AdminManager.Now,
                        AssignmentEnd = cancelType
                    });
            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BO.BlDoesNotExistException($"Assignment with ID={assignmentId} does Not exist", ex);
            }
        }

        Observers.NotifyListUpdated();
        VolunteerManager.Observers.NotifyItemUpdated(volunteerId);
        VolunteerManager.Observers.NotifyListUpdated();
    }
    internal static void CloseCall(int volunteerId, int assignmentId)
    {
        //AdminManager.ThrowOnSimulatorIsRunning();
        DO.Assignment? assignment;
        DO.Call? call;
        lock (AdminManager.BlMutex)
            assignment = s_dal.Assignment.Read(assignmentId);
        if (assignment is not null)
        {
            lock (AdminManager.BlMutex)
                call = s_dal.Call.Read(assignment.CallId);
            if (call is not null)
            {
                if (assignment.VolunteerId != volunteerId || assignment.End is not null || assignment.AssignmentEnd is not null)
                    throw new BO.BlNotAuthorized("Can't close assignment");
                try
                {
                    lock (AdminManager.BlMutex)
                        s_dal.Assignment.Update(assignment with
                        {
                            End = AdminManager.Now,
                            AssignmentEnd = DO.AssignmentEnd.Completed
                        });
                }
                catch (DO.DalDoesNotExistException ex)
                {
                    throw new BO.BlDoesNotExistException($"Assignment with ID={assignmentId} does Not exist", ex);
                }

            }
            else
                throw new BO.BlDoesNotExistException("Call does Not exist");
        }

        Observers.NotifyListUpdated();
        VolunteerManager.Observers.NotifyItemUpdated(volunteerId);
        VolunteerManager.Observers.NotifyListUpdated();

    }
    internal static async Task UpdateCoordinatesForCallAddressAsync(DO.Call doCall)
    {
        if (doCall.Address is not null)
        {
            Tuple<double, double> location;
            try
            {
                location = await Tools.GetCoordinates(doCall.Address);
            }
            catch (Exception)
            {
                location = Tuple.Create(91.0, 181.0); 
            }
            doCall = doCall with { Latitude = location.Item1, Longitude = location.Item2 };
            lock (AdminManager.BlMutex)
                s_dal.Call.Update(doCall);
            Observers.NotifyListUpdated();
            Observers.NotifyItemUpdated(doCall.Id);

        }
    }

}