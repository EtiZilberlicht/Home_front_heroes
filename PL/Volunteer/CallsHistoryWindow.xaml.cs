using BO;
using DO;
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

namespace PL.Volunteer
{
    /// <summary>
    /// Interaction logic for CallsHistoryWindow.xaml
    /// </summary>
    public partial class CallsHistoryWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();//create a new instance of the Bl
        public CallsHistoryWindow(int id)
        {
            Id = id;//set the id of the volunteer from the specific volunteer
            try
            {
                ClosedCallsList = s_bl.Call.ClosedCallsInList(Id);//set the list of closed calls
            }
            catch (BO.BlDoesNotExistException)
            {
                MessageBox.Show("No past calls");
            }
            InitializeComponent();//initialize the window
        }
        public int Id { get; set; }//a property to store the user id from the previous window
        public BO.CallType Filter { get; set; } = BO.CallType.None;//a property to store the call type filter selected by the user
        public BO.ClosedCallInListProp Sort { get; set; } = BO.ClosedCallInListProp.Id;//a property to store the sort selected by the user

        /// <summary>
        /// Dependency property for the list of closed calls
        /// </summary>
        public IEnumerable<BO.ClosedCallInList>? ClosedCallsList
        {
            get { return (IEnumerable<BO.ClosedCallInList>?)GetValue(ClosedCallsListProperty); }
            set { SetValue(ClosedCallsListProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ClosedCallsList.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ClosedCallsListProperty =
            DependencyProperty.Register("ClosedCallsList", typeof(IEnumerable<BO.ClosedCallInList>), typeof(CallsHistoryWindow), new PropertyMetadata(null));

        /// <summary>
        /// An event that is triggered when the call type is changed
        /// </summary>
        private void filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ClosedCallsList = Filter == BO.CallType.None ?
                s_bl.Call.ClosedCallsInList(Id, null, Sort) :
                s_bl.Call.ClosedCallsInList(Id, Filter, Sort);
        }

        /// <summary>
        /// An event that is triggered when the sort is changed
        /// </summary>
        private void sort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ClosedCallsList = Filter == BO.CallType.None ?
                s_bl.Call.ClosedCallsInList(Id, null, Sort) :
                s_bl.Call.ClosedCallsInList(Id, Filter, Sort);
        }

        private volatile DispatcherOperation? _observerOperationHistory = null; //stage 7
        private void listObserver()
        {
            if (_observerOperationHistory is null || _observerOperationHistory.Status == DispatcherOperationStatus.Completed)
                _observerOperationHistory = Dispatcher.BeginInvoke(() =>
                {
                    try
                    {
                        ClosedCallsList = s_bl.Call.ClosedCallsInList(Id);//set the list of closed calls
                    }
                    catch (BO.BlDoesNotExistException)
                    {
                        MessageBox.Show("No past calls");
                    }
                });

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            s_bl.Volunteer.AddObserver(Id, listObserver);
        }


        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Volunteer.RemoveObserver(Id, listObserver);
        }
    }
}
