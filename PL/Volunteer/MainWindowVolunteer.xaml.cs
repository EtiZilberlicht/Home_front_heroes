using PL.Manager.Volunteer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace PL.Volunteer;

/// <summary>
/// Interaction logic for MainWindowVolunteer.xaml
/// </summary>
public partial class MainWindowVolunteer : Window
{
    static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
    public int UserId { get; set; } = 0; //a private property to store the user id from the login window
    public int CallId { get; set; } = 0; //the id of the call in progress
    public MainWindowVolunteer(int id = 0)
    {
        UserId = id;
        try
        {
            Volunteer = s_bl.Volunteer.VolunteerDetails(id);
            if (Volunteer.CallInProgress != null)
            {
                CurrentCallInProgress = s_bl.Call.CallDetails(Volunteer.CallInProgress.CallId);
                CallId = CurrentCallInProgress.CallId;
            }
            Welcome = "Welcome " + Volunteer.FullName + ","; //the title of the window
        }
        catch (BO.BlDoesNotExistException)
        {
            MessageBox.Show("Volunteer not found");
            Close();
        }
        InitializeComponent();
    }
    public string Welcome { get; set; } = ""; //the title of the window

    /// <summary>
    /// the user that is currently logged in
    /// </summary>
    public BO.Volunteer? Volunteer
    {
        get { return (BO.Volunteer?)GetValue(VolunteerProperty); }
        set { SetValue(VolunteerProperty, value); }
    }

    // Using a DependencyProperty as the backing store for CurrentVolunteer.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty VolunteerProperty =
        DependencyProperty.Register("Volunteer", typeof(BO.Volunteer), typeof(MainWindowVolunteer));


    /// <summary>
    /// the call that is currently in progress
    /// </summary>
    public BO.Call? CurrentCallInProgress
    {
        get { return (BO.Call?)GetValue(CurrentCallInProgressProperty); }
        set { SetValue(CurrentCallInProgressProperty, value); }
    }
    public static readonly DependencyProperty CurrentCallInProgressProperty =
        DependencyProperty.Register("CurrentCallInProgress", typeof(BO.Call), typeof(MainWindowVolunteer));


    /// <summary>
    /// the user won't be able to see his password, just to change it
    /// </summary>
    public string? NewPassword { get; set; } = "";
    
    /// <summary>
    /// The event that happens when the update button is clicked
    /// </summary> 
    private void btnUpdate_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if(NewPassword != "") // if the user changed the password
                Volunteer!.Password = NewPassword;
            s_bl.Volunteer.UpdateVolunteer(UserId, Volunteer!);
            MessageBox.Show("Volunteer updated successfully");
        }
        //catch all the possible exceptions
        catch (BO.BlAlreadyExistsException ex)
        {
            MessageBox.Show(ex.Message);
        }
        catch (BO.BlWrongInputException ex)
        {
            MessageBox.Show(ex.Message);
        }
        catch (BO.BlDoesNotExistException ex)
        {
            MessageBox.Show(ex.Message);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }

    }

    /// <summary>
    /// cancel the call that is in progress
    /// </summary>
    private void btnCancelCall_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Call.CancelCall(UserId, (int)s_bl.Call.GetLastAssign(CurrentCallInProgress!.CallId)!);
            int id = Volunteer!.Id;
            Volunteer = null;
            Volunteer = s_bl.Volunteer.VolunteerDetails(id);
            CurrentCallInProgress = null;
            MessageBox.Show("Call canceled successfully");
        }
        catch (BO.BlDoesNotExistException ex)
        {
            MessageBox.Show(ex.Message);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    /// <summary>
    /// end the call that is in progress
    /// </summary>
    private void btnEndCall_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Call.CloseCall(UserId,(int)s_bl.Call.GetLastAssign(CurrentCallInProgress!.CallId)!);
            int id = Volunteer!.Id;
            Volunteer = null;
            Volunteer = s_bl.Volunteer.VolunteerDetails(id);
            CurrentCallInProgress = null;
            MessageBox.Show("Call ended successfully");
        }
        catch (BO.BlDoesNotExistException ex)
        {
            MessageBox.Show(ex.Message);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    /// <summary>
    /// open the history calls window
    /// </summary>
    private void btnHistory_Click(object sender, RoutedEventArgs e)
    {
        new CallsHistoryWindow(UserId).Show();
    }

    /// <summary>
    /// open the choose calls window
    /// </summary>
    private void btnChooseCall_Click(object sender, RoutedEventArgs e)
    {
        new ChooseCallWindow(UserId).Show();
    }

    /// <summary>
    /// update the volunteer and the call in progress
    /// </summary>
    private volatile DispatcherOperation? _observerOperationVolunteerMain = null; //stage 7
    private void volunteerObserver()
    {
        if (_observerOperationVolunteerMain is null || _observerOperationVolunteerMain.Status == DispatcherOperationStatus.Completed)
            _observerOperationVolunteerMain = Dispatcher.BeginInvoke(() =>
            {
                int id = Volunteer!.Id;
                Volunteer = null;
                Volunteer = s_bl.Volunteer.VolunteerDetails(id);
                if (Volunteer.CallInProgress != null)
                {
                    CurrentCallInProgress = s_bl.Call.CallDetails(Volunteer.CallInProgress.CallId);
                    CallId = CurrentCallInProgress.CallId;
                }
                else
                    CurrentCallInProgress = null;
            });
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        s_bl.Volunteer.AddObserver(UserId, volunteerObserver);
        s_bl.Volunteer.AddObserver(volunteerObserver);
        s_bl.Call.AddObserver(CallId, volunteerObserver);
    }


    private void Window_Closed(object sender, EventArgs e)
    {
        s_bl.Volunteer.RemoveObserver(UserId, volunteerObserver);
        s_bl.Volunteer.RemoveObserver(volunteerObserver);
        s_bl.Call.RemoveObserver(CallId, volunteerObserver);
    }
}

