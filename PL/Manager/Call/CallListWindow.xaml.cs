using BO;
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
using System.Windows.Shapes;
using System.Windows.Threading;

namespace PL.Manager.Call
{
    /// <summary>
    /// Interaction logic for CallListWindow.xaml
    /// </summary>
    public partial class CallListWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get(); //create a new instance of the Bl
        private int UserId { get; set; } = 0;//a private property to store the user id from the login window

        /// <summary>
        /// a constructor for the CallListWindow
        /// </summary>
        /// <param name="id"> user id from the login window </param>
        public CallListWindow(int id)
        {
            GroupCalls = s_bl?.Call.QuantityByStatus().Select((value, index) => new IndexValuePair { Index = (BO.CallStatus)index, Value = value })!;//create a list of the quantity of calls by status 
            InitializeComponent();//initialize the window
            UserId = id;//set the user id
        }

        /// <summary>
        /// a class to store the index and value of the call status
        /// </summary>
        public class IndexValuePair
        {
            public BO.CallStatus Index { get; set; }
            public int Value { get; set; }
        }

        /// <summary>
        /// dependency property for the call list
        /// </summary>
        public IEnumerable<BO.CallInList> CallList

        {
            get { return (IEnumerable<BO.CallInList>)GetValue(CallListProperty); }
            set { SetValue(CallListProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CallListProperty =
            DependencyProperty.Register("CallList", typeof(IEnumerable<BO.CallInList>), typeof(CallListWindow), new PropertyMetadata(null));


        /// <summary>
        /// dependency property for the filter
        /// </summary>
        public BO.CallInListProp Filter
        {
            get { return (BO.CallInListProp)GetValue(FilterProperty); }
            set { SetValue(FilterProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Filter.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty FilterProperty =
            DependencyProperty.Register("Filter", typeof(BO.CallInListProp), typeof(CallListWindow), new PropertyMetadata(BO.CallInListProp.None));


        /// <summary>
        /// dependency property for the filter by
        /// </summary>
        public object? FilterBy
        {
            get { return (object?)GetValue(FilterByProperty); }
            set { SetValue(FilterByProperty, value); }
        }

        // Using a DependencyProperty as the backing store for FilterBy.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty FilterByProperty =
            DependencyProperty.Register("FilterBy", typeof(object), typeof(CallListWindow), new PropertyMetadata(null));

        public IndexValuePair? GroupBy { get; set; } = null;//a property to store the group by value
        public BO.CallInList? SelectedCall { get; set; } = null;//a property to store the selected call

        /// <summary>
        /// dependency property for the groupCalls
        /// </summary>
        public IEnumerable<IndexValuePair> GroupCalls
        {
            get { return (IEnumerable<IndexValuePair>)GetValue(GroupCallsProperty); }
            set { SetValue(GroupCallsProperty, value); }
        }

        // Using a DependencyProperty as the backing store for GroupCalls.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty GroupCallsProperty =
            DependencyProperty.Register("GroupCalls", typeof(IEnumerable<IndexValuePair>), typeof(CallListWindow), new PropertyMetadata(null));


        /// <summary>
        /// An event that happens when the filter is changed
        /// </summary>
        private void filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            switch (Filter)
            {
                case BO.CallInListProp.CallType:
                    FilterBy = BO.CallType.Laundry;
                    break;
                case BO.CallInListProp.CallStatus:
                    FilterBy = BO.CallStatus.Closed;
                    break;
                default:
                    FilterBy = null;
                    break;
            }

            CallList = s_bl?.Call.CallsList(Filter, FilterBy)!;
        }

        /// <summary>
        /// An event that happens when the filter by is changed
        /// </summary>
        private void filterBy_SelectionChanged(object sender, SelectionChangedEventArgs e)
        { 
            if(FilterBy is BO.CallType && (BO.CallType)FilterBy == BO.CallType.None)
                CallList = s_bl?.Call.CallsList()!;
            CallList = s_bl?.Call.CallsList(Filter, FilterBy)!;
        }
        /// <summary>
        /// An event that happens when the group by is double clicked
        /// </summary>
        private void groupBy_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (GroupBy != null)
            CallList = s_bl?.Call.CallsList(BO.CallInListProp.CallStatus, GroupBy.Index)!;
        }
        /// <summary>
        /// An event that happens when the call list is double clicked
        /// </summary>
        private void lsvCallsList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedCall != null)
                new CallWindow(SelectedCall.CallId, UserId).Show();
        }

        /// <summary>
        /// An event that happens when the add button is clicked
        /// </summary>
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            new CallWindow(0, UserId).Show();
        }
        /// <summary>
        /// An event that happens when the delete button is clicked
        /// </summary>
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult mbResult = MessageBox.Show("Are you sure you want to delete this call?", "Message",
                 MessageBoxButton.YesNo,
                 MessageBoxImage.Question,
                 MessageBoxResult.Yes);
            if (mbResult == MessageBoxResult.Yes)
            {
                try
                {
                    if(SelectedCall != null)
                        s_bl.Call.DeleteCall(SelectedCall.CallId);
                    else// will happend just when the simulator is running
                        MessageBox.Show("Cannot perform the operation since Simulator is running", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (BO.BlDeletionImpossible ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (BO.BlDoesNotExistException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (BO.BLTemporaryNotAvailableException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        /// <summary>
        /// An observer for the calls' list
        /// </summary>
        private volatile DispatcherOperation? _observerOperationCallList = null; //stage 7
        private void callListObserver()
        {
            if (_observerOperationCallList is null || _observerOperationCallList.Status == DispatcherOperationStatus.Completed)
                _observerOperationCallList = Dispatcher.BeginInvoke(() =>
                {
                    if (FilterBy is BO.CallType && (BO.CallType)FilterBy == BO.CallType.None)
                        CallList = s_bl?.Call.CallsList()!;
                    CallList = s_bl?.Call.CallsList(Filter, FilterBy)!;
                    GroupCalls = s_bl?.Call.QuantityByStatus().Select((value, index) => new IndexValuePair { Index = (BO.CallStatus)index, Value = value })!;//create a list of the quantity of calls by status
                });
        }

        /// <summary>
        /// An event that happens when the window is loaded
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            s_bl.Call.AddObserver(callListObserver);
        }

        /// <summary>
        /// An event that happens when the window is closed
        /// </summary>
        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Call.RemoveObserver(callListObserver);
        }
        /// <summary>
        /// An event that happens when the reset filters button is clicked
        /// </summary>
        private void btnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            CallList = s_bl?.Call.CallsList()!;
            Filter = BO.CallInListProp.None;
            FilterBy = null;
        }

        /// <summary>
        /// An event that happens when the cancel button is clicked
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult mbResult = MessageBox.Show("Are you sure you want to cancel this call?", "Message",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question,
            MessageBoxResult.Yes);
            if (mbResult == MessageBoxResult.Yes)
            {
                try
                {
                    if (SelectedCall != null)
                        s_bl.Call.CancelCall(UserId,(int)SelectedCall.AssignmentId!);
                    else// will happend just when the simulator is running
                        MessageBox.Show("Cannot perform the operation since Simulator is running", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (BO.BlNotAuthorized ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (BO.BlDoesNotExistException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (BO.BLTemporaryNotAvailableException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

       
    }
}
