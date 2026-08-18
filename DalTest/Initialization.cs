namespace DalTest;
using DalApi;
using DO;
using System;
using System.Runtime.InteropServices;

public static class Initialization
{

    private static IDal? s_dal;//stage 2
    private static readonly Random s_rand = new();//stage1
    private const int MIN_ID = 20000000;
    private const int MAX_ID = 40000000;
    /// <summary>
    /// This method creates a list of volunteers with random values
    /// </summary>
    private static void createVolunteers()
    {
        // range of id's for volunteers

        s_dal!.Volunteer.Create(new(328491782, "Tzvi Cohen", "0543646173", "tzvi54@gmail.com", Role.Manager, true, DistanceType.Air, /*"Tzvi111?"*/ "Mi72iSJLl0VF4CHtyRSf7w==", "Ben-Gurion 34, Bnei Brak", 32.0898928, 34.8228776, 20));// single manager

        string[] volunteerNames =
            { 
            "Avraham Levi",
            "Itzhak Ben - David",
            "Yaakov Berg",
            "Sari Eliach",
            "Rivka Green",
            "Rachel Klein",
            "Leah Segal",
            "Chagit Asulin",
            "Eti Zilberlicht",
            "Efrat Amar",
            "Nati Lev",
            "Noam Bettan",
            "Akiva Turgeman",
            "Ishai Ribo",
            "Sivan Rahav - Meir"
        }; // names of volunteers
        string[] volunteerEmails =
            { "avi", "itzhak", "kobi", "sari", "rivki", "racheli", "leah", "chagit", "eti", "efrat", "nati", "noam", "akiva", "ishai", "sivan"};// begginings of emails
        string[] volunteerAdresses =
            {
                "Natan Hanavi 1, Bnei Brak",
                "Habanim 3 Bnei Brak",
                "Ami 7, Bnei Brak",
                "Ami 5, Bnei Brak",
                "Harav kuk 34, Bnei Brak",
                "Haim Pearl 17, Bnei Brak",
                "Haro'e 20, Ramat Gan",
                "Frankfurter 3, Petach Tikva",
                "Atarot 22, Ranat Gan",
                "Aharon 13, Givat Shmuel",
                "Yoni Netanyahu 16, Givat Shmuel",
                "Herzel 71, Ramat Gan",
                "Yehuda Hanasi 13, Elad",
                "Moshe Sharet 16, Petach Tikva",
                "Etzel 24, Ramat Gan" 
            };// addresses of volunteers
        double[] volunteerCoordinates =
            {
            34.823259, 32.088795,
            34.824798, 32.085179,
            34.824375, 32.086292,
            34.8244319, 32.0858984,
            34.7466289, 32.0238401,
            34.828015, 32.090922,
            34.818231, 32.083844,
            34.881441, 32.085453,
            34.820905, 32.074015,
            34.848674, 32.07687,
            34.8552373, 32.0738633,
            34.814819, 32.086237,
            35.106926, 32.80376,
            34.888645, 32.075437,
            34.8343339, 32.0661373
        }; // coordinates of volunteers, longitude first, then latitude
        string[] passwords =
        {
            "Avi123!?",//Avraham Levi
            "Itzhak456@",//Itzhak Ben - David
            "Kobi789#",//Yaakov Berg
            "Sarah1$2",//Sari Eliach
            "Rivki3%4",//Rivka Green
            "Racheli5&6",//Rachel Klein
            "Leah7*88",//Leah Segal
            "Chagit90(",//Chagit Asulin
            "Eti1234)",//Eti Zilberlicht
            "Efrat34=",//Efrat Amar
            "Nati56++",//Nati Lev
            "Noam78?!",//Noam Bettan
            "Akiva90!",//Akiva Turgeman
            "Ishai12@",//Ishai Ribo
            "Sivan34#"//Sivan Rahav - Meir
        };
        string[] volunteerPasswordsEncrypted =
        {
            "3TRnLkQxWzFbe75Y1PqmoA==",//
            "DEovCLuvzd1LbsvHYGllqA==",//
            "JVNogXifjtr/NKtyE76YTA==",//
            "9R8U36NRZHPr6+ak/7FUUA==",//
            "7rZMqTOBKaKIWzmvIEYRiA==",//
            "sYjWpBIeRn8kCqzjwVF0xw==",//
            "xCZlm1a/aJeqWeAlv+KsRg==",//
            "NffnVNxY9sHBCPkV4QNOlw==",//
            "d+W/PysovWRLd1Z/LqXVMg==",//
            "gn5pl+uYNda9SX+f/8Vd1Q==",//
            "t2S2vO+BJiUpa9bvHCnpkw==",//
            "x9y8jregaz383Mem3mVwRA==",//
            "EFV2S8/bcWGGN+kHomvfbg==",//
            "3wFg5DNQSEVqdxQTRtYT8Q==",//
            "fl38yGsEvftloGVfUmcrZQ=="
        };


        int id;
        for (int i = 0; i < volunteerNames.Length; i++)
        {
            do
            {
                id = s_rand.Next(MIN_ID, MAX_ID);
                id = id * 10 + lastDigit(id.ToString()); // create a valid Israeli ID
            }while (s_dal!.Volunteer.Read(id) != null); // make sure the id is unique
            string name = volunteerNames[i];
            string phone = "05"; // phone number prefix
            int phoneNum = s_rand.Next(10000000, 99999999); // 8 digits phone number
            phone += phoneNum.ToString();
            string email = volunteerEmails[i];
            int emailNum = s_rand.Next(100, 999);
            email += emailNum.ToString() + "@gmail.com";
            Role role = Role.Volunteer;
            bool isActive = true;
            DistanceType distanceType = DistanceType.Air;
            //string password = s_rand.Next(10000, 99999).ToString(); // 5 digits password
            string password = volunteerPasswordsEncrypted[i];
            string address = volunteerAdresses[i];
            double latitude = volunteerCoordinates[2 * i + 1];
            double? longitude = volunteerCoordinates[2 * i];
            double maxDistance = Math.Round(15 + s_rand.NextDouble() * 15, 2); // distance between 15 and 30 km
            s_dal!.Volunteer.Create(new(id, name, phone, email, role, isActive, distanceType, password, address, latitude, longitude, maxDistance));
        }
    }

