
namespace Dal;
using DalApi;
using DO;
using System.Runtime.CompilerServices;

internal class VolunteerImplementation : IVolunteer
{
    /// <summary>
    /// Create a new Volunteer
    /// </summary>
    /// <param name="item"> The Volunteer to create </param> 
    /// <exception cref="DalAlreadyExistsException"> Create a Volunteer that already exists </exception> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Volunteer item)
    {

        if (Read(item.Id) is not null)
            throw new DalAlreadyExistsException($"Volunteer with ID={item.Id} already exists");
        DataSource.s_Volunteers.Add(item);

    }

    /// <summary>
    /// Delete a Volunteer by id
    /// </summary>
    /// <param name="id"> The id of the Volunteer to delete </param> 
    /// <exception cref="DalDoesNotExistException"> Cannot delete a Volunteer that does not exist </exception> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        Volunteer v = Read(id) ?? throw new DalDoesNotExistException($"Volunteer with ID={id} does Not exist");
        DataSource.s_Volunteers.Remove(v);
    }

    /// <summary>
    /// Delete all Volunteers
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        DataSource.s_Volunteers.Clear();
    }

    /// <summary>
    /// Read a Volunteer by id
    /// </summary>
    /// <param name="id"> The id of the Volunteer to read </param> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Volunteer? Read(int id)
    {
        return DataSource.s_Volunteers.FirstOrDefault( item => item.Id == id);          
    }

    /// <summary>
    /// Read a Volunteer by filter
    /// </summary>
    /// <param name="filter"> The filter to apply </param> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Volunteer? Read(Func<Volunteer, bool> filter)
    {
        return DataSource.s_Volunteers.FirstOrDefault(filter);
    }

    /// <summary>
    /// Read all Volunteers with an optional filter
    /// </summary>
    /// <param name="filter"> The filter to apply </param> 
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Volunteer> ReadAll(Func<Volunteer, bool>? filter = null) //stage 2
    { 
        if(filter == null)
            return DataSource.s_Volunteers.Select(item => item);
        return DataSource.s_Volunteers.Where(filter);
    }

    /// <summary>
    /// Update a Volunteer
    /// </summary>
    /// <param name="item"> The Volunteer to update </param> 
    /// <exception cref="DalDoesNotExistException"> Cannot update a Volunteer that does not exist </exception> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Volunteer item)
    {
        Volunteer v = Read(item.Id) ?? throw new DalDoesNotExistException($"Volunteer with ID={item.Id} does Not exist");
        Delete(item.Id);
        DataSource.s_Volunteers.Add(item);
    }

   
}
