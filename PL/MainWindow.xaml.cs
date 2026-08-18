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


namespace PL;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
    public MainWindow()
    {
        ToLogIn = false; //set the default value of ToLogIn to false
        AboutUs = false; //set the default value of AboutUs to false
        EyeSign = false; //set the default value of EyeSign to false
        InitializeComponent();
    }

    /// <summary>
    /// a property that indicates if the user is trying to log in
    /// </summary>
    public bool ToLogIn
    {
        get { return (bool)GetValue(ToLogInProperty); }
        set { SetValue(ToLogInProperty, value); }
    }

    // Using a DependencyProperty as the backing store for ToLogIn.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ToLogInProperty =
        DependencyProperty.Register("ToLogIn", typeof(bool), typeof(MainWindow));



    public bool AboutUs
    {
        get { return (bool)GetValue(AboutUsProperty); }
        set { SetValue(AboutUsProperty, value); }
    }

    // Using a DependencyProperty as the backing store for AboutUs.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty AboutUsProperty =
        DependencyProperty.Register("AboutUs", typeof(bool), typeof(MainWindow));


    /// <summary>
    /// the small window that pops up when the user tries to log in apears
    /// </summary>

    private void btnLogin_Click(object sender, RoutedEventArgs e)
    {
        ToLogIn = true;
    }

    /// <summary>
    /// close the small window that pops up when the user tries to log in
    /// </summary>

    private void btnCloseLogin_Click(object sender, RoutedEventArgs e)
    {
        ToLogIn = false;
    }

    /// <summary>
    /// show the about us information
    /// </summary>
    private void btnAboutUs_Click(object sender, RoutedEventArgs e)
    {
        AboutUs = true;
    }

    private void firstSight_Click(object sender, RoutedEventArgs e)
    {
        AboutUs = false;
    }
    public string UserName
    {
        get { return (string)GetValue(UserNameProperty); }
        set { SetValue(UserNameProperty, value); }
    }

    // Using a DependencyProperty as the backing store for UserName.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty UserNameProperty =
        DependencyProperty.Register("UserName", typeof(string), typeof(MainWindow), new PropertyMetadata(""));



    /// <summary>
    /// the password of the user that need to be dependent property to be able to bind to the password box
    /// </summary>
    public string Password
    {
        get { return (string)GetValue(PasswordProperty); }
        set { SetValue(PasswordProperty, value); }
    }

    // Using a DependencyProperty as the backing store for Password.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty PasswordProperty =
        DependencyProperty.Register("Password", typeof(string), typeof(MainWindow));

    public static bool ManagerConnected { get; set; } = false; // a property that indicates if a manager is connected

    /// <summary>
    /// pressing the login button tries to log in the user
    /// </summary>
    private void btnLoginTry_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var volOrMang = s_bl.Volunteer.Login(UserName, Password); // gives the role of the user
            switch (volOrMang)
            {
                case BO.Role.Volunteer: // if a volunteer so it opens the volunteer window
                    new Volunteer.MainWindowVolunteer(s_bl.Volunteer.IdFromUser(UserName, Password)).Show();
                    break;
                case BO.Role.Manager: // if a manager so it asks if the user wants to log in as a manager, press yes to open the manager window and no to open the volunteer window
                    MessageBoxResult mbResult = MessageBox.Show("Login as a manager?", "Message",
                         MessageBoxButton.YesNo,
                         MessageBoxImage.Question,
                         MessageBoxResult.Yes);
                    switch (mbResult)
                    {
                        case MessageBoxResult.Yes:
                            if (ManagerConnected) // can connect only one manager
                                MessageBox.Show("Manager already connected", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            else
                            {
                                new Manager.MainWindowManager(s_bl.Volunteer.IdFromUser(UserName, Password)).Show();
                                ManagerConnected = true;
                            }
                            break;
                        case MessageBoxResult.No:
                            new Volunteer.MainWindowVolunteer(s_bl.Volunteer.IdFromUser(UserName, Password)).Show();
                            break;
                        default:
                            break;
                    }
                    break;
                default:
                    break;
            }
            // reset the values of the user name and the password to the next user
            UserName = "";
            resetPasswordBox(this);
            ToLogIn = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// the property that indicates if the user wants to see the password or not
    /// </summary>
    public bool EyeSign
    {
        get { return (bool)GetValue(EyeSignProperty); }
        set { SetValue(EyeSignProperty, value); }
    }

    // Using a DependencyProperty as the backing store for EyeSign.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty EyeSignProperty =
        DependencyProperty.Register("EyeSign", typeof(bool), typeof(MainWindow));

    /// <summary>
    /// show the password when the user wants to see it
    /// </summary>
    private void seePass_MouseEnter(object sender, MouseEventArgs e)
    {
        EyeSign = true;
    }

    /// <summary>
    /// the password is hidden when the user see dots
    /// </summary>
    private void dontSeePass_MouseLeave(object sender, MouseEventArgs e)
    {
        EyeSign = false;
    }

    /// <summary>
    /// get the password from the password box
    /// </summary>
    private void updPass_PasswordChanged(object sender, RoutedEventArgs e)
    {
        Password = getPasswordFromPasswordBox(this);
    }

    /// <summary>
    /// find a specific control
    /// </summary>
    private static T? findChild<T>(DependencyObject parent)
    where T : DependencyObject
    {
        if (parent == null) return null;

        int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
        for (int i = 0; i < childrenCount; i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T foundChild)
            {
                return foundChild;
            }

            var childItem = findChild<T>(child);
            if (childItem != null)
            {
                return childItem;
            }
        }

        return null;
    }

    /// <summary>
    /// get the value from the password box
    /// </summary>
    private static string getPasswordFromPasswordBox(Window window)
    {
        PasswordBox? passwordBox = findChild<PasswordBox>(window);
        if (passwordBox != null)
        {
            return passwordBox.Password;
        }
        return string.Empty;
    }

    /// <summary>
    /// reset the password box for the next user
    /// </summary>
    private void resetPasswordBox(Window window)
    {
        PasswordBox? passwordBox = findChild<PasswordBox>(window);
        if (passwordBox != null)
        {
            passwordBox.Password = "";
        }
    }

    private void btnInstagram_Click(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = "https://www.instagram.com/forum_neshotmil/?hl=he",
            UseShellExecute = true
        });
    }

    private void btnIFacebook_Click(object sender, RoutedEventArgs e)
    {
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = "https://www.facebook.com/haogen4families/?locale=he_IL",
            UseShellExecute = true
        });
    }
    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        MessageBoxResult leaveResult = MessageBox.Show("Are you sure you want to leave?", "Message",
        MessageBoxButton.YesNo,
        MessageBoxImage.Question,
        MessageBoxResult.Yes);
        switch (leaveResult)
        {
            case MessageBoxResult.Yes:
                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    closeAllWindows(); // close all the windows after the user leaves
                }));
                break;
            case MessageBoxResult.No:
                e.Cancel = true;
                break;
            default:
                break;
        }
    }
    private void closeAllWindows()
    {
        foreach (Window window in Application.Current.Windows)
        {
            window.Close();
        }
    }
}
