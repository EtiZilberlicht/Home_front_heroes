using DalApi;
using System.Net.Mail;
using System.Net.Http;
using System.Reflection.Metadata.Ecma335;
using BlApi;
using System.Text.RegularExpressions;
using System.Text;
using System.Dynamic;
namespace Helpers;
internal static class VolunteerManager
{
    private static DalApi.IDal s_dal = DalApi.Factory.Get;
    internal static ObserverManager Observers = new(); //stage 5
    /// <summary>
    /// Returns the number of calls handled by the volunteer.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    internal static int GetHandledCalls(int id)
    {
        IEnumerable<DO.Assignment> assignments;
        lock (AdminManager.BlMutex)
        {
            assignments = from assignment in s_dal.Assignment.ReadAll(a => a.VolunteerId == id && a.AssignmentEnd == DO.AssignmentEnd.Completed)
                          select assignment;
        }
        return assignments.Count();
    }
    /// <summary>
    /// Returns the number of calls cancelled by the volunteer.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    internal static int GetCancelledCalls(int id)
    {
        IEnumerable<DO.Assignment> assignments;
        lock (AdminManager.BlMutex)
        {
            assignments = from assignment in s_dal.Assignment.ReadAll(a => a.VolunteerId == id && (a.AssignmentEnd == DO.AssignmentEnd.SelfCanceled || a.AssignmentEnd == DO.AssignmentEnd.ManagerCanceled))
                              select assignment;
        }
        return assignments.Count();
        
    }
    /// <summary>
    /// Returns the number of calls expired by the volunteer.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    internal static int GetExpiredCalls(int id)
    {
        IEnumerable<DO.Assignment> assignments;
        lock (AdminManager.BlMutex)
        {
            assignments = from assignment in s_dal.Assignment.ReadAll(a => a.VolunteerId == id && a.AssignmentEnd == DO.AssignmentEnd.ExpiredCanceled)
                              select assignment;
        }
        return assignments.Count();
        
    }
    /// <summary>
    /// Returns the ID of the call in progress for the volunteer if there is one.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    internal static int? GetCurrentCallId(int id)
    {
        IEnumerable<DO.Assignment> assignments;
        lock (AdminManager.BlMutex)
        {
            assignments = from assignment in s_dal.Assignment.ReadAll()
                          where assignment.VolunteerId == id
                          && assignment.End is null
                          select assignment;
        }
        DO.Assignment? assignmentFound = assignments.LastOrDefault(/*a => a.End is null*/);
        if (assignmentFound is null)
             return null;
        return assignmentFound!.CallId;
        
    }
    /// <summary>
    /// Returns the ID of the assignment in progress for the volunteer if there is one.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    internal static int? GetCurrentAssignmentId(int id)
    {
        IEnumerable<DO.Assignment> assignments;

        lock (AdminManager.BlMutex)
        {
            assignments = from assignment in s_dal.Assignment.ReadAll()
                              where assignment.VolunteerId == id
                              && assignment.End is null
                              select assignment;
        }
        var assignmentFound = assignments.LastOrDefault(/*a => a.End is null*/);
        if (assignmentFound is null)
            return null;
        return assignmentFound!.Id;
        
    }
    /// <summary>
    /// Returns the call type of the call in progress for the volunteer if there is one, otherwise returns None.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    internal static BO.CallType GetCallType(int? id)
    {
        if (id is null)
            return BO.CallType.None;
        IEnumerable<DO.Call> calls;
        lock (AdminManager.BlMutex)
        {
            calls = from call in s_dal.Call.ReadAll()
                        where call.Id == id
                        select call;
        }
        return (BO.CallType)calls.FirstOrDefault()!.CallType;
        
    }
    /// <summary>
    /// Checks if the ID is a valid Israeli ID.
    /// </summary>
    /// <param name="id"></param>
    /// <exception cref="BO.BlWrongInputException"></exception>
    private static void isValidIsraeliID(string id)
    {
        if (id.Length != 9 || !long.TryParse(id, out _))
        {
            if(id.Length == 8)
                id = id.Insert(0, "0");
            else
                throw new BO.BlWrongInputException("ID is invalid");
        }

        int sum = 0;
        for (int i = 0; i < 9; i++)
        {
            int digit = int.Parse(id[i].ToString());
            int weight = (i % 2 == 0) ? digit : digit * 2;
            if (weight > 9) { weight -= 9; }
            sum += weight;
        }
        if (sum % 10 != 0)
            throw new BO.BlWrongInputException("ID is invalid");
    }
    /// <summary>
    /// Converts a DO.Volunteer object to a BO.Volunteer object.
    /// </summary>
    /// <param name="volunteer"></param>
    /// <returns></returns>
    internal static BO.Volunteer FromDoToBo(DO.Volunteer volunteer)
    {
        return new BO.Volunteer
        {
            Id = volunteer.Id,
            FullName = volunteer.Name,
            PhoneNumber = volunteer.Phone,
            Email = volunteer.Email,
            Password = volunteer.Password,
            Address = volunteer.Address,
            Latitude = volunteer.Latitude,
            Longitude = volunteer.Longitude,
            Role = (BO.Role)volunteer.Role,
            IsActive = volunteer.IsActive,
            MaxDistance = volunteer.MaxDistance,
            DistanceType = (BO.DistanceType)volunteer.DistanceType,
            HandledCalls = GetHandledCalls(volunteer.Id),
            CancelledCalls = GetCancelledCalls(volunteer.Id),
            ExpiredCallsByVol = GetExpiredCalls(volunteer.Id),
            CallInProgress = GetCallInProgress(volunteer.Id)
        };
    }
    /// <summary>
    /// Returns the call in progress for the volunteer if there is one.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="BO.BlDoesNotExistException"></exception>
    internal static BO.CallInProgress? GetCallInProgress(int id)
    {
        DO.Volunteer? volunteer;
        DO.Call? callInProgress;
        DO.Assignment? assignmentInProgress;
        lock (AdminManager.BlMutex)
            volunteer = s_dal.Volunteer.Read(id) ?? throw new BO.BlDoesNotExistException($"Volunteer with ID={id} does Not exist");
        int? callInProgressId = VolunteerManager.GetCurrentCallId(id);
        int? assignmentId = VolunteerManager.GetCurrentAssignmentId(id);
        if (callInProgressId != null)
        {
            lock (AdminManager.BlMutex)
            {
                callInProgress = s_dal.Call.Read((int)callInProgressId);
                assignmentInProgress = s_dal.Assignment.Read((int)assignmentId!);//if callInProgress exists then assignment must exist
            }
            return new BO.CallInProgress
            {
                Id = (int)assignmentId!,
                CallId = (int)callInProgressId,
                CallType = (BO.CallType)callInProgress!.CallType,
                Description = callInProgress.Description,
                FullAddress = callInProgress.Address,
                OpenTime = callInProgress.Open,
                MaxEndTime = callInProgress.MaxEnd,
                StartTime = assignmentInProgress!.Start,
                DistanceFromVol = Tools.CalculateDistance(callInProgress.Latitude, callInProgress.Longitude, (double)volunteer.Latitude!, (double)volunteer.Longitude!, volunteer.DistanceType),
                CallStatus = CallManager.GetCallStatus(callInProgress.Id)
            };
            
        }
        
        return null;

    }
    /// <summary>
    /// Converts a BO.Volunteer object to a DO.Volunteer object.
    /// </summary>
    /// <param name="volunteer"></param>
    /// <returns></returns>
    internal static DO.Volunteer FromBoToDo(BO.Volunteer volunteer)
    {
        return new DO.Volunteer
        {
            Id = volunteer.Id,
            Name = volunteer.FullName,
            Phone = volunteer.PhoneNumber,
            Email = volunteer.Email,
            Password = volunteer.Password,
            Address = volunteer.Address,
            Latitude = volunteer.Latitude,
            Longitude = volunteer.Longitude,
            Role = (DO.Role)volunteer.Role,
            IsActive = volunteer.IsActive,
            MaxDistance = volunteer.MaxDistance,
            DistanceType = (DO.DistanceType)volunteer.DistanceType,
        };
    }
    internal static BO.VolunteerInList FromDoToBoVolunteerInList(DO.Volunteer volunteer)
    {
        return new BO.VolunteerInList
        {
            Id = volunteer.Id,
            FullName = volunteer.Name,
            IsActive = volunteer.IsActive,
            HandledCalls = GetHandledCalls(volunteer.Id),
            CancelledCalls = GetCancelledCalls(volunteer.Id),
            ExpiredCallsByVol = GetExpiredCalls(volunteer.Id),
            CurrentCallId = GetCurrentCallId(volunteer.Id),
            CallType = GetCallType(GetCurrentCallId(volunteer.Id)),
        };
    }
    /// <summary>
    /// Checks the integrity of the input fields of the volunteer.
    /// </summary>
    /// <param name="volunteer"></param>
    /// <exception cref="BO.BlWrongInputException"></exception>
    internal static void InputIntegrity(BO.Volunteer volunteer)
    {
        var mailAddress = new MailAddress(volunteer.Email.Trim());
        int phone = int.Parse(volunteer.PhoneNumber);
        if (volunteer.PhoneNumber.Trim().Length != 10 || phone < 0)
            throw new BO.BlWrongInputException("Phone number is invalid");
        isValidIsraeliID(volunteer.Id.ToString());
        
    }
    /// <summary>
    /// Checks if the volunteer can be deleted.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    internal static bool CanBeDeleted(int id)
    {
        IEnumerable<DO.Assignment> assignments;
        lock (AdminManager.BlMutex) 
            assignments = s_dal.Assignment.ReadAll(v => v.VolunteerId == id);
        return assignments.Count() == 0;  
    }
    /// <summary>
    /// Checks if the password is strong.
    /// </summary>
    /// <param name="password"></param>
    /// <returns></returns>
    internal static bool IsPasswordStrong(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return false; 
        // Minimum of 8 characters
        if (password.Length < 8)
            return false; 
        // At least one uppercase letter
        if (!Regex.IsMatch(password, "[A-Z]"))
            return false; 
        // At least one lowercase letter
        if (!Regex.IsMatch(password, "[a-z]"))
            return false; 
        // At least one digit
        if (!Regex.IsMatch(password, "\\d"))
            return false; 
        // At least one special character
        if (!Regex.IsMatch(password, "[^a-zA-Z\\d]"))
            return false;
        return true;
    }
    internal static string GetStrongPassword(int length)
    {

        const string lowerChars = "abcdefghijklmnopqrstuvwxyz";
        const string upperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string digits = "1234567890";
        const string specialChars = "!@#$%^&*()_+<>?";

        Random rnd = new Random();
        StringBuilder password = new StringBuilder();

        // הוספת לפחות תו אחד מכל קטגוריה
        password.Append(lowerChars[rnd.Next(lowerChars.Length)]);
        password.Append(upperChars[rnd.Next(upperChars.Length)]);
        password.Append(digits[rnd.Next(digits.Length)]);
        password.Append(specialChars[rnd.Next(specialChars.Length)]);

        // הוספת שאר התווים מתוך כל התווים האפשריים
        string allChars = lowerChars + upperChars + digits + specialChars;
        while (password.Length < length)
        {
            password.Append(allChars[rnd.Next(allChars.Length)]);
        }

        // ערבוב התווים כדי שהתווים הראשונים לא יהיו תמיד מאותן קטגוריות
        return new string(password.ToString().ToCharArray().OrderBy(c => rnd.Next()).ToArray());
    }

