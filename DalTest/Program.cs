namespace DalTest;
using Dal;
using DalApi;
using DO;
using System.Data.SqlTypes;

internal class Program
{

    //static readonly IDal s_dal = new DalList();//stage 2
    //static readonly IDal s_dal = new DalXml();//stage 3
    static readonly IDal s_dal = Factory.Get; //stage 4

    static void Main(string[] args)
    {
        try
        {
            Menu choice;
            do
            {
                Console.WriteLine($@"Main menu:
Choose one of the following:
0: Exit
1: Volunteer
2: Call
3: Assignment
4: Initialization
5: Print All
6: Config
7: Reset All");
                if (!Menu.TryParse(Console.ReadLine(), out choice))
                    throw new WrongInputException("Invalid input");
                switch (choice)
                {
                    case Menu.SubMenuVolunteer:
                        CRUDToEntity("Volunteer");
                        break;
                    case Menu.SubMenuCall:
                        CRUDToEntity("Call");
                        break;
                    case Menu.SubMenuAssignment:
                        CRUDToEntity("Assignment");
                        break;
                    case Menu.Initialization:
                        InitializationMethod();
                        break;
                    case Menu.PrintAll:
                        PrintAll();
                        break;
                    case Menu.SubMenuConfig:
                        ConfigMenu();
                        break;
                    case Menu.ResetAll:
                        ResetAll();
                        break;
                    default:
                        break;
                }
            }
            while (choice != Menu.Exit);

        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

    }

    /// <summary>
    /// General CRUD function depends on the choice of the entity
    /// </summary>
    /// <param name="entity">According to the user's choice, can be a Volunteer, a Call or an Assignment</param>
    private static void CRUDToEntity(string entity)
    {
        try
        {
            CRUD choice;
            do
            {
                Console.WriteLine($@"Sub Menu of {entity}:
Choose one of the following:
0: Exit
1: Create
2: Read
3: Read All
4: Update
5: Delete
6: Delete All");
                if (!CRUD.TryParse(Console.ReadLine(), out choice))
                    throw new WrongInputException("Invalid input");
                switch (choice)
                {
                    case CRUD.Create:
                        Create(entity);
                        break;
                    case CRUD.Read:
                        Read(entity);
                        break;
                    case CRUD.ReadAll:
                        ReadAll(entity);
                        break;
                    case CRUD.Update:
                        Update(entity);
                        break;
                    case CRUD.Delete:
                        Delete(entity);
                        break;
                    case CRUD.DeleteAll:
                        DeleteAll(entity);
                        break;
                    default:
                        break;
                }
            }
            while (choice != CRUD.Exit);
        }
        catch (Exception e) { Console.WriteLine(e.Message); }

    }

    /// <summary>
    /// Creates an entity's object and adds to the right list
    /// </summary>
    /// <param name="entity">According to the user's choice, can be a Volunteer, a Call or an Assignment</param>
    private static void Create(string entity)
    {
        try
        {
            switch (entity)
            {
                case "Volunteer":
                    {
                        Console.WriteLine("Enter id, name, phone number, email, role, is active, distance type, password, adress, latitude, longitude and max distance:");
                        if(!int.TryParse(Console.ReadLine(), out int id))
                            throw new WrongInputException("Wrong input");
                        string? name = Console.ReadLine() ?? throw new WrongInputException("Wrong input");
                        string? phone = Console.ReadLine() ?? throw new WrongInputException("Wrong input");
                        string? email = Console.ReadLine() ?? throw new WrongInputException("Wrong input"); 
                        if(!Role.TryParse(Console.ReadLine(), out Role role))
                            throw new WrongInputException("Wrong input");
                        if(!bool.TryParse(Console.ReadLine(), out bool isActive))
                            throw new WrongInputException("Wrong input");
                        if(!DistanceType.TryParse(Console.ReadLine(), out DistanceType distanceType))
                            throw new WrongInputException("Wrong input");
                        string? password = Console.ReadLine();
                        string? address = Console.ReadLine();
                        if (!double.TryParse(Console.ReadLine(), out double latitude))
                            throw new WrongInputException("Wrong input");
                        if(!double.TryParse(Console.ReadLine(), out double longitude))
                            throw new WrongInputException("Wrong input");
                        if(!double.TryParse(Console.ReadLine(), out double maxDistance))
                            throw new WrongInputException("Wrong input");
                        Volunteer v = new(id, name, phone, email, role, isActive, distanceType, password, address, latitude, longitude, maxDistance);
                        s_dal!.Volunteer.Create(v);
                        break;
                    }
                case "Call":
                    {
                        Console.WriteLine("Enter call type, description, address, latitude, longitude, open date and maximum end date (in format dd/mm/yyyy hh:mm:ss):");
                        if(!CallType.TryParse(Console.ReadLine(), out CallType callType))
                            throw new WrongInputException("Wrong input");
                        string? description = Console.ReadLine() ?? throw new WrongInputException("Wrong input");
                        string? address = Console.ReadLine() ?? throw new WrongInputException("Wrong input");
                        if (!double.TryParse(Console.ReadLine(), out double latitude))
                            throw new WrongInputException("Wrong input");
                        if (!double.TryParse(Console.ReadLine(), out double longitude))
                            throw new WrongInputException("Wrong input");
                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime open))
                            throw new WrongInputException("Wrong input");
                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime maxEnd))
                            throw new WrongInputException("Wrong input");
                        Call c = new(0, callType, address, latitude, longitude, open, description, maxEnd);
                        s_dal!.Call.Create(c);
                        break;
                    }
                case "Assignment":
                    {
                        Console.WriteLine("Enter call id, volunteer id, start date, end date (in format dd/mm/yyyy hh:mm:ss) and assignment end type:");
                        if(!int.TryParse(Console.ReadLine(), out int callId))
                            throw new WrongInputException("Wrong input");
                        if(!int.TryParse(Console.ReadLine(), out int volunteerId))
                            throw new WrongInputException("Wrong input");
                        if(!DateTime.TryParse(Console.ReadLine(), out DateTime start))
                            throw new WrongInputException("Wrong input");
                        if(!DateTime.TryParse(Console.ReadLine(), out DateTime end))
                            throw new WrongInputException("Wrong input");
                        if(!AssignmentEnd.TryParse(Console.ReadLine(), out AssignmentEnd assignmentEnd))
                            throw new WrongInputException("Wrong input");
                        Assignment a = new(0, callId, volunteerId, start, end, assignmentEnd);
                        s_dal!.Assignment.Create(a);
                        break;
                    }
                default:
                    break;
            };
        }
        catch (Exception e) { Console.WriteLine(e.Message); }

    }

    /// <summary>
    /// Prints a particular entity's object according to the ID number input
    /// </summary>
    /// <param name="entity">According to the user's choice, can be a Volunteer, a Call or an Assignment</param>
    private static void Read(string entity)
    {
        try
        {
            switch (entity)
            {
                case "Volunteer":
                    {
                        Console.WriteLine("Enter id:");
                        if(!int.TryParse(Console.ReadLine(), out int id))
                            throw new WrongInputException("Wrong input");
                        Console.WriteLine(s_dal!.Volunteer.Read(id));
                        break;
                    }
                case "Call":
                    {
                        Console.WriteLine("Enter id:");
                        if(!int.TryParse(Console.ReadLine(), out int id))
                            throw new WrongInputException("Wrong input");
                        Console.WriteLine(s_dal!.Call.Read(id));
                        break;
                    }
                case "Assignment":
                    {
                        Console.WriteLine("Enter id:");
                        if(!int.TryParse(Console.ReadLine(), out int id))
                            throw new WrongInputException("Wrong input");
                        Console.WriteLine(s_dal!.Assignment.Read(id));
                        break;
                    }
                default:
                    break;
            };
        }
        catch (Exception e) { Console.WriteLine(e.Message); }

    }

    /// <summary>
    /// Prints the Entity's list
    /// </summary>
    /// <param name="entity">According to the user's choice, can be a Volunteer, a Call or an Assignment</param>
    private static void ReadAll(string entity)
    {
        switch (entity)
        {
            case "Volunteer":
                {
                    foreach (var item in s_dal!.Volunteer.ReadAll())
                        Console.WriteLine(item);
                    break;
                }
            case "Call":
                {
                    foreach (var item in s_dal!.Call.ReadAll())
                        Console.WriteLine(item);
                    break;
                }
            case "Assignment":
                {
                    foreach (var item in s_dal!.Assignment.ReadAll())
                        Console.WriteLine(item);
                    break;
                }
            default:
                break;
        };

    }

    /// <summary>
    /// Updates a particular entity's object in the right list, according to the ID number input
    /// </summary>
    /// <param name="entity">According to the user's choice, can be a Volunteer, a Call or an Assignment</param>
    private static void Update(string entity)
    {
        try
        {
            switch (entity)
            {
                case "Volunteer":
                    {
                        Console.WriteLine("Enter id:");
                        if(!int.TryParse(Console.ReadLine(), out int id))
                            throw new WrongInputException("Wrong input");
                        Console.WriteLine(s_dal!.Volunteer.Read(id));
                        Console.WriteLine("Enter name, phone number, email, role, is active, distance type, password, adress, latitude, longitude and max distance:");
                        string? name = Console.ReadLine() ?? throw new WrongInputException("Wrong input");
                        string? phone = Console.ReadLine() ?? throw new WrongInputException("Wrong input"); 
                        string? email = Console.ReadLine() ?? throw new WrongInputException("Wrong input");
                        if(!Role.TryParse(Console.ReadLine(), out Role role))
                            throw new WrongInputException("Wrong input");
                        if(!bool.TryParse(Console.ReadLine(), out bool isActive))
                            throw new WrongInputException("Wrong input");
                        if(!DistanceType.TryParse(Console.ReadLine(), out DistanceType distanceType))
                            throw new WrongInputException("Wrong input");
                        string? password = Console.ReadLine() ?? throw new WrongInputException("Wrong input");
                        string? address = Console.ReadLine() ?? throw new WrongInputException("Wrong input");
                        if(!double.TryParse(Console.ReadLine(), out double latitude))
                            throw new WrongInputException("Wrong input");
                        if(!double.TryParse(Console.ReadLine(), out double longitude))
                            throw new WrongInputException("Wrong input");
                        if(!double.TryParse(Console.ReadLine(), out double maxDistance))
                            throw new WrongInputException("Wrong input");
                        Volunteer v = new(id, name, phone, email, role, isActive, distanceType, password, address, latitude, longitude, maxDistance);
                        s_dal!.Volunteer.Update(v);
                        break;
                    }
                case "Call":
                    {
                        Console.WriteLine("Enter id:");
                        if(!int.TryParse(Console.ReadLine(), out int id))
                            throw new WrongInputException("Wrong input");
                        Console.WriteLine(s_dal!.Call.Read(id));
                        Console.WriteLine("Enter call type, description, address, latitude, longitude, open date maximum end date:");
                        if(!CallType.TryParse(Console.ReadLine(), out CallType callType))
                            throw new WrongInputException("Wrong input");
                        string? description = Console.ReadLine() ?? throw new WrongInputException("Wrong input"); 
                        string? address = Console.ReadLine() ?? throw new WrongInputException("Wrong input");
                        if(!double.TryParse(Console.ReadLine(), out double latitude))
                            throw new WrongInputException("Wrong input");
                        if(!double.TryParse(Console.ReadLine(), out double longitude))
                            throw new WrongInputException("Wrong input");
                        if(!DateTime.TryParse(Console.ReadLine(), out DateTime open))
                            throw new WrongInputException("Wrong input");
                        if(!DateTime.TryParse(Console.ReadLine(), out DateTime maxEnd))
                            throw new WrongInputException("Wrong input");
                        Call c = new(id, callType, address, latitude, longitude, open, description, maxEnd);
                        s_dal!.Call.Update(c);
                        break;
                    }
                case "Assignment":
                    {
                        Console.WriteLine("Enter id:");
                        if(!int.TryParse(Console.ReadLine(), out int id))
                            throw new WrongInputException("Wrong input");
                        Console.WriteLine(s_dal!.Assignment.Read(id));
                        Console.WriteLine("Enter call id, volunteer id, start date, end date and assignment end type:");
                        if(!int.TryParse(Console.ReadLine(), out int callId))
                            throw new WrongInputException("Wrong input");
                        if(!int.TryParse(Console.ReadLine(), out int volunteerId))
                            throw new WrongInputException("Wrong input");
                        if(!DateTime.TryParse(Console.ReadLine(), out DateTime start))
                            throw new WrongInputException("Wrong input");
                        if(!DateTime.TryParse(Console.ReadLine(), out DateTime end))
                            throw new WrongInputException("Wrong input");
                        if(!AssignmentEnd.TryParse(Console.ReadLine(), out AssignmentEnd assignmentEnd))
                            throw new WrongInputException("Wrong input");
                        Assignment a = new(id, callId, volunteerId, start, end, assignmentEnd);
                        s_dal!.Assignment.Update(a);
                        break;
                    }
                default:
                    break;
            };
        }
        catch (Exception e) { Console.WriteLine(e.Message); }
    }

    /// <summary>
    /// Deletes a particular entity's object in the right list, according to the ID number input
    /// </summary>
    /// <param name="entity">According to the user's choice, can be a Volunteer, a Call or an Assignment</param>
    private static void Delete(string entity)
    {
        try
        {
            switch (entity)
            {
                case "Volunteer":
                    {
                        Console.WriteLine("Enter id:");
                        if(!int.TryParse(Console.ReadLine(), out int id))
                            throw new WrongInputException("Wrong input");
                        s_dal!.Volunteer.Delete(id);
                        break;
                    }
                case "Call":
                    {
                        Console.WriteLine("Enter id:");
                        if(!int.TryParse(Console.ReadLine(), out int id))
                            throw new WrongInputException("Wrong input");
                        s_dal!.Call.Delete(id);
                        break;
                    }
                case "Assignment":
                    {
                        Console.WriteLine("Enter id:");
                        if(!int.TryParse(Console.ReadLine(), out int id))
                            throw new WrongInputException("Wrong input");
                        s_dal!.Assignment.Delete(id);
                        break;
                    }
                default:
                    break;
            };
        }
        catch (Exception e) { Console.WriteLine(e.Message); }
    }

    /// <summary>
    /// Deletes the entity's list
    /// </summary>
    /// <param name="entity">According to the user's choice, can be a Volunteer, a Call or an Assignment</param>
    private static void DeleteAll(string entity)
    {
        switch (entity)
        {
            case "Volunteer":
                {
                    s_dal!.Volunteer.DeleteAll();
                    break;
                }
            case "Call":
                {
                    s_dal!.Call.DeleteAll();
                    break;
                }
            case "Assignment":
                {
                    s_dal!.Assignment.DeleteAll();
                    break;
                }
            default:
                break;
        };
    }

    /// <summary>
    /// Initializes all entity lists
    /// </summary>
    private static void InitializationMethod()
    {
        Initialization.Do();
    }

    /// <summary>
    /// Prints all entity lists
    /// </summary>
    private static void PrintAll()
    {
        foreach (var item in s_dal!.Volunteer.ReadAll())
            Console.WriteLine(item);
        foreach (var item in s_dal!.Call.ReadAll())
            Console.WriteLine(item);
        foreach (var item in s_dal!.Assignment.ReadAll())
            Console.WriteLine(item);
    }

    /// <summary>
    /// Displays the configuration entity menu and, depending on the selection, activates the desired functions
    /// </summary>
    private static void ConfigMenu()
    {
        try
        {
            ConMenu choice;
            do
            {
                Console.WriteLine($@"Config menu:
Choose one of the following:
0: Exit
1: Minutes Promote
2: Hours Promote
3: Days Promote
4: Month Promote
5: Year Promote
6: Display Clock 
7: New Config
8: Show Config
9: Reset");
                if (!ConMenu.TryParse(Console.ReadLine(), out choice))
                    throw new WrongInputException("Invalid input");
                switch (choice)
                {
                    case ConMenu.MinutesPromote:
                        s_dal!.Config.Clock = s_dal!.Config.Clock.AddMinutes(1);
                        Console.WriteLine(s_dal!.Config.Clock);
                        break;
                    case ConMenu.HoursPromote:
                        s_dal!.Config.Clock = s_dal!.Config.Clock.AddHours(1);
                        Console.WriteLine(s_dal!.Config.Clock);
                        break;
                    case ConMenu.DaysPromote:
                        s_dal!.Config.Clock = s_dal!.Config.Clock.AddDays(1);
                        Console.WriteLine(s_dal!.Config.Clock);
                        break;
                    case ConMenu.MonthPromote:
                        s_dal!.Config.Clock = s_dal!.Config.Clock.AddMonths(1);
                        Console.WriteLine(s_dal!.Config.Clock);
                        break;
                    case ConMenu.YearPromote:
                        s_dal!.Config.Clock = s_dal!.Config.Clock.AddYears(1);
                        Console.WriteLine(s_dal!.Config.Clock);
                        break;
                    case ConMenu.Clock:
                        Console.WriteLine(s_dal!.Config.Clock);
                        break;
                    case ConMenu.NewConfig:
                        NewConfig();
                        break;
                    case ConMenu.ShowConfig:
                        ShowConfig();
                        break;
                    case ConMenu.Reset:
                        Reset();
                        break;
                    default:
                        break;
                }
            }
            while (choice != ConMenu.Exit);
        }
        catch (Exception e) { Console.WriteLine(e.Message); }
    }

    /// <summary>
    /// Creates a new configuration (clock or risk range) according to the user's choice
    /// </summary>
    private static void NewConfig()
    {
        try
        {
            Console.WriteLine("Enter clock or risk range:");
            string? choice = Console.ReadLine();
            if (choice == "clock")
            {
                Console.WriteLine("Enter new date (in format mm/dd/yyyy hh:mm:ss):");
                if(!DateTime.TryParse(Console.ReadLine(), out DateTime date))
                    throw new WrongInputException("Wrong input");
                s_dal!.Config.Clock = date;
                Console.WriteLine(s_dal!.Config.Clock);
            }
            else if (choice == "risk range")
            {
                Console.WriteLine("Enter new risk range (in format (potential: d.)hh:mm:ss):");
                if(!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan range))
                    throw new WrongInputException("Wrong input");
                s_dal!.Config.RiskRange = range;
                Console.WriteLine(s_dal!.Config.RiskRange);
            }
        }
        catch (Exception e) { Console.WriteLine(e.Message); }
    }

    /// <summary>
    /// Prints a configuration (clock or risk range) according to the user's choice
    /// </summary>
    private static void ShowConfig()
    {
        Console.WriteLine("Enter clock or risk range:");
        string? choice = Console.ReadLine();
        if (choice == "clock")
            Console.WriteLine(s_dal!.Config.Clock);
        else if (choice == "risk range")
            Console.WriteLine(s_dal!.Config.RiskRange);
    }

    /// <summary>
    /// Resets the configurations
    /// </summary>
    private static void Reset()
    {
        s_dal!.Config.Reset();
    }

    /// <summary>
    /// Deletes all entity lists and resets configurations
    /// </summary>
    private static void ResetAll()
    {
        s_dal!.Volunteer.DeleteAll();
        s_dal!.Call.DeleteAll();
        s_dal!.Assignment.DeleteAll();
        s_dal!.Config.Reset();
    }

}
//using CoPilot for rehearsals and comments





