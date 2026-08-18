namespace BlImplementation;

using System.Diagnostics;
using BlApi;
internal class Bl : IBl
{
    //public static Bl Instance => Nested.instance;
    //private static class Nested
    //{
    //    internal static readonly Bl instance = new Bl();
    //}
    public IVolunteer Volunteer { get; } = new VolunteerImplementation();//create a new instance of VolunteerImplementation

    public ICall Call { get; } = new CallImplementation();//create a new instance of CallImplementation

    public IAdmin Admin {  get; } = new AdminImplementation();//create a new instance of AdminImplementation
}
