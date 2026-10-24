using DBMitev.Class;
using DBMitev.Windows;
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

namespace DBMitev
{
    public enum Tables
    {
        Libraries,
        Literature,
        LiteratureIssuances,
        Readers,
        ReadingHalls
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
                LiteratureListView, LiteratureIssuancesListView, 
                ReadersListView, 
                ReadingHallsListView
            };

            _checkBoxes = new List<CheckBox>() {
                CheckBoxLibraries,
                CheckBoxLiterature,
                CheckBoxLiteratureIssuances,
                CheckBoxReaders,
                CheckBoxReadingHalls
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

        private void CheckBox_Literature(object sender, RoutedEventArgs e)
        {
            SetTable(LiteratureListView,2);
            _currentables = Tables.Literature;
        }

        private void CheckBox_LiteratureIssuances(object sender, RoutedEventArgs e)
        {
            SetTable(LiteratureIssuancesListView,3);
            _currentables = Tables.LiteratureIssuances;
        }

        private void CheckBox_Readers(object sender, RoutedEventArgs e)
        {
            SetTable(ReadersListView,4);
            _currentables = Tables.Readers;
        }

        private void CheckBox_ReadingHalls(object sender, RoutedEventArgs e)
        {
            SetTable(ReadingHallsListView,5);
            _currentables = Tables.ReadingHalls;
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
                case Tables.Literature:
                    List<Literature> literature = db.Literature.OrderBy(x => x.LiteratureID).ToList();
                    _currentListView.ItemsSource = literature;
                    break;
                case Tables.LiteratureIssuances:
                    List<LiteratureIssuances> literatureIssuances = db.LiteratureIssuances.OrderBy(x => x.IssuanceID).ToList();
                    _currentListView.ItemsSource = literatureIssuances;
                    break;
                case Tables.Readers:
                    List<Readers> readers = db.Readers.OrderBy(x => x.ReaderID).ToList();
                    _currentListView.ItemsSource = readers;
                    break;
                case Tables.ReadingHalls:
                    List<ReadingHalls> readingHalls = db.ReadingHalls.OrderBy(x => x.ReadingHallID).ToList();
                    _currentListView.ItemsSource = readingHalls;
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