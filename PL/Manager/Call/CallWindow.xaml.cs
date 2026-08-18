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
    /// Interaction logic for CallWindow.xaml
    /// </summary>
    public partial class CallWindow : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();//create a new instance of the Bl
        private int userId { get; set; } = 0;//a private property to store the user id from the login window

        /// <summary>
        /// A constructor for the CallWindow
        /// </summary>
        /// <param name="id"> Call id </param>
        /// <param name="user"> user id from the login window </param>
        public CallWindow(int id = 0, int user = 0)
        {
            ButtonText = id == 0 ? "Add" : "Update"; //if id==0 then we are adding a new volunteer
            InitializeComponent();
            try
            {
                CurrentCall = id == 0 ? new BO.Call() { CallId = 0, CallType = BO.CallType.None, Description = "", Address = "", Latitude = 3, Longitude = 3, Open = s_bl.Admin.GetClock(), CallStatus = BO.CallStatus.Open }
                                     : s_bl.Call.CallDetails(id); //if id!=0 then we are updating an existing call
                CallAssignLst = CurrentCall.CallAssignLst;
            }
            catch (BO.BlDoesNotExistException)
            {
                MessageBox.Show("Call not found");
                Close();
            }
            userId = user;

        }

        /// <summary>
        /// Dependency property for the button text
        /// </summary>
        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ButtonText.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register("ButtonText", typeof(string), typeof(CallWindow));


        /// <summary>
        /// Dependency property for the current call
        /// </summary>
        public BO.Call? CurrentCall
        {
            get { return (BO.Call?)GetValue(CurrentCallProperty); }
            set { SetValue(CurrentCallProperty, value); }
        }

        // Using a DependencyProperty as the backing store for CurrentCall.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CurrentCallProperty =
            DependencyProperty.Register("CurrentCall", typeof(BO.Call), typeof(CallWindow), new PropertyMetadata(null));
        /// <summary>
        /// An event that happens when the add/update button is clicked
        /// </summary>
        private void btnAddUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ButtonText == "Add")
                {
                    s_bl.Call.AddCall(CurrentCall!);
                    Close();
                    MessageBox.Show("Call added successfully");
                }
                else
                {
                    s_bl.Call.UpdateCall(CurrentCall!);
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


        /// <summary>
        /// Dependency property for the call's assignments list
        /// </summary>
        public List<BO.CallAssignInList>? CallAssignLst
        {
            get { return (List<BO.CallAssignInList>?)GetValue(CallAssignLstProperty); }
            set { SetValue(CallAssignLstProperty, value); }
        }

        // Using a DependencyProperty as the backing store for CallAssignLst.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CallAssignLstProperty =
            DependencyProperty.Register("CallAssignLst", typeof(List<BO.CallAssignInList>), typeof(CallWindow), new PropertyMetadata(null));
        /// <summary>
        /// An observer for the call
        /// </summary>
        private volatile DispatcherOperation? _observerOperationCall = null; //stage 7
        private void callObserver()
        {
            if (_observerOperationCall is null || _observerOperationCall.Status == DispatcherOperationStatus.Completed)
                _observerOperationCall = Dispatcher.BeginInvoke(() =>
                {
                    if(ButtonText == "Update")
                    {
                        int id = CurrentCall!.CallId;
                        CurrentCall = null;
                        CurrentCall = s_bl.Call.CallDetails(id);
                        CallAssignLst = CurrentCall.CallAssignLst;
                    }
                    
                });
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        => s_bl.Call.AddObserver(callObserver);


        private void Window_Closed(object sender, EventArgs e)
        => s_bl.Call.RemoveObserver(callObserver);

        public DateTime Clock { get; set; } = s_bl.Admin.GetClock();//a property to store the clock from the bl
    }

}