    /// <summary>
    /// Finds the last digit of an Israeli ID
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private static int lastDigit(string id)
    {
        int sum = 0;
        for (int i = 0; i < 8; i++)
        {
            int digit = int.Parse(id[i].ToString());
            int weight = (i % 2 == 0) ? digit : digit * 2;
            if (weight > 9) { weight -= 9; }
            sum += weight;
        }
        int result = sum % 10;
        return result == 0? 0 : 10 - result;
    }

    /// <summary>
    /// This method creates a list of calls with random values
    /// </summary>
    private static void createCalls()
    {
        string[] callAddresses =
        {
            "Jabotinsky 12, Bnei Brak",
            "Herzl 34, Ramat Gan",
            "Rabbi Akiva 5, Elad",
            "Rothschild 45, Petach Tikva",
            "HaRav Kook 7, Givat Shmuel",
            "Ben Gurion 23, Bnei Brak",
            "Arlozorov 16, Ramat Gan",
            "HaRav Yosef Karo 11, Elad",
            "HaHistadrut 54, Petach Tikva",
            "HaNassi 2, Givat Shmuel",
            "Shderot HaShalom 8, Bnei Brak",
            "Aluf David 29, Ramat Gan",
            "Haim Weizman 19, Elad",
            "Kaplan 36, Petach Tikva",
            "HaRav Herzog 14, Givat Shmuel",
            "Chazon Ish 40, Bnei Brak",
            "Bialik 22, Ramat Gan",
            "Mishkanot Yaakov 10, Elad",
            "Pinsker 6, Petach Tikva",
            "HaPardes 33, Givat Shmuel",
            "Rabbi Dessler 18, Bnei Brak",
            "Eli Cohen 7, Ramat Gan",
            "Chafetz Chaim 27, Elad",
            "Geula 12, Petach Tikva",
            "Shderot HaNitzanim 5, Givat Shmuel",
            "Hahagana 31, Bnei Brak",
            "Derech Yerushalayim 15, Ramat Gan",
            "Meir Ariel 9, Elad",
            "Neot Avraham 26, Petach Tikva",
            "Eshkol 20, Givat Shmuel",
            "Rav Shach 24, Bnei Brak",
            "Ramat Amidar 17, Ramat Gan",
            "HaAri HaKadosh 12, Elad"
        }; // addresses of calls
        double[] callCoordinates = new double[]
        {
            32.0863, 34.8358,
            32.0825, 34.8147,
            32.0506, 34.9578,
            32.0888, 34.8764,
            32.0784, 34.8483,
            32.0880, 34.8332,
            32.0842, 34.8106,
            32.0531, 34.9602,
            32.0853, 34.8775,
            32.0779, 34.8512,
            32.0845, 34.8364,
            32.0869, 34.8196,
            32.0492, 34.9558,
            32.0901, 34.8798,
            32.0768, 34.8490,
            32.0857, 34.8325,
            32.0861, 34.8102,
            32.0517, 34.9589,
            32.0914, 34.8731,
            32.0755, 34.8508,
            32.0860, 34.8351,
            32.0848, 34.8169,
            32.0511, 34.9598,
            32.0882, 34.8769,
            32.0781, 34.8497,
            32.0852, 34.8346,
            32.0822, 34.8119,
            32.0499, 34.9565,
            32.0906, 34.8782,
            32.0772, 34.8521,
            32.0877, 34.8368, 
            32.0854, 34.8123, 
            32.0519, 34.9594
        }; // coordinates of calls, latitude first, then longitude
        int i = 0;
        for (; i < 33; i++)
        {
            for (int j = 0; j < 2; j++) // create 2 calls for each address
            {
                CallType callType = (CallType)s_rand.Next(0, 7);
                string description;
                switch (callType) // create a description for the call
                {
                    case CallType.Babysitting:
                        description = $"Babysitting on {s_rand.Next(1, 6)} young children and {s_rand.Next(0, 3)} babies";
                        break;
                    case CallType.Laundry:
                        description = "Help with laundry";
                        break;
                    case CallType.Ironing:
                        description = $"Ironing {(IronType)s_rand.Next(0, 3)}";
                        break;
                    case CallType.GroceryShopping:
                        description = $"{(ShoppingType)s_rand.Next(0, 2)} grocery Shopping";
                        break;
                    case CallType.Cooking:
                        description = $"Cooking {(CookingType)s_rand.Next(0, 3)}";
                        break;
                    case CallType.Cleaning:
                        description = "Cleaning the house";
                        break;
                    case CallType.Transportation:
                        description = $"{(TransportationType)s_rand.Next(0, 2)} Transportation";
                        break;
                    default:
                        description = "No description";
                        break;
                }
                string address = callAddresses[i];
                double latitude = callCoordinates[2 * i];
                double longitude = callCoordinates[2 * i + 1];

                // the call was opened between 7 days ago and now
                DateTime open = s_dal!.Config.Clock with { };
                open = open.AddDays(-7);
                open = open.AddMinutes(s_rand.Next((int)(new TimeSpan(7, 0, 0, 0).TotalMinutes)));

                // the call should be closed between the opening and 3 days after
                DateTime? maxEnd = null;
                if (i % 15 != 0)
                {
                    maxEnd = open with { };
                    maxEnd = ((DateTime)maxEnd).AddDays(1);
                    maxEnd = ((DateTime)maxEnd).AddMinutes(s_rand.Next((int)(new TimeSpan(10, 0, 0, 0).TotalMinutes)));
                }
                s_dal!.Call.Create(new(0, callType, address, latitude, longitude, open, description, maxEnd));

            }
        }
    }

