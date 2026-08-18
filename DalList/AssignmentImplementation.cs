namespace Dal;
using DO;
using DalApi;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal class AssignmentImplementation : IAssignment
{
    /// <summary>
    /// Add a new assignment
    /// </summary>
    /// <param name="item"> The assignment to add </param> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Assignment item)
    {
        int id = Config.NextAssignmentId;
        Assignment newAssignment = item with { Id = id };
        DataSource.s_Assignments.Add(newAssignment);
    }

    /// <summary>
    /// Delete an assignment by id
    /// </summary>
    /// <param name="id"> The id of the assignment to delete </param> 
    /// <exception cref="DalDoesNotExistException"> Cannot delete an assignment that does not exist </exception> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        Assignment v = Read(id) ?? throw new DalDoesNotExistException($"Assignment with ID={id} does Not exist");
        DataSource.s_Assignments.Remove(v);
    }

    /// <summary>
    /// Delete all assignments
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        DataSource.s_Assignments.Clear();
    }

    /// <summary>
    /// Read an assignment by id
    /// </summary>
    /// <param name="id"> The id of the assignment to read </param> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(int id)
    {
        return DataSource.s_Assignments.FirstOrDefault(item => item.Id == id);
    }

    /// <summary>
    /// Read an assignment by filter
    /// </summary>
    /// <param name="filter"> The filter to apply </param> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(Func<Assignment, bool> filter)
    {
        return DataSource.s_Assignments.FirstOrDefault(filter);
    }

    /// <summary>
    /// Read all assignments with an optional filter
    /// </summary>
    /// <param name="filter"> The filter to apply </param> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Assignment> ReadAll(Func<Assignment, bool>? filter = null) //stage 2
    {
        if (filter == null)
            return DataSource.s_Assignments.Select(item => item);
        return DataSource.s_Assignments.Where(filter);
    }

    /// <summary>
    /// Update an assignment
    /// </summary>
    /// <param name="item"> The assignment to update </param> 
    /// <exception cref="DalDoesNotExistException"> Cannot update an assignment that does not exist </exception> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Assignment item)
    {
        Assignment v = Read(item.Id) ?? throw new DalDoesNotExistException($"Assignment with ID={item.Id} does Not exist");
        Delete(item.Id);
        DataSource.s_Assignments.Add(item);
    }
}
