using DBKomarov.Class;
using DBKomarov.Windows;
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

namespace DBKomarov
{
    public enum Tables
    {
        Vehicles,
        Routes,
        Drivers,
        Employees,
        GarageFacilities
    }

    public partial class MainWindow : Window
    {
        private List<ListView> _listViews;
        private List<CheckBox> _checkBoxes;

        private ListView _currentListView;

        public Tables _currentables { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            _listViews = new List<ListView>() {
                VehiclesListView, 
                RoutesListView, DriversListView, 
                EmployeesListView, 
                GarageFacilitiesListView
            };

            _checkBoxes = new List<CheckBox>() {
                CheckBoxVehicles,
                CheckBoxRoutes,
                CheckBoxDrivers,
                CheckBoxEmployees,
                CheckBoxGarageFacilities
            };

            _currentListView = VehiclesListView;

            SetTable(VehiclesListView,1);
        }

        private void SetTable(ListView listView,int current)
        {
            _currentListView = listView;


            foreach (ListView item in _listViews)
            {
                item.Visibility = Visibility.Hidden;
            }
            foreach (var item in _checkBoxes)
            {
                item.IsChecked = false;
            }
            current -= 1;

            _checkBoxes[current].IsChecked = true;
            _currentListView.Visibility = Visibility.Visible;
        }

        private void CheckBox_Vehicles(object sender, RoutedEventArgs e)
        {
            SetTable(VehiclesListView,1);
            _currentables = Tables.Vehicles;
        }

        private void CheckBox_Routes(object sender, RoutedEventArgs e)
        {
            SetTable(RoutesListView,2);
            _currentables = Tables.Routes;
        }

        private void CheckBox_Drivers(object sender, RoutedEventArgs e)
        {
            SetTable(DriversListView,3);
            _currentables = Tables.Drivers;
        }

        private void CheckBox_Employees(object sender, RoutedEventArgs e)
        {
            SetTable(EmployeesListView,4);
            _currentables = Tables.Employees;
        }

        private void CheckBox_GarageFacilities(object sender, RoutedEventArgs e)
        {
            SetTable(GarageFacilitiesListView,5);
            _currentables = Tables.GarageFacilities;
        }

        private void ShowDataDB(object sender, RoutedEventArgs e)
        {
            using AppDBContex db = new AppDBContex();

            switch (_currentables)
            {
                case Tables.Vehicles:
                    List<Vehicles> vehicles = db.Vehicles.OrderBy(x => x.VehicleID).ToList();
                    _currentListView.ItemsSource = vehicles;
                    break;
                case Tables.Routes:
                    List<Routes> routes = db.Routes.OrderBy(x => x.RouteID).ToList();
                    _currentListView.ItemsSource = routes;
                    break;
                case Tables.Drivers:
                    List<Drivers> drivers = db.Drivers.OrderBy(x => x.DriverID).ToList();
                    _currentListView.ItemsSource = drivers;
                    break;
                case Tables.Employees:
                    List<Employees> employees = db.Employees.OrderBy(x => x.EmployeeID).ToList();
                    _currentListView.ItemsSource = employees;
                    break;
                case Tables.GarageFacilities:
                    List<GarageFacilities> garageFacilities = db.GarageFacilities.OrderBy(x => x.GarageRecordID).ToList();
                    _currentListView.ItemsSource = garageFacilities;
                    break;
            }
        }

        private void AddOpenWindows(object sender, RoutedEventArgs e)
        {
            AddWindows addWindows = new AddWindows(_currentables);
            addWindows.Show();
        }

        private void DeleteOpenWindows(object sender, RoutedEventArgs e)
        {
            DeleteWindows deleteWindows = new DeleteWindows(_currentables);
            deleteWindows.Show();
        }

        private void UpdateOpenWindows(object sender, RoutedEventArgs e)
        {
            UpdateWindows updateWindows = new UpdateWindows(_currentables);
            updateWindows.Show();
        }
    }
}
