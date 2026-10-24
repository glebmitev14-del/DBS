using DBDuginova.Class;
using DBDuginova.Windows;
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

namespace DBDuginova
{
    public enum Tables
    {
        Libraries,
        LibraryFunds,
        LiteratureTypes,
        Employees,
        FundReplenishments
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
                LibrariesListView, 
                LibraryFundsListView, LiteratureTypesListView, 
                EmployeesListView, 
                FundReplenishmentsListView
            };

            _checkBoxes = new List<CheckBox>() {
                CheckBoxLibraries,
                CheckBoxLibraryFunds,
                CheckBoxLiteratureTypes,
                CheckBoxEmployees,
                CheckBoxFundReplenishments
            };

            _currentListView = LibrariesListView;

            SetTable(LibrariesListView,1);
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

        private void CheckBox_Libraries(object sender, RoutedEventArgs e)
        {
            SetTable(LibrariesListView,1);
            _currentables = Tables.Libraries;
        }

        private void CheckBox_LibraryFunds(object sender, RoutedEventArgs e)
        {
            SetTable(LibraryFundsListView,2);
            _currentables = Tables.LibraryFunds;
        }

        private void CheckBox_LiteratureTypes(object sender, RoutedEventArgs e)
        {
            SetTable(LiteratureTypesListView,3);
            _currentables = Tables.LiteratureTypes;
        }

        private void CheckBox_Employees(object sender, RoutedEventArgs e)
        {
            SetTable(EmployeesListView,4);
            _currentables = Tables.Employees;
        }

        private void CheckBox_FundReplenishments(object sender, RoutedEventArgs e)
        {
            SetTable(FundReplenishmentsListView,5);
            _currentables = Tables.FundReplenishments;
        }

        private void ShowDataDB(object sender, RoutedEventArgs e)
        {
            using AppDBContex db = new AppDBContex();

            switch (_currentables)
            {
                case Tables.Libraries:
                    List<Libraries> libraries = db.Libraries.OrderBy(x => x.LibraryID).ToList();
                    _currentListView.ItemsSource = libraries;
                    break;
                case Tables.LibraryFunds:
                    List<LibraryFunds> libraryFunds = db.LibraryFunds.OrderBy(x => x.FundID).ToList();
                    _currentListView.ItemsSource = libraryFunds;
                    break;
                case Tables.LiteratureTypes:
                    List<LiteratureTypes> literatureTypes = db.LiteratureTypes.OrderBy(x => x.LiteratureTypeID).ToList();
                    _currentListView.ItemsSource = literatureTypes;
                    break;
                case Tables.Employees:
                    List<Employees> employees = db.Employees.OrderBy(x => x.EmployeeID).ToList();
                    _currentListView.ItemsSource = employees;
                    break;
                case Tables.FundReplenishments:
                    List<FundReplenishments> fundReplenishments = db.FundReplenishments.OrderBy(x => x.ReplenishmentID).ToList();
                    _currentListView.ItemsSource = fundReplenishments;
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