    private static readonly Random s_rand = new();
    internal static void SimulateCallRegistrationAndFinish()
    {
        IEnumerable<DO.Volunteer> volunteers;
        lock (AdminManager.BlMutex)
            volunteers = s_dal.Volunteer.ReadAll();
        volunteers.Where(v => v.IsActive).ToList();

        foreach (var volunteer in volunteers)
        {
            var volunteerBo = FromDoToBo(volunteer);
            var callInProgress = volunteerBo.CallInProgress;
            if (callInProgress is null)
            {
                if (calcTwentyPrecent(s_rand.Next(100)))//20% chance to register to a call
                {
                    var openCallsList = CallManager.GetOpenCallsList(volunteerBo.Id);
                    if(openCallsList is not null && openCallsList.Count() > 0)
                    {
                        var openCallsArray = openCallsList.ToArray();
                        var call = openCallsArray[s_rand.Next(openCallsArray.Count())];
                        CallManager.ChooseCall(volunteerBo.Id, call.CallId);
                    }
                }
                
            }
            else
            {
                int assignmentId = callInProgress.Id;
                if ((callInProgress.DistanceFromVol) / ((AdminManager.Now - callInProgress.StartTime).TotalDays) < 4)//the ratio of distance to time is less than 5
                {
                    CallManager.CloseCall(volunteerBo.Id, assignmentId);
                }
                else if (calcTenPrecent(s_rand.Next(100)))//10% chance to cancel the call
                {
                    CallManager.CancelCall(volunteerBo.Id, assignmentId);
                }
            }
        }
    }
    private static bool calcTwentyPrecent(int rand) => rand < 20;
    private static bool calcTenPrecent(int rand) => rand < 10;
    /// <summary>
    /// Updates the coordinates of the volunteer's address.
    /// </summary>
    internal static async Task UpdateCoordinatesForVolunteerAddressAsync(DO.Volunteer doVolunteer)
    {
        if (doVolunteer.Address is not null)
        {
            Tuple<double , double > location;
            try
            {
                location = await Tools.GetCoordinates(doVolunteer.Address);
            }
            catch (Exception)
            {
                location = Tuple.Create(91.0, 181.0);
                // coordinates for address not found
            }
            doVolunteer = doVolunteer with { Latitude = location.Item1, Longitude = location.Item2 };
            lock (AdminManager.BlMutex)
                s_dal.Volunteer.Update(doVolunteer);
            Observers.NotifyListUpdated();
            Observers.NotifyItemUpdated(doVolunteer.Id);

        }
    }
    /// <summary>
    /// periodic method that updates volunteers that are not active for 5 years
    /// </summary>
    internal static void UpdateNotActiveVolunteers()
    {
        IEnumerable<DO.Volunteer> volunteers;
        lock (AdminManager.BlMutex)
            volunteers = s_dal.Volunteer.ReadAll(v => v.IsActive);
        List<int> notActive = new List<int>();
        foreach (var volunteer in volunteers)
        {
            if(AdminManager.Now - lastAssignmentTime(volunteer.Id) >= TimeSpan.FromDays(1830))
            {
                lock (AdminManager.BlMutex)
                    s_dal.Volunteer.Update(volunteer with { IsActive = false });
                notActive.Add(volunteer.Id);
            }
        }
        foreach (var id in notActive)
        {
            Observers.NotifyItemUpdated(id);
        }
        if (notActive.Count > 0)
            Observers.NotifyListUpdated();

    }
    private static DateTime lastAssignmentTime(int volunteerId)
    {
        IEnumerable<DO.Assignment> assignments;
        lock (AdminManager.BlMutex)
            assignments = s_dal.Assignment.ReadAll(a => a.VolunteerId == volunteerId);
        if(assignments.Count() > 0)
            return assignments.Max(a => a.Start);
        return AdminManager.Now;
    }


}