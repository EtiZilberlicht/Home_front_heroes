namespace BlApi;

/// <summary>
/// a interface for the Admin
/// </summary>

public interface IAdmin
{
    DateTime GetClock();
    void PromoteClock(BO.TimeUnits timeUnits);
    TimeSpan GetRiskRange();
    void SetRiskRange(TimeSpan timeSpan);
    void Reset();
    void Initialize();
    void AddConfigObserver(Action configObserver);
    void RemoveConfigObserver(Action configObserver);
    void AddClockObserver(Action clockObserver);
    void RemoveClockObserver(Action clockObserver);
    void StartSimulator(int interval); //stage 7
    void StopSimulator(); //stage 7

}
