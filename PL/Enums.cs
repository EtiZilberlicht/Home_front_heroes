namespace PL;
using System.Collections;

/// <summary>
/// A collection of Call's types
/// </summary>
public class CallTypeCollection : IEnumerable
{
    static readonly IEnumerable<BO.CallType> s_enums =
        (Enum.GetValues(typeof(BO.CallType)) as IEnumerable<BO.CallType>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

/// <summary>
/// A collection of Call's statuses
/// </summary>
public class CallStatusCollection : IEnumerable
{
    static readonly IEnumerable<BO.CallStatus> s_enums =
        (Enum.GetValues(typeof(BO.CallStatus)) as IEnumerable<BO.CallStatus>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

/// <summary>
/// A collection of CallInList's properties for sorting
/// </summary>
public class CallSortCollection : IEnumerable
{
    static readonly IEnumerable<BO.CallInListProp> s_enums =
        (Enum.GetValues(typeof(BO.CallInListProp)) as IEnumerable<BO.CallInListProp>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

/// <summary>
/// A collection of CallInList's properties for filtering
/// </summary>
public class CallFilterCollection : IEnumerable
{
    static readonly IEnumerable<BO.CallInListProp> s_enums =
        new List<BO.CallInListProp> { BO.CallInListProp.CallType, BO.CallInListProp.CallStatus, BO.CallInListProp.None };
    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

/// <summary>
/// A collection of roles a user can have
/// </summary>
public class RoleOptions : IEnumerable
{
    static readonly IEnumerable<BO.Role> s_enums =
        (Enum.GetValues(typeof(BO.Role)) as IEnumerable<BO.Role>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();

}
/// <summary>
/// A collection of distance types
/// </summary>
public class DistanceTypeCollection : IEnumerable
{
    static readonly IEnumerable<BO.DistanceType> s_enums =
        (Enum.GetValues(typeof(BO.DistanceType)) as IEnumerable<BO.DistanceType>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

/// <summary>
/// A collection of CallInList properties
/// </summary>
public class ClosedCallInListPropCollection : IEnumerable
{
    static readonly IEnumerable<BO.ClosedCallInListProp> s_enums =
        (Enum.GetValues(typeof(BO.ClosedCallInListProp)) as IEnumerable<BO.ClosedCallInListProp>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

/// <summary>
/// A collection of OpenCallInList's properties
/// </summary>

public class OpenCallInListPropCollection : IEnumerable
{
    static readonly IEnumerable<BO.OpenCallInListProp> s_enums =
        (Enum.GetValues(typeof(BO.OpenCallInListProp)) as IEnumerable<BO.OpenCallInListProp>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();

}
