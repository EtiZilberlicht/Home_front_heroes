namespace BlImplementation;

using DalApi;
using Helpers;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

internal class VolunteerImplementation: BlApi.IVolunteer
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;//the dal instance

    /// <summary>
    /// A function that adds a volunteer to the system
    /// </summary>
    /// <param name="volunteer">A volunteer object</param>
    /// <exception cref="BO.BlWrongInputException">Volunteer values are not correct</exception>
    /// <exception cref="BO.BlAlreadyExistsException">The volunteer already exist in the system</exception>
    public void AddVolunteer(BO.Volunteer volunteer)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        try
        {
            VolunteerManager.InputIntegrity(volunteer);
        }
        catch (Exception ex) //catch all exceptions of the input integrity
        {
            throw new BO.BlWrongInputException(ex.Message);
        }
        volunteer.Password = Tools.Encrypt(volunteer.Password!);
        // coordinates 0 means that they are not set yet
        volunteer.Latitude = 0;
        volunteer.Longitude = 0;
        DO.Volunteer doVolunteer = VolunteerManager.FromBoToDo(volunteer);
        try
        {
            lock (AdminManager.BlMutex)
                _dal.Volunteer.Create(doVolunteer);
        }
        catch (DO.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"Volunteer with ID={volunteer.Id} already exists", ex);
        }
        VolunteerManager.Observers.NotifyListUpdated(); //stage 5 
        _ = VolunteerManager.UpdateCoordinatesForVolunteerAddressAsync(doVolunteer);

    }
    /// <summary>
    /// A function that deletes a volunteer from the system
    /// </summary>
    /// <param name="id">Volunteer id</param>
    /// <exception cref="BO.BlDeletionImpossible">When the volunterr can not be deleted</exception>
    /// <exception cref="BO.BlDoesNotExistException">The volunteer is not exist</exception>
    public void DeleteVolunteer(int id)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        DO.Volunteer? volunteer;
        if (!VolunteerManager.CanBeDeleted(id))
        {
            if (VolunteerManager.GetCallInProgress(id) == null)
            {
                lock (AdminManager.BlMutex)
                    volunteer = _dal.Volunteer.Read(id);
                try
                {
                    lock (AdminManager.BlMutex)
                            _dal.Volunteer.Update(volunteer! with { IsActive = false });
                    VolunteerManager.Observers.NotifyItemUpdated(id); //stage 5
                    VolunteerManager.Observers.NotifyListUpdated(); //stage 5
                }
                catch (DO.DalDoesNotExistException ex)
                {
                    throw new BO.BlDoesNotExistException($"Volunteer with ID={id} does Not exist", ex);
                }
                return;
                
            }
            throw new BO.BlDeletionImpossible("Volunteer can't be deleted");
        }
        try
        {
            lock (AdminManager.BlMutex)
                _dal.Volunteer.Delete(id);
            VolunteerManager.Observers.NotifyListUpdated(); //stage 5
        }
        catch (DO.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Volunteer with ID={id} does Not exist", ex);
        }
    }
    /// <summary>
    /// System login method
    /// </summary>
    /// <param name="userName">User name </param>
    /// <param name="password">User password</param>
    /// <returns>The role of the user</returns>
    /// <exception cref="BO.BlDoesNotExistException">The user is not found in the system </exception>
    public BO.Role Login(string userName, string password)
    {
        List<DO.Volunteer> list;
        lock (AdminManager.BlMutex)
            list = _dal.Volunteer.ReadAll().ToList();
        DO.Volunteer user = list.FirstOrDefault(v => (v.Name == userName || v.Email == userName) && Tools.Decrypt(v.Password!) == password) ?? throw new BO.BlDoesNotExistException("User not found");
        return (BO.Role)user.Role;
    }
    /// <summary>
    /// A function that returns a list of volunteers
    /// </summary>
    /// <param name="isActive">A boolean value according to which the list will be filtered according to active and inactive volunteers</param>
    /// <param name="sortBy">A VolunteerInList property according to which the list will be sorted</param>
    /// <returns>Returns a sorted and filtered collection of (BO.VoluteerInList) logical data entity </returns>
    public IEnumerable<BO.VolunteerInList> RequestVolunteerList(bool? isActive = null, BO.VolunteerInListProp? sortBy = null)
    {
        IEnumerable<BO.VolunteerInList> requestList;
        lock (AdminManager.BlMutex)
        {
            requestList = from volunteer in _dal.Volunteer.ReadAll(v => isActive is null ? true : v.IsActive == isActive)
                          select VolunteerManager.FromDoToBoVolunteerInList(volunteer);
        }
        var sortedList = sortBy switch
        {
            BO.VolunteerInListProp.Id => requestList.OrderBy(v => v.Id),
            BO.VolunteerInListProp.FullName => requestList.OrderBy(v => v.FullName),
            BO.VolunteerInListProp.HandledCalls => requestList.OrderBy(v => v.HandledCalls),
            BO.VolunteerInListProp.CancelledCalls => requestList.OrderBy(v => v.CancelledCalls),
            BO.VolunteerInListProp.ExpiredCallsByVol => requestList.OrderBy(v => v.ExpiredCallsByVol),
            BO.VolunteerInListProp.CurrentCallId => requestList.OrderBy(v => v.CurrentCallId),
            BO.VolunteerInListProp.CallType => requestList.OrderBy(v => v.CallType),
            _ => requestList.OrderBy(v => v.Id)
        };

        return sortedList;
        
    }
    /// <summary>
    /// A function that updates a volunteer in the system
    /// </summary>
    /// <param name="id">ID of the applicant to update</param>
    /// <param name="volunteer">BO.Volunteer object</param>
    /// <exception cref="BO.BlWrongInputException">The new object values ​​are invalid</exception>
    /// <exception cref="BO.BlNotAuthorized">The requester to update is not authorized</exception>
    /// <exception cref="BO.BlDoesNotExistException">The object to update does not exist in the system</exception>
    public void UpdateVolunteer(int id, BO.Volunteer volunteer)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        DO.Volunteer? user;
        DO.Volunteer? prevVolunteer;
        lock (AdminManager.BlMutex)
        {
            user = _dal.Volunteer.Read(id);
            prevVolunteer = _dal.Volunteer.Read(volunteer.Id);
        }
        if ((id == volunteer.Id || user!.Role == DO.Role.Manager) && prevVolunteer != null)
        {
            try
            {
                VolunteerManager.InputIntegrity(volunteer);
            }
            catch (Exception ex)
            {
                throw new BO.BlWrongInputException(ex.Message);
            }

            if (volunteer.Password != prevVolunteer.Password)
            {
                if (!VolunteerManager.IsPasswordStrong(volunteer.Password!))
                    throw new BO.BlWrongInputException("Password is weak");
                volunteer.Password = Tools.Encrypt(volunteer!.Password!);
            }
                

            // coordinates -1 means that they are not set yet
            volunteer.Latitude = 0;
            volunteer.Longitude = 0;
            DO.Volunteer doVolunteer = VolunteerManager.FromBoToDo(volunteer);
            if (user!.Role == DO.Role.Volunteer && prevVolunteer.Role == DO.Role.Volunteer && (volunteer.Role == BO.Role.Manager || volunteer.IsActive != prevVolunteer.IsActive)) // a regular volunteer can't change his role or IsActive
                throw new BO.BlNotAuthorized("Role or IsActive can't be changed by a volunteer");
            else if (VolunteerManager.GetCallInProgress(prevVolunteer.Id) != null && volunteer.IsActive == false)//the user is manager
                throw new BO.BlNotAuthorized("Is-Active can't be changed while there is call in progress");

            try
            {
                lock (AdminManager.BlMutex)                  
                    _dal.Volunteer.Update(doVolunteer);

            }
            catch (DO.DalDoesNotExistException ex)
            {
                throw new BO.BlDoesNotExistException($"Volunteer with ID={id} does Not exist", ex);
            }
            _ = VolunteerManager.UpdateCoordinatesForVolunteerAddressAsync(doVolunteer);
        }
        VolunteerManager.Observers.NotifyListUpdated(); //stage 5
        VolunteerManager.Observers.NotifyItemUpdated(volunteer.Id); //stage 5



    }
    /// <summary>
    /// A function that returns the details of a volunteer
    /// </summary>
    /// <param name="id">Volunteer id</param>
    /// <returns>Details of a volunteer</returns>
    /// <exception cref="BO.BlDoesNotExistException">There is no volunteer in the data layer with the received ID as a parameter</exception>
    public BO.Volunteer VolunteerDetails(int id)
    {
        DO.Volunteer? volunteer;
        lock (AdminManager.BlMutex)
        {
            volunteer = _dal.Volunteer.Read(id) ?? throw new BO.BlDoesNotExistException($"Volunteer with ID={id} does Not exist");
        }
        BO.Volunteer boVolunteer = VolunteerManager.FromDoToBo(volunteer);      
        return boVolunteer;
        
    }

    public int IdFromUser(string userName, string password)
    {
        int id;
        lock (AdminManager.BlMutex)
            id= _dal.Volunteer.ReadAll().ToList().FirstOrDefault(v => (v.Name == userName || v.Email == userName) && Tools.Decrypt(v.Password!) == password )!.Id;
        return id;
    }

    /// <summary>
    /// Returns a list of volunteers according to the filter and value received
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public IEnumerable<BO.VolunteerInList> VolunteerList(BO.VolunteerInListProp? filter = null, object? value = null)
    {
        IEnumerable<BO.VolunteerInList> requestList;
        lock (AdminManager.BlMutex)
        {
            requestList = from volunteer in _dal.Volunteer.ReadAll()
                              select VolunteerManager.FromDoToBoVolunteerInList(volunteer);
        }
        if (filter is not null && value is not null)
            {
                switch (filter)
                {
                    case BO.VolunteerInListProp.CallType:
                        if (Enum.TryParse(typeof(BO.CallType), value.ToString(), out var result1))
                            requestList = requestList.Where(c => c.CallType == (BO.CallType)result1);
                        break;
                    default:
                        break;
                }
            }
        return requestList;
        
    }
    public string GetFirstStrongPassword(int id)
    {
        BO.Role role;
        lock (AdminManager.BlMutex)
            role = (BO.Role)_dal.Volunteer.Read(id)!.Role;
        if (role == BO.Role.Manager)
            return VolunteerManager.GetStrongPassword(12);
        return "";
    }

    #region Stage 5
    public void AddObserver(Action listObserver) =>
    VolunteerManager.Observers.AddListObserver(listObserver); //stage 5
    public void AddObserver(int id, Action observer) =>
    VolunteerManager.Observers.AddObserver(id, observer); //stage 5
    public void RemoveObserver(Action listObserver) =>
    VolunteerManager.Observers.RemoveListObserver(listObserver); //stage 5
    public void RemoveObserver(int id, Action observer) =>
    VolunteerManager.Observers.RemoveObserver(id, observer); //stage 5
    #endregion Stage 5

}
