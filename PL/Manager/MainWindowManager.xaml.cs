using System.Text;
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
using BlApi;

namespace PL.Manager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindowManager : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
        private int id;
        public MainWindowManager(int id)
        {
            InitializeComponent();
            this.id = id;
        }

        /// <summary>
        /// Dependency property for the current time
        /// </summary>
        public DateTime CurrentTime
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }
        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(MainWindowManager));


        /// <summary>
        /// A flag that checks whether in simulation mode or not
        /// </summary>
        public bool IsSimulating
        {
            get { return (bool)GetValue(IsSimulatingProperty); }
            set { SetValue(IsSimulatingProperty, value); }
        }

        // Using a DependencyProperty as the backing store for IsSimulating.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsSimulatingProperty =
            DependencyProperty.Register("IsSimulating", typeof(bool), typeof(MainWindowManager), new PropertyMetadata(false));


        /// <summary>
        /// Dependency property for the interval of the simulator
        /// </summary>
        public string Interval
        {
            get { return (string)GetValue(IntervalProperty); }
            set { SetValue(IntervalProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Interval.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IntervalProperty =
            DependencyProperty.Register("Interval", typeof(string), typeof(MainWindowManager));

        /// <summary>
        /// Start or stop the simulator
        /// </summary>
        private void btnSimulatorStartStop_Click(object sender, RoutedEventArgs e)
        {
            if (IsSimulating)
            {
                s_bl.Admin.StopSimulator();
                IsSimulating = false;
            }
            else
            {
                if (int.TryParse(Interval, out int interval))
                {
                    s_bl.Admin.StartSimulator(interval);
                    IsSimulating = true;
                }
            }
        }
        /// <summary>
        /// Add one minute to the clock
        /// </summary>
        private void btnAddOneMinute_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.PromoteClock(BO.TimeUnits.Minute);
        }
        /// <summary>
        /// Add one hour to the clock
        /// </summary>
        private void btnAddOneHour_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.PromoteClock(BO.TimeUnits.Hour);
        }
        /// <summary>
        /// Add one day to the clock
        /// </summary>
        private void btnAddOneDay_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.PromoteClock(BO.TimeUnits.Day);
        }
        /// <summary>
        /// Add one month to the clock
        /// </summary>
        private void btnAddOneMonth_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.PromoteClock(BO.TimeUnits.Month);
        }
        /// <summary>
        /// Add one year to the clock
        /// </summary>
        private void btnAddOneYear_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.PromoteClock(BO.TimeUnits.Year);
        }
        /// <summary>
        /// Dependency property for the risk range
        /// </summary>
        public TimeSpan RiskRange
        {
            get { return (TimeSpan)GetValue(RiskRangeProperty); }
            set { SetValue(RiskRangeProperty, value); }
        }
        public static readonly DependencyProperty RiskRangeProperty =
            DependencyProperty.Register("RiskRange", typeof(TimeSpan), typeof(MainWindowManager));
        /// <summary>
        /// Set the risk range by clicking the button
        /// </summary>
        private void btnSetRiskRange_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.SetRiskRange(RiskRange);
        }
        /// <summary>
        /// Observer for the clock
        /// </summary>
        private volatile DispatcherOperation? _observerOperationClock = null; //stage 7
        private void clockObserver()
        {
            if (_observerOperationClock is null || _observerOperationClock.Status == DispatcherOperationStatus.Completed)
                _observerOperationClock = Dispatcher.BeginInvoke(() =>
                {
                    CurrentTime = s_bl.Admin.GetClock();
                });
        }
        /// <summary>
        /// Observer for the configuration
        /// </summary>
        private volatile DispatcherOperation? _observerOperationRiskRange = null; //stage 7
        private void configObserver()
        {
            if (_observerOperationRiskRange is null || _observerOperationRiskRange.Status == DispatcherOperationStatus.Completed)
                _observerOperationRiskRange = Dispatcher.BeginInvoke(() =>
                {
                    RiskRange = s_bl.Admin.GetRiskRange();
                });
        }
        /// <summary>
        /// Add the observers for the clock and the configuration
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            CurrentTime = s_bl.Admin.GetClock();
            RiskRange = s_bl.Admin.GetRiskRange();
            s_bl.Admin.AddClockObserver(clockObserver);
            s_bl.Admin.AddConfigObserver(configObserver);
        }
        /// <summary>
        /// Remove the observers for the clock and the configuration
        /// </summary>
        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Admin.RemoveClockObserver(clockObserver);
            s_bl.Admin.RemoveConfigObserver(configObserver);
            MainWindow.ManagerConnected = false;
            IsSimulating = false;
        }
        /// <summary>
        /// Open the Volunteers window
        /// </summary>
        private void btnVolunteers_Click(object sender, RoutedEventArgs e)
        {
            new Volunteer.VolunteerListWindow(id).Show();
        }

        /// <summary>
        /// Open the Calls window
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCalls_Click(object sender, RoutedEventArgs e)
        {
            new Call.CallListWindow(id).Show();

        }


        /// <summary>
        /// Show message box to confirm the initialization and then initialize
        /// </summary>
        private void initialize_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult mbResult = MessageBox.Show("Are you sure you want to initialize?", "Message",
                             MessageBoxButton.YesNo,
                             MessageBoxImage.Question,
                             MessageBoxResult.Yes);
            if (mbResult == MessageBoxResult.Yes)
            {
                closeAllWindows();
                Mouse.OverrideCursor = Cursors.Wait;
                s_bl.Admin.Initialize();
                Mouse.OverrideCursor = null;
            }
        }
        /// <summary>
        /// Show message box to confirm the reset and then reset
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void reset_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult mbResult = MessageBox.Show("Are you sure you want to reset?", "Message",
                             MessageBoxButton.YesNo,
                             MessageBoxImage.Question,
                             MessageBoxResult.Yes);
            if (mbResult == MessageBoxResult.Yes)
            {
                closeAllWindows();
                Mouse.OverrideCursor = Cursors.Wait;
                s_bl.Admin.Reset();
                Mouse.OverrideCursor = null;
            }
        }
        /// <summary>
        /// Close all windows except the main window
        ///</summary>
        private void closeAllWindows()
        {
            // get all the open windows
            var openWindows = Application.Current.Windows.OfType<Window>().ToList();

            // scan all the open windows
            foreach (var window in openWindows)
            {
                // in case the window is not the main window and not this window
                if (window != this && window != Application.Current.MainWindow)
                {
                    window.Close(); // close the window
                }
            }
        }
    }


}
