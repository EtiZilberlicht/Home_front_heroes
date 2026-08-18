using System.Runtime.CompilerServices;

namespace Dal;
internal static class Config
{
    // The id for calls
    internal const int startCallId = 1;
    private static int nextCallId = startCallId;
    internal static int NextCallId {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => nextCallId++; 
    }

    // The id for assignments
    internal const int startAssignmentId = 1;
    private static int nextAssignmentId = startAssignmentId;
    internal static int NextAssignmentId {
        [MethodImpl(MethodImplOptions.Synchronized)]
        get => nextAssignmentId++;
    }

    // The system clock

    internal static DateTime Clock { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } = DateTime.Now;

    // The range of time for a call to be considered risky
    internal static TimeSpan RiskRange { [MethodImpl(MethodImplOptions.Synchronized)] get; [MethodImpl(MethodImplOptions.Synchronized)] set; } = TimeSpan.FromDays(3);//GitHub Copilot suggested this value

    // Reset  method
    [MethodImpl(MethodImplOptions.Synchronized)]
    internal static void Reset()
    {
        nextCallId = startCallId;
        nextAssignmentId = startAssignmentId;
        Clock = DateTime.Now;
        RiskRange = TimeSpan.FromHours(2);
    }

  }
