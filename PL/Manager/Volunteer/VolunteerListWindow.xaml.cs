
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace PL.Manager.Volunteer
{
    /// <summary>
    /// Interaction logic for VolunteerListWindow.xaml
    /// </summary>
    public partial class VolunteerListWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get(); //create a new instance of the Bl
        private int UserId { get; set; } = 0;
        /// <summary>
        /// Initializes the window
        /// </summary>
        public VolunteerListWindow(int id)
        {
            InitializeComponent();
            UserId = id;
        }

        /// <summary>
        /// Dependency property for the list of volunteers
        /// </summary>
        public IEnumerable<BO.VolunteerInList> VolunteerList
        {
            get { return (IEnumerable<BO.VolunteerInList>)GetValue(VolunteerListProperty); }
            set { SetValue(VolunteerListProperty, value); }
        }

        public static readonly DependencyProperty VolunteerListProperty =
            DependencyProperty.Register("VolunteerList", typeof(IEnumerable<BO.VolunteerInList>), typeof(VolunteerListWindow), new PropertyMetadata(null));
        /// <summary>
        /// A property for the call type that is selected
        /// </summary>
        public BO.CallType CallType { get; set; } = BO.CallType.None;

        /// <summary>
        /// An event that is triggered when the call type is changed
        /// </summary>
        private void callType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            VolunteerList = (CallType == BO.CallType.None) ?
            s_bl?.Volunteer.VolunteerList()! : s_bl?.Volunteer.VolunteerList(BO.VolunteerInListProp.CallType, CallType)!;
        }

        /// <summary>
        /// Show message box to confirm deletion of volunteer and delete the volunteer
        /// </summary>
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult mbResult = MessageBox.Show("Are you sure you want to delete this volunteer?", "Message",
                 MessageBoxButton.YesNo,
                 MessageBoxImage.Question,
                 MessageBoxResult.Yes);
            if (mbResult == MessageBoxResult.Yes)
            {
                try
                {
                    s_bl.Volunteer.DeleteVolunteer(SelectedVolunteer!.Id);
                }
                catch (BO.BlDeletionImpossible ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (BO.BlDoesNotExistException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Check the call type and query the volunteer list
        /// </summary>
        private void queryVolunteerList()
        => VolunteerList = (CallType == BO.CallType.None) ?
            s_bl?.Volunteer.VolunteerList()! : s_bl?.Volunteer.VolunteerList(null, CallType)!;

        /// <summary>
        /// An observer for the volunteer list
        /// </summary>
        private volatile DispatcherOperation? _observerOperationVolunteerList = null; //stage 7
        private void volunteerListObserver()
        {
            if (_observerOperationVolunteerList is null || _observerOperationVolunteerList.Status == DispatcherOperationStatus.Completed)
                _observerOperationVolunteerList = Dispatcher.BeginInvoke(() =>
                {
                    queryVolunteerList();
                });
        }

        /// <summary>
        /// Add the observer to the list of volunteers
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        => s_bl.Volunteer.AddObserver(volunteerListObserver);

        /// <summary>
        /// Remove the observer from the list of volunteers
        /// </summary>
        private void Window_Closed(object sender, EventArgs e)
        => s_bl.Volunteer.RemoveObserver(volunteerListObserver);

        /// <summary>
        /// A property for the selected volunteer
        /// </summary>
        public BO.VolunteerInList? SelectedVolunteer { get; set; } = null;

        /// <summary>
        /// An event that is triggered when the selected volunteer is selected and opens the volunteer window
        /// </summary>
        private void lsvVolunteersList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedVolunteer != null)
                new VolunteerWindow(SelectedVolunteer.Id, UserId).Show();
        }
        /// <summary>
        /// An event to add a new volunteer
        /// </summary>
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            new VolunteerWindow(0, UserId).Show();
        }

    }
}
