namespace BlApi;
/// <summary>
/// a factory class to get the Bl object
/// </summary>
public static class Factory
{
    public static IBl Get() => new BlImplementation.Bl();
}