    /// <summary>
    /// This method creates a list of assignments with random values
    /// </summary>
    private static void createAssignments()
    {
        // bring all calls and volunteers
        List<int> volWithOpenCall = new List<int>(); // a list of volunteers with open calls
        List<Call> calls = s_dal!.Call.ReadAll().ToList();
        List<Volunteer> volunteers = s_dal!.Volunteer.ReadAll().ToList();
        bool afterCanceled = false;
        DateTime newStartAfterCanceled = new DateTime(1000, 01, 01, 00, 00, 00);
        for (int i = 0; i < calls.Count() - 15; i++) // maches every call with a volunteer except the last 15 calls
        {
            int callId = calls[i].Id;
            int volunteerId;
            do {
                volunteerId = s_rand.Next(0, volunteers.Count());
                volunteerId = volunteers[volunteerId].Id;
            } // random volunteer
            while ((volWithOpenCall.Contains(volunteerId)));

            // the assignment starts between the opening of the call max end of the call
            DateTime start;
            if (!afterCanceled)
                start = calls[i].Open;
            else 
                start = newStartAfterCanceled;
            int rangeStart = (int)(s_dal!.Config.Clock - start).TotalMinutes;
            if (calls[i].MaxEnd is not null && calls[i].MaxEnd < s_dal!.Config.Clock)
                rangeStart = (int)(calls[i].MaxEnd! - start).Value.TotalMinutes;
            start = start.AddMinutes(s_rand.Next(rangeStart));
            DateTime? end = null;
            AssignmentEnd? assignmentEnd = null;
            if ((i % 5 != 0) && !(afterCanceled && (i % 4 == 0)))
            {
                end = start with { };
                int rangeEnd = (int)((TimeSpan)(s_dal!.Config.Clock - end)).TotalMinutes;
                end = ((DateTime)end).AddMinutes(s_rand.Next(rangeEnd));
                if (calls[i].MaxEnd == null)
                {
                    assignmentEnd = (AssignmentEnd)s_rand.Next(0, 3);
                }
                else
                {
                    if (end >= calls[i].MaxEnd)
                    {
                        assignmentEnd = AssignmentEnd.ExpiredCanceled;
                        end = calls[i].MaxEnd;
                    }
                    else
                    {
                        assignmentEnd = (AssignmentEnd)s_rand.Next(0, 3);
                    }
                }
                if ((assignmentEnd == AssignmentEnd.ManagerCanceled || assignmentEnd == AssignmentEnd.SelfCanceled) && (i % 6 == 0))
                {
                    i--; // if the assignment was canceled, create a new one
                    afterCanceled = true;
                    newStartAfterCanceled = (DateTime)end!;
                }
                else
                    afterCanceled = false;
            }

            else if (afterCanceled && (i % 4 == 0))
                afterCanceled = false;
            if(end == null)
                volWithOpenCall.Add(volunteerId);
            s_dal!.Assignment.Create(new(0, callId, volunteerId, start, end, assignmentEnd));
        }
    }


    /// <summary>
    /// This method reset and than initializes the system with random values
    /// </summary>

    public static void Do()
    {
        //s_dal = dal ?? throw new NullReferenceException("DAL object can not be null!");
        s_dal = DalApi.Factory.Get;//stage 4
        Console.WriteLine("Reset Configuration values and Lists values");
        s_dal.ResetDB();
        Console.WriteLine("Initializing Volunteers list, Calls list and Assoignments list");
        createVolunteers();
        createCalls();
        createAssignments();

    }
}
