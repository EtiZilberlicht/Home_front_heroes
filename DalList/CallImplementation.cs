namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
internal class CallImplementation : ICall
{
    /// <summary>
    /// Add a new call
    /// </summary>
    /// <param name="item"> the call to add </param> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Call item)
    {
        int id = Config.NextCallId;
        Call newCall = item with { Id = id };
        DataSource.s_Calls.Add(newCall);
    }

    /// <summary>
    /// Delete a call by id
    /// </summary>
    /// <param name="id"> The id of the call to delete </param> 
    /// <exception cref="DalDoesNotExistException"> Cannot delete a call that does not exist </exception> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        Call c = Read(id) ?? throw new DalDoesNotExistException($"Assignment with ID={id} does Not exist");
        DataSource.s_Calls.Remove(c);
    }

    /// <summary>
    /// Delete all calls
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        DataSource.s_Calls.Clear();
    }

    /// <summary>
    /// Read a call by id
    /// </summary>
    /// <param name="id"> The id of the call to read </param> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(int id)
    {
        return DataSource.s_Calls.FirstOrDefault(item => item.Id == id);
    }

    /// <summary>
    /// Read a call by filter
    /// </summary>
    /// <param name="filter"> The filter to apply </param> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Call? Read(Func<Call, bool> filter)
    {
        return DataSource.s_Calls.FirstOrDefault(filter);
    }

    /// <summary>
    /// Read all calls with an optional filter
    /// </summary>
    /// <param name="filter"> The filter to apply </param> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Call> ReadAll(Func<Call, bool>? filter = null) //stage 2
    {
        if (filter == null)
            return DataSource.s_Calls.Select(item => item);
        return DataSource.s_Calls.Where(filter);
    }

    /// <summary>
    /// Update a call
    /// </summary>
    /// <param name="item"> The call to update </param> 
    /// <exception cref="DalDoesNotExistException"> Cannot update a call that does not exist </exception> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Call item)
    {
        Call c = Read(item.Id) ?? throw new DalDoesNotExistException($"Call with ID={item.Id} does Not exist");
        Delete(item.Id);
        DataSource.s_Calls.Add(item);
    }
}
