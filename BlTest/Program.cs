using BO;
using DO;
using System.Linq.Expressions;

namespace BlTest;
internal class Program
{
    static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
    /// <summary>
    /// The main menu
    /// </summary>
    /// <param name="args"></param>
    /// <exception cref="BO.BlWrongInputException"></exception>
    static void Main(string[] args)
    {
        try
        {
            BO.MainMenu choice;
            do
            {
                Console.WriteLine($@"====== Main menu ====== 
Choose one of the following:
0: Exit
1: Volunteer
2: Call
3: Admin");
                if (!BO.MainMenu.TryParse(Console.ReadLine(), out choice))
                    throw new BO.BlWrongInputException("Invalid choice");
                switch (choice)
                {
                    case BO.MainMenu.Exit:
                        return;
                    case BO.MainMenu.Volunteer:
                        VolunteerMenu();
                        break;
                    case BO.MainMenu.Call:
                        CallMenu();
                        break;
                    case BO.MainMenu.Admin:
                        AdminMenu();
                        break;
                }
            }

            while (choice != BO.MainMenu.Exit);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    /// <summary>
    /// The admin menu
    /// </summary>
    /// <exception cref="BO.BlWrongInputException"></exception>
    private static void AdminMenu()
    {
        try
        {
            BO.AdminMenu choice;
            do
            {
                Console.WriteLine($@"====== Admin menu ======
Choose one of the following:
0: Exit
1: Get clock
2: Promote clock
3: Get risk range
4: Set risk range
5: Reset
6: Initialize");
                if (!BO.AdminMenu.TryParse(Console.ReadLine(), out choice))
                    throw new BO.BlWrongInputException("Invalid choice");
                try
                {
                    switch (choice)
                    {
                        case BO.AdminMenu.GetClock:
                            Console.WriteLine(s_bl.Admin.GetClock());
                            break;
                        case BO.AdminMenu.PromotoClock:
                            Console.WriteLine("Enter time units for promotion: (Minute/Hour/Day/Month/Year)");
                            BO.TimeUnits promote = BO.DistanceType.TryParse(Console.ReadLine(), out promote) ? promote : throw new BO.BlWrongInputException("Invalid choice");
                            s_bl.Admin.PromoteClock(promote);
                            Console.WriteLine(s_bl.Admin.GetClock());
                            break;
                        case BO.AdminMenu.GetRiskRange:
                            Console.WriteLine(s_bl.Admin.GetRiskRange());
                            break;
                        case BO.AdminMenu.SetRiskRange:
                            Console.WriteLine("Enter new risk range: (in format (potential: d.)hh:mm:ss):");
                            TimeSpan riskRange = TimeSpan.TryParse(Console.ReadLine(), out riskRange) ? riskRange : throw new BO.BlWrongInputException("Invalid choice");
                            s_bl.Admin.SetRiskRange(riskRange);
                            break;
                        case BO.AdminMenu.Reset:
                            s_bl.Admin.Reset();
                            break;
                        case BO.AdminMenu.Initialize:
                            s_bl.Admin.Initialize();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            while (choice != BO.AdminMenu.Exit);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    /// <summary>
    /// The volunteer menu
    /// </summary>
    /// <exception cref="BO.BlWrongInputException"></exception>
    private static void VolunteerMenu()
    {
        try
        {
            BO.VolunteerMenu choice;
            do
            {
                Console.WriteLine($@"====== Volunteer menu ======
Choose one of the following:
0: Exit
1: Login
2: Volunteers' List by request
3: Details of a volunteer
4: Update a volunteer
5: Delete volunteer
6: Add volunteer");
                if (!BO.VolunteerMenu.TryParse(Console.ReadLine(), out choice))
                    throw new BO.BlWrongInputException("Invalid choice");
                try
                {
                    switch (choice)
                    {
                        case BO.VolunteerMenu.Login:
                            Console.WriteLine("Enter user name:");
                            string userName = Console.ReadLine() ?? throw new BO.BlWrongInputException("Invalid choice");
                            Console.WriteLine("Enter password:");
                            string password = Console.ReadLine() ?? throw new BO.BlWrongInputException("Invalid choice");
                            Console.WriteLine(s_bl.Volunteer.Login(userName, password));
                            break;
                        case BO.VolunteerMenu.RequestVolunteerList:
                            bool? isActive;
                            Console.WriteLine("Active? (true/false/both)");
                            switch (Console.ReadLine())
                            {
                                case "true":
                                    isActive = true;
                                    break;
                                case "false":
                                    isActive = false;
                                    break;
                                default:
                                    isActive = null;
                                    break;
                            }
                            Console.WriteLine("Sort by? (Id, FullName, HandledCalls, CancelledCalls, ExpiredCallsByVol, CurrentCallId, CallType)");
                            BO.VolunteerInListProp? sortProp = BO.VolunteerInListProp.TryParse(Console.ReadLine(), out BO.VolunteerInListProp sortBy) ? sortBy : null;
                            var list = s_bl.Volunteer.RequestVolunteerList(isActive, sortBy);
                            foreach (var item in list)
                                Console.WriteLine(item);
                            break;
                        case BO.VolunteerMenu.VolunteerDetails:
                            Console.WriteLine("Enter volunteer id:");
                            int volunteerId = int.TryParse(Console.ReadLine(), out volunteerId) ? volunteerId : throw new BO.BlWrongInputException("Invalid choice");
                            Console.WriteLine(s_bl.Volunteer.VolunteerDetails(volunteerId));
                            break;
                        case BO.VolunteerMenu.UpdateVolunteer:
                            Console.WriteLine("Enter id:");
                            int userId = int.TryParse(Console.ReadLine(), out userId) ? userId : throw new BO.BlWrongInputException("Invalid choice");
                            Console.WriteLine("Enter new details:");
                            s_bl.Volunteer.UpdateVolunteer(userId, CreateBoVolunteer());
                            break;
                        case BO.VolunteerMenu.DeleteVolunteer:
                            Console.WriteLine("Enter volunteer id:");
                            int delVolunteerId = int.TryParse(Console.ReadLine(), out userId) ? userId : throw new BO.BlWrongInputException("Invalid choice");
                            s_bl.Volunteer.DeleteVolunteer(delVolunteerId);
                            break;
                        case BO.VolunteerMenu.AddVolunteer:
                            s_bl.Volunteer.AddVolunteer(CreateBoVolunteer());
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            while (choice != BO.VolunteerMenu.Exit);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }
    /// <summary>
    /// The call menu
    /// </summary>
    /// <exception cref="BO.BlWrongInputException"></exception>
    private static void CallMenu()
    {
        try
        {
            BO.CallMenu choice;
            do
            {
                Console.WriteLine($@"====== Call menu ======
Choose one of the following:
0: Exit
1: Quantities of calls by status
2: Calls List by request
3: Call Details
4: Update Call
5: Delete Call
6: Add Call
7: Closed calls in list by volunteer
8: Open calls in list by volunteer
9: Close Call
10: Cancel Call
11: Choose Call");
                if (!BO.CallMenu.TryParse(Console.ReadLine(), out choice))
                    throw new BO.BlWrongInputException("Invalid choice");
                try
                {
                    switch (choice)
                    {
                        case BO.CallMenu.QuantityByStatus:
                            var list = s_bl.Call.QuantityByStatus();
                            foreach (var item in list)
                                Console.WriteLine(item);
                            break;
                        case BO.CallMenu.CallsList:
                            Console.WriteLine("Enter filter: (CallType/CallStatus)");
                            BO.CallInListProp? filterProp = BO.CallInListProp.TryParse(Console.ReadLine(), out BO.CallInListProp filter) ? filter : null;
                            Console.WriteLine("Enter value of filter:");
                            object? value = Console.ReadLine();
                            Console.WriteLine("Enter sort: (AssignmentId/CallId/CallType/CallStatus/Open/TimeLeft/LastVolunteer/TotalTime/TotalAssignments)");
                            BO.CallInListProp? sortByProp = BO.CallInListProp.TryParse(Console.ReadLine(), out BO.CallInListProp sort) ? sort : null;
                            var callslist = s_bl.Call.CallsList(filter, value, sort);
                            foreach (var item in callslist)
                                Console.WriteLine(item);
                            break;
                        case BO.CallMenu.CallDetails:
                            Console.WriteLine("Enter call id:");
                            int callId = int.TryParse(Console.ReadLine(), out callId) ? callId : throw new BO.BlWrongInputException("Invalid choice");
                            Console.WriteLine(s_bl.Call.CallDetails(callId));
                            break;
                        case BO.CallMenu.UpdateCall:
                            s_bl.Call.UpdateCall(CreateBoCall());
                            break;
                        case BO.CallMenu.DeleteCall:
                            Console.WriteLine("Enter call id:");
                            int delCallId = int.TryParse(Console.ReadLine(), out callId) ? callId : throw new BO.BlWrongInputException("Invalid choice");
                            s_bl.Call.DeleteCall(delCallId);
                            break;
                        case BO.CallMenu.AddCall:
                            Console.WriteLine("Press id = 0"); // the new call will get a id card serial number
                            s_bl.Call.AddCall(CreateBoCall());
                            break;
                        case BO.CallMenu.ClosedCallsInList:
                            Console.WriteLine("Enter volunteer id:");
                            int id = int.TryParse(Console.ReadLine(), out id) ? id : throw new BO.BlWrongInputException("Invalid choice");
                            Console.WriteLine("Enter filter: (Babysitting/Laundry/Ironing/GroceryShopping/Cooking/Cleaning/Transportation)");
                            BO.CallType? filterClosedCalls = BO.CallType.TryParse(Console.ReadLine(), out BO.CallType filterC) ? filterC : null;
                            Console.WriteLine("Enter sort: (Id/CallType/FullAdress/OpenTime/StartTime/EndTime/AssignmentEnd)");
                            BO.ClosedCallInListProp? sortClosedCalls = BO.ClosedCallInListProp.TryParse(Console.ReadLine(), out BO.ClosedCallInListProp sortC) ? sortC : null;
                            var closedCallsList = s_bl.Call.ClosedCallsInList(id, filterClosedCalls, sortClosedCalls);
                            foreach (var item in closedCallsList)
                                Console.WriteLine(item);
                            break;
                        case BO.CallMenu.OpenCallsInList:
                            Console.WriteLine("Enter volunteer id:");
                            int volId = int.TryParse(Console.ReadLine(), out id) ? id : throw new BO.BlWrongInputException("Invalid choice");
                            Console.WriteLine("Enter filter: (Babysitting/Laundry/Ironing/GroceryShopping/Cooking/Cleaning/Transportation)");
                            BO.CallType? filterOpenCalls = BO.CallType.TryParse(Console.ReadLine(), out BO.CallType filterOpenC) ? filterOpenC : null;
                            Console.WriteLine("Enter sort: (CallId/CallType/OpenTime/MaxEnd/Distance)");
                            BO.OpenCallInListProp? sortOpenCalls = BO.OpenCallInListProp.TryParse(Console.ReadLine(), out BO.OpenCallInListProp sortOpenC) ? sortOpenC : null;
                            var openCallsList = s_bl.Call.OpenCallsInList(id, filterOpenCalls, sortOpenCalls);
                            foreach (var item in openCallsList)
                                Console.WriteLine(item);
                            break;
                        case BO.CallMenu.CloseCall:
                            Console.WriteLine("Enter volunteer id:");
                            int volunteerId = int.TryParse(Console.ReadLine(), out volunteerId) ? volunteerId : throw new BO.BlWrongInputException("Invalid choice");
                            Console.WriteLine("Enter assignment id:");
                            int assignmentId = int.TryParse(Console.ReadLine(), out assignmentId) ? assignmentId : throw new BO.BlWrongInputException("Invalid choice");
                            s_bl.Call.CloseCall(volunteerId, assignmentId);
                            break;
                        case BO.CallMenu.CancelCall:
                            Console.WriteLine("Enter volunteer id:");
                            int volunteerIdCancel = int.TryParse(Console.ReadLine(), out volunteerId) ? volunteerId : throw new BO.BlWrongInputException("Invalid choice");
                            Console.WriteLine("Enter assignment id:");
                            int assignmentIdCancel = int.TryParse(Console.ReadLine(), out assignmentId) ? assignmentId : throw new BO.BlWrongInputException("Invalid choice");
                            s_bl.Call.CancelCall(volunteerIdCancel, assignmentIdCancel);
                            break;
                        case BO.CallMenu.ChooseCall:
                            Console.WriteLine("Enter volunteer id:");
                            int volunteerIdChoose = int.TryParse(Console.ReadLine(), out volunteerId) ? volunteerId : throw new BO.BlWrongInputException("Invalid choice");
                            Console.WriteLine("Enter call id:");
                            int assignmentIdChoose = int.TryParse(Console.ReadLine(), out assignmentId) ? assignmentId : throw new BO.BlWrongInputException("Invalid choice");
                            s_bl.Call.ChooseCall(volunteerIdChoose, assignmentIdChoose);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

            }
            while (choice != BO.CallMenu.Exit);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    /// <summary>
    /// A method to create a new call for adding or updating
    /// </summary>
    /// <returns></returns>
    /// <exception cref="BO.BlWrongInputException"></exception>
    private static BO.Call CreateBoCall()
    {
        Console.WriteLine("Enter new Call's Properties (call id, call type, description, address, open, maximum call end time)");
        return new BO.Call
        {
            CallId = int.TryParse(Console.ReadLine(), out int callId) ? callId : throw new BO.BlWrongInputException("Invalid choice"),
            CallType = BO.CallType.TryParse(Console.ReadLine(), out BO.CallType callType) ? callType : throw new BO.BlWrongInputException("Invalid choice"),
            Description = Console.ReadLine(),
            Address = Console.ReadLine() ?? throw new BO.BlWrongInputException("Invalid choice"),
            Latitude = 0, // Going to be updated by the method
            Longitude = 0, // Going to be updated by the method
            Open = DateTime.TryParse(Console.ReadLine(), out DateTime open) ? open : throw new BO.BlWrongInputException("Invalid choice"),
            MaxEnd = DateTime.TryParse(Console.ReadLine(), out DateTime maxEnd) ? maxEnd : null,
            CallStatus = BO.CallStatus.Open,// Irrelevant for updating a call
            CallAssignLst = null // Irrelevant for updating a call
        };
    
    }
    /// <summary>
    /// A method to create a new volunteer for adding or updating
    /// </summary>
    /// <returns></returns>
    /// <exception cref="BO.BlWrongInputException"></exception>
    private static BO.Volunteer CreateBoVolunteer()
    {
        Console.WriteLine("Enter Volunteer's Properties (id, full name, phone, email, password, address, role, is active, max distance, distance type)");
        var newVolunteer = new BO.Volunteer
        {
            Id = int.TryParse(Console.ReadLine(), out int id) ? id : throw new BO.BlWrongInputException("Invalid choice"),
            FullName = Console.ReadLine() ?? throw new BO.BlWrongInputException("Invalid choice"),
            PhoneNumber = Console.ReadLine() ?? throw new BO.BlWrongInputException("Invalid choice"),
            Email = Console.ReadLine() ?? throw new BO.BlWrongInputException("Invalid choice"),
            Password = Console.ReadLine(),
            Address = Console.ReadLine(),
            Latitude = 0, // Going to be updated by the method
            Longitude = 0, // Going to be updated by the method
            Role = BO.Role.TryParse(Console.ReadLine(), out BO.Role role) ? role : throw new BO.BlWrongInputException("Invalid choice"),
            IsActive = bool.TryParse(Console.ReadLine(), out bool isActive) ? isActive : throw new BO.BlWrongInputException("Invalid choice"),
            MaxDistance = double.TryParse(Console.ReadLine(), out double maxDistance) ? maxDistance : null,
            DistanceType = BO.DistanceType.TryParse(Console.ReadLine(), out BO.DistanceType distanceType) ? distanceType : throw new BO.BlWrongInputException("Invalid choice"),
            HandledCalls = 0, // Irrelevant for updating a volunteer
            CancelledCalls = 0, // Irrelevant for updating a volunteer
            ExpiredCallsByVol = 0, // Irrelevant for updating a volunteer
            CallInProgress = null // Irrelevant for updating a volunteer
        };
        return newVolunteer;
    }
}
