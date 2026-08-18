namespace BlImplementation;
using DalTest;
using Helpers;
using System;
using System.Runtime.Versioning;

/// <summary>
/// a class that implements the IAdmin interface
/// </summary>
internal class AdminImplementation : BlApi.IAdmin 
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;//the dal instance

    /// <summary>
    /// a function that returns the current time
    /// </summary>
    /// <returns> System current time </returns>
    public DateTime GetClock()
    {
        return AdminManager.Now;
    }

    /// <summary>
    /// a function that returns the RiskRange property
    /// </summary>
    /// <returns> RiskRange property</returns>
    public TimeSpan GetRiskRange()
    {
        return AdminManager.RiskRange ;
    }

    /// <summary>
    /// a function that initializes the system
    /// </summary>
    public void Initialize()
    {
        AdminManager.ThrowOnSimulatorIsRunning(); 
        AdminManager.InitializeDB();
    }
    /// <summary>
    /// a function that promotes the clock by the given time units
    /// </summary>
    /// <param name="timeUnits"> type of time unit </param>
    public void PromoteClock(BO.TimeUnits timeUnits)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        switch (timeUnits)
        {
            case BO.TimeUnits.Minute:
                AdminManager.UpdateClock(AdminManager.Now.AddMinutes(1));
                break;
            case BO.TimeUnits.Hour:
                AdminManager.UpdateClock(AdminManager.Now.AddHours(1));
                break;
            case BO.TimeUnits.Day:
                AdminManager.UpdateClock(AdminManager.Now.AddDays(1));
                break;
            case BO.TimeUnits.Month:
                AdminManager.UpdateClock(AdminManager.Now.AddMonths(1));
                break;
            case BO.TimeUnits.Year:
                AdminManager.UpdateClock(AdminManager.Now.AddYears(1));
                break;
            default:
                break;

        }
    }
    /// <summary>
    /// a function that resets the system
    /// </summary>
    public void Reset()
    {
        AdminManager.ThrowOnSimulatorIsRunning(); 
        AdminManager.ResetDB();
    }
    /// <summary>
    /// a function that sets the RiskRange property
    /// </summary>
    /// <param name="timeSpan"> a time interval</param>
    public void SetRiskRange(TimeSpan timeSpan)
    {
        AdminManager.ThrowOnSimulatorIsRunning();
        AdminManager.RiskRange = timeSpan;
    }
    public void AddClockObserver(Action clockObserver) =>
    AdminManager.ClockUpdatedObservers += clockObserver;
    public void RemoveClockObserver(Action clockObserver) =>
    AdminManager.ClockUpdatedObservers -= clockObserver;
    public void AddConfigObserver(Action configObserver) =>
    AdminManager.ConfigUpdatedObservers += configObserver;
    public void RemoveConfigObserver(Action configObserver) =>
    AdminManager.ConfigUpdatedObservers -= configObserver;

    public void StartSimulator(int interval)  //stage 7
    {
        AdminManager.ThrowOnSimulatorIsRunning();  //stage 7
        AdminManager.Start(interval); //stage 7
    }
    public void StopSimulator() => AdminManager.Stop(); //stage 7
}
