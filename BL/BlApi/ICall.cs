namespace BlApi;

/// <summary>
/// a interface for the Call
/// </summary>
public interface ICall : IObservable
{
    int[] QuantityByStatus();
    IEnumerable<BO.CallInList> CallsList (BO.CallInListProp? filter = null, object? value = null, BO.CallInListProp? sort = null);
    BO.Call CallDetails(int id);
    void UpdateCall(BO.Call call);
    void DeleteCall(int id);
    void AddCall(BO.Call call);
    IEnumerable<BO.ClosedCallInList>  ClosedCallsInList(int id, BO.CallType? filter = null, BO.ClosedCallInListProp? sort = null);
    IEnumerable<BO.OpenCallInList> OpenCallsInList(int id, BO.CallType? filter = null, BO.OpenCallInListProp? sort = null);
    void CloseCall(int volunteerId, int assignmentId);
    void CancelCall(int volunteerId, int assignmentId);
    void ChooseCall (int volunteerId, int callId);
    int? GetLastAssign(int callId);
    string GetMapImageWithRoutes(string origin, string destination);//a method that returns a map image with the route between the origin and the destination
    string MapWithOpenCalls(int volunteerId);//a method that returns a map image with the open calls and the volunteer location

}
