namespace Dal;

internal static class DataSource
{
    internal static List<DO.Volunteer> s_Volunteers { get; } = new();
    internal static List<DO.Call> s_Calls { get; } = new();
    internal static List<DO.Assignment> s_Assignments { get; } = new();

}
