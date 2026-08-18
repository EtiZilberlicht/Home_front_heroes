using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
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

namespace PL.Volunteer
{
    /// <summary>
    /// Interaction logic for ChooseCallWindow.xaml
    /// </summary>
    public partial class ChooseCallWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        /// <summary>
        /// A constructor for the ChooseCallWindow
        /// </summary>
        /// <param name="id"> user's id </param>
        public ChooseCallWindow(int id)
        {
            Id = id;//volunteer id
            VolunteerChoose = s_bl.Volunteer.VolunteerDetails(Id);
            Address = VolunteerChoose.Address;//volunteer address
            Map = s_bl?.Call.MapWithOpenCalls(Id)!;//map with open calls
            InitializeComponent();
        }
        public int Id { get; set; }//A property for the volunteer id
        public BO.CallType Filter { get; set; } = BO.CallType.None;//A property for the filter by call type
        public BO.OpenCallInListProp Sort { get; set; } = BO.OpenCallInListProp.CallId;//A property for the sort by property

        /// <summary>
        /// Dependency property for the volunteer choose
        /// </summary>
        public BO.Volunteer VolunteerChoose
        {
            get { return (BO.Volunteer)GetValue(VolunteerChooseProperty); }
            set { SetValue(VolunteerChooseProperty, value); }
        }

        // Using a DependencyProperty as the backing store for VolunteerChoose.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty VolunteerChooseProperty =
            DependencyProperty.Register("VolunteerChoose", typeof(BO.Volunteer), typeof(ChooseCallWindow));



        /// <summary>
        /// Dependency property for the address
        /// </summary>
        public string? Address
        {
            get { return (string?)GetValue(AddressProperty); }
            set { SetValue(AddressProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Address.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty AddressProperty =
            DependencyProperty.Register("Address", typeof(string), typeof(ChooseCallWindow));

        /// <summary>
        /// Dependency property for the open calls list
        /// </summary>
        public IEnumerable<BO.OpenCallInList> OpenCallsList
        {
            get { return (IEnumerable<BO.OpenCallInList>)GetValue(OpenCallsListProperty); }
            set { SetValue(OpenCallsListProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ClosedCallsList.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty OpenCallsListProperty =
            DependencyProperty.Register("OpenCallsList", typeof(IEnumerable<BO.OpenCallInList>), typeof(ChooseCallWindow), new PropertyMetadata(null));


        /// <summary>
        /// Dependency property for the map
        /// </summary>
        public string Map
        {
            get { return (string)GetValue(MapProperty); }
            set { SetValue(MapProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Map.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MapProperty =
            DependencyProperty.Register("Map", typeof(string), typeof(ChooseCallWindow));

        /// <summary>
        /// An event that occurs when the filter selection is changed
        /// </summary>
        private void filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OpenCallsList = (Filter == BO.CallType.None) ?
                s_bl?.Call.OpenCallsInList(Id, null, Sort)! :
                s_bl?.Call.OpenCallsInList(Id, Filter, Sort)!;
        }
        /// <summary>
        /// An event that occurs when the sort selection is changed
        /// </summary>
        private void sort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OpenCallsList = (Filter == BO.CallType.None) ?
                s_bl?.Call.OpenCallsInList(Id, null, Sort)! :
                s_bl?.Call.OpenCallsInList(Id, Filter, Sort)!;
        }
        /// <summary>
        /// An event that occurs when the choose button is clicked
        /// </summary>
        private void chooseButton_Click(object sender, RoutedEventArgs e)
        {

            FrameworkElement element = (FrameworkElement)e.OriginalSource;
            if (element.DataContext is BO.OpenCallInList item)
            {
                try
                {
                    s_bl.Call.ChooseCall(Id, item.CallId);
                    new ChosenCall(item.Description, Address!, item.Address).Show();
                    Close();
                }
                catch (BO.BlNotAuthorized ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

        }
        /// <summary>
        /// An observer for the open calls
        /// </summary>
        private volatile DispatcherOperation? _observerOperationOpen = null; //stage 7
        private void openCallsObserver()
        {
            if (_observerOperationOpen is null || _observerOperationOpen.Status == DispatcherOperationStatus.Completed)
                _observerOperationOpen = Dispatcher.BeginInvoke(() =>
                {
                    VolunteerChoose = s_bl.Volunteer.VolunteerDetails(Id);
                    Address = VolunteerChoose.Address;//Update the address of the volunteer 
                    OpenCallsList = (Filter == BO.CallType.None) ?
                        s_bl?.Call.OpenCallsInList(Id, null, Sort)! :
                        s_bl?.Call.OpenCallsInList(Id, Filter, Sort)!;//Update the open calls list
                    Map = s_bl?.Call.MapWithOpenCalls(Id)!;//Update the map
                });
        }


        /// <summary>
        /// An event that occurs when the window is loaded
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            s_bl.Volunteer.AddObserver(Id, openCallsObserver);
            s_bl.Call.AddObserver(openCallsObserver);
        }

        /// <summary>
        /// An event that occurs when the window is closed
        /// </summary>
        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Volunteer.RemoveObserver(Id, openCallsObserver);
            s_bl.Call.RemoveObserver(openCallsObserver);
        }

        /// <summary>
        /// An event that occurs when the update button is clicked
        /// </summary>
        private void updateButton_Click(object sender, RoutedEventArgs e)
        {
            VolunteerChoose.Address = Address;
            try
            {
                s_bl.Volunteer.UpdateVolunteer(Id, VolunteerChoose);
            }
            catch (BO.BlDoesNotExistException ex)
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
        }
    }
}