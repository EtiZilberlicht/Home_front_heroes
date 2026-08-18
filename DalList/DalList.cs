namespace Dal;
using DalApi;
/// <summary>
/// Implements the IDal interface by initializing all the interfaces and implementing the Reset method
/// </summary>
sealed internal class DalList : IDal
{
    //regualr singleton
    //public static IDal Instance { get; } = new DalList();
    //private DalList() { }

    //Thread safe and Lazy initialization singleton
    public static DalList Instance => Nested.instance;
    private static class Nested
    {
        internal static readonly DalList instance = new DalList();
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
