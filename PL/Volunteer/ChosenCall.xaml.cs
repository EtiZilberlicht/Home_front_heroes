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

namespace PL.Volunteer
{
    /// <summary>
    /// Interaction logic for ChosenCall.xaml
    /// </summary>
    public partial class ChosenCall : Window
    {
        static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        public ChosenCall(string? description, string origin, string destination)
        {
            //get all the details of the call
            Description = description;
            Origin = origin;
            Destination = destination;
            try
            {
                Map = s_bl.Call.GetMapImageWithRoutes(origin, destination);// return a url of the map with the route
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to retrieve map in ChosenCall: {ex.Message}");
                Map = ""; // Fallback: no map image
            }
            InitializeComponent();
        }
        public string? Description { get; set; } = "";
        public string? Origin { get; set; } = "";
        public string? Destination { get; set; } = "";
        public string? Map { get; set; } = "";
    }
}
