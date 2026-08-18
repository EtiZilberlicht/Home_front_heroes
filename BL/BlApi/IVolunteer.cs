namespace BlApi;

/// <summary>
/// a interface for the Volunteer
/// </summary>
public interface IVolunteer : IObservable
{
    BO.Role Login(string userName, string password);
    IEnumerable<BO.VolunteerInList> RequestVolunteerList(bool? isActive = null, BO.VolunteerInListProp? sortBy = null);
    BO.Volunteer VolunteerDetails(int id);
    void UpdateVolunteer(int id, BO.Volunteer volunteer);
    void DeleteVolunteer(int id);
    void AddVolunteer(BO.Volunteer volunteer);
    int IdFromUser(string userName, string password);
    IEnumerable<BO.VolunteerInList> VolunteerList(BO.VolunteerInListProp? filter = null, object? value = null);
    string GetFirstStrongPassword(int id);


}

