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
using System.Windows.Shapes;
using System.Windows.Threading;

namespace PL.Manager.Volunteer
{
    /// <summary>
    /// Interaction logic for VolunteerWindow.xaml
    /// </summary>
    public partial class VolunteerWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        private int UserId { get; set; } =0;
        public VolunteerWindow(int id = 0, int user = 0)
        {
            ButtonText = id == 0 ? "Add" : "Update"; //if id==0 then we are adding a new volunteer
            UserId = user;
            InitializeComponent();
            try
            {
                CurrentVolunteer = id == 0 ? new BO.Volunteer() { Id = 0, FullName = "", PhoneNumber = "", Email = "", Password = s_bl.Volunteer.GetFirstStrongPassword(UserId), 
                                                                    Role = BO.Role.Volunteer, IsActive = false, DistanceType = BO.DistanceType.Air, Latitude = 3, Longitude = 3 }
                                         : s_bl.Volunteer.VolunteerDetails(id); //if id!=0 then we are updating an existing volunteer
                CurrentCall = CurrentVolunteer.CallInProgress;
            }
            catch (BO.BlDoesNotExistException)
            {
                MessageBox.Show("Volunteer not found");
                Close();
            }
        }
        /// <summary>
        /// The text of the button
        /// </summary>
        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ButtonText.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register("ButtonText", typeof(string), typeof(VolunteerWindow));

        /// <summary>
        /// The current volunteer to be added or updated
        /// </summary>
        public BO.Volunteer? CurrentVolunteer
        {
            get { return (BO.Volunteer?)GetValue(CurrentVolunteerProperty); }
            set { SetValue(CurrentVolunteerProperty, value); }
        }

        // Using a DependencyProperty as the backing store for CurrentVolunteer.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CurrentVolunteerProperty =
            DependencyProperty.Register("CurrentVolunteer", typeof(BO.Volunteer), typeof(VolunteerWindow), new PropertyMetadata(null));


        /// <summary>
        /// The current call in progress
        /// </summary>
        public BO.CallInProgress? CurrentCall
        {
            get { return (BO.CallInProgress?)GetValue(CurrentCallProperty); }
            set { SetValue(CurrentCallProperty, value); }
        }

        // Using a DependencyProperty as the backing store for CurrentCall.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CurrentCallProperty =
            DependencyProperty.Register("CurrentCall", typeof(BO.CallInProgress), typeof(VolunteerWindow), new PropertyMetadata(null));


        /// <summary>
        /// An observer for the current volunteer
        /// </summary>
        private volatile DispatcherOperation? _observerOperationVolunteer = null; //stage 7
        private void VolunteerObserver()
        {
            if (_observerOperationVolunteer is null || _observerOperationVolunteer.Status == DispatcherOperationStatus.Completed)
                _observerOperationVolunteer = Dispatcher.BeginInvoke(() =>
                {
                    int id = CurrentVolunteer!.Id;
                    CurrentVolunteer = null;
                    CurrentVolunteer = s_bl.Volunteer.VolunteerDetails(id);
                    CurrentCall = CurrentVolunteer.CallInProgress;
                });

        }

        /// <summary>
        /// The event that happens when the window is loaded
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            s_bl.Volunteer.AddObserver(CurrentVolunteer!.Id, VolunteerObserver);
            s_bl.Call.AddObserver(VolunteerObserver);
        }

        /// <summary>
        /// The event that happens when the window is closed
        /// </summary>
        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Volunteer.RemoveObserver(CurrentVolunteer!.Id, VolunteerObserver);
            s_bl.Call.RemoveObserver(VolunteerObserver);
        }

        /// <summary>
        /// The event that happens when the add/update button is clicked
        /// </summary>
        private void btnAddUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ButtonText == "Add")
                {
                    s_bl.Volunteer.AddVolunteer(CurrentVolunteer!);
                    MessageBox.Show("Volunteer added successfully");
                    Close();
                }
                else
                {
                    s_bl.Volunteer.UpdateVolunteer(UserId, CurrentVolunteer!);
                    MessageBox.Show("Volunteer updated successfully");
                }
            }
            //catchinf all the possible exceptions
            catch (BO.BlAlreadyExistsException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (BO.BlNotAuthorized ex)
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
    }
}
