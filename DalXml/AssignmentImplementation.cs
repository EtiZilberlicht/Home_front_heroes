namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

/// <summary>
/// Implementation of IAssignment for the XML file by XElement
/// </summary>
internal class AssignmentImplementation : IAssignment
{
    /// <summary>
    /// Convert XElement to Assignment
    /// </summary>
    /// <param name="s"> The XElement to convert </param> 
    static Assignment getAssignment(XElement s)
    {
        return new Assignment()
        {
            Id = s.ToIntNullable("Id") ?? throw new FormatException("can't convert id"),
            CallId = s.ToIntNullable("CallId") ?? throw new FormatException("can't convert id"),
            VolunteerId = s.ToIntNullable("VolunteerId") ?? throw new FormatException("can't convert id"),
            Start = s.ToDateTimeNullable("Start") ?? throw new WrongInputException("must have start time"),
            End = s.ToDateTimeNullable("End"),
            AssignmentEnd = s.ToEnumNullable<AssignmentEnd>("AssignmentEnd")
        };
    }
    /// <summary>
    /// Convert Assignment to XElement
    /// </summary>
    /// <param name="s"> The Assignment to convert </param> 
    /// <returns></returns>
    static XElement getAssignmentElement(Assignment s)
    {
        return new XElement("Assignment",
            new XElement("Id", s.Id),
            new XElement("CallId", s.CallId),
            new XElement("VolunteerId", s.VolunteerId),
            new XElement("Start", s.Start),
            new XElement("End", s.End),
            new XElement("AssignmentEnd", s.AssignmentEnd)
        );
    }

    /// <summary>
    /// Add Assignment to the XML file
    /// </summary>
    /// <param name="item"> The Assignment to add </param> 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Assignment item)
    {
        XElement assignmentsRootElem = XMLTools.LoadListFromXMLElement(Config.s_assignments_xml);
        int id = Config.NextAssignmentId;
        Assignment newAssignment = item with { Id = id };
        assignmentsRootElem.Add(new XElement(getAssignmentElement(newAssignment)));
        XMLTools.SaveListToXMLElement(assignmentsRootElem, Config.s_assignments_xml);
    }

    /// <summary>
    /// Delete Assignment from the XML file
    /// </summary>
    /// <param name="id"> The id of the Assignment to delete </param> 
    /// <exception cref="DalDoesNotExistException"></exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        XElement assignmentsRootElem = XMLTools.LoadListFromXMLElement(Config.s_assignments_xml);
        (assignmentsRootElem.Elements().FirstOrDefault(st => (int?)st.Element("Id") == id)
        ?? throw new DalDoesNotExistException($"Student with ID={id} does Not exist"))
                .Remove();
        XMLTools.SaveListToXMLElement(assignmentsRootElem, Config.s_assignments_xml);
    }

    /// <summary>
    /// Delete all Assignments from the XML file
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        XMLTools.SaveListToXMLElement(new XElement("ArrayOfAssignments"), Config.s_assignments_xml);
    }

    /// <summary>
    /// Read Assignment from the XML file
    /// </summary>
    /// <param name="id"> The id of the Assignment to read </param> 
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(int id)
    {
        XElement? assignmentElem =
        XMLTools.LoadListFromXMLElement(Config.s_assignments_xml).Elements().FirstOrDefault(st => (int?)st.Element("Id") == id);
        return assignmentElem is null ? null : getAssignment(assignmentElem);
    }

    /// <summary>
    /// Read Assignment from the XML file by filter
    /// </summary>
    /// <param name="filter"> The filter to filter the Assignment </param> 
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Assignment? Read(Func<Assignment, bool> filter)
    {
        return XMLTools.LoadListFromXMLElement(Config.s_assignments_xml).Elements().Select(s => getAssignment(s)).FirstOrDefault(filter);
    }

    /// <summary>
    /// Return all Assignments from the XML file as IEnumerable
    /// </summary>
    /// <param name="filter"> The optional filter to filter the Assignments </param> 
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Assignment> ReadAll(Func<Assignment, bool>? filter = null)
    {
        return XMLTools.LoadListFromXMLElement(Config.s_assignments_xml).Elements().Select(s => getAssignment(s)).Where(filter ?? (s => true));
        
    }

    /// <summary>
    /// Update Assignment in the XML file
    /// </summary>
    /// <param name="item"> The Assignment to update </param> 
    /// <exception cref="DalDoesNotExistException"></exception>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Assignment item)
    {
        XElement assignmentsRootElem = XMLTools.LoadListFromXMLElement(Config.s_assignments_xml);
        (assignmentsRootElem.Elements().FirstOrDefault(st => (int?)st.Element("Id") == item.Id)
        ?? throw new DalDoesNotExistException($"Student with ID={item.Id} does Not exist"))
                .Remove();
        assignmentsRootElem.Add(new XElement(getAssignmentElement(item)));
        XMLTools.SaveListToXMLElement(assignmentsRootElem, Config.s_assignments_xml);
    }
}
