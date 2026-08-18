using DalApi;
using DO;
using System.Diagnostics;

namespace Dal;

sealed internal class DalXml : IDal
{
    //regualr singleton
    //public static IDal Instance { get; } = new DalXml();
    //private DalXml() { }

    //Thread safe and Lazy initialization singleton
    public static DalXml Instance => Nested.instance;
    private static class Nested
    {
        internal static readonly DalXml instance = new DalXml();
    }
    public IVolunteer Volunteer { get; } = new VolunteerImplementation();

    public ICall Call { get; } = new CallImplementation();

    public IAssignment Assignment { get; } = new AssignmentImplementation();

    public IConfig Config { get; } = new ConfigImplementation();

    public void ResetDB()
    {
        Volunteer.DeleteAll();
        Call.DeleteAll();
        Assignment.DeleteAll();
        Config.Reset();
    }
}
