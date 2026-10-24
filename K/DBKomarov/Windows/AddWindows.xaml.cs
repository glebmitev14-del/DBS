using DBKomarov.Class;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DBKomarov.Windows
{
    public partial class AddWindows : Window
    {
        private Dictionary<string, TextBox> _textBoxes = new Dictionary<string, TextBox>();
        private Tables _currentTable;
        private int countColumns = 0;
        IEntityType entityType;
        public AddWindows(Tables tables)
        {
            InitializeComponent();
            _currentTable = tables;
            SetTable(tables);

            foreach (var property in entityType.GetProperties())
            {
                if (property.IsPrimaryKey())
                    continue;
                TextBlock textblock = new TextBlock
                {
                    Text = $"{property.Name.ToString()} ({property.FieldInfo.FieldType.Name})",
                    Margin = new Thickness(0,10,0,3),
                    FontWeight = FontWeights.Bold
                };

                if (property.ClrType == typeof(bool))
                    textblock.Text += ("True/False");
                TextBox textbox = new TextBox
                {
                    Name = $"{property.Name.ToString()}",
                    Height = 25,
                    HorizontalAlignment = HorizontalAlignment.Stretch
                };

                _textBoxes.Add(property.Name,textbox);

                DStackPanel.Children.Add(textblock);
                DStackPanel.Children.Add(textbox);
            }
        }

        private void SetTable(Tables tables)
        {
            using AppDBContex db = new AppDBContex();
            
            switch (tables)
            {
                case Tables.Vehicles:
                    entityType = db.Model.FindEntityType(typeof(Vehicles));
                    countColumns = entityType.GetProperties().Count();
                    break;
                case Tables.Routes:
                    entityType = db.Model.FindEntityType(typeof(Routes));
                    countColumns = entityType.GetProperties().Count();
                    break;
                case Tables.Drivers:
                    entityType = db.Model.FindEntityType(typeof(Drivers));
                    countColumns = entityType.GetProperties().Count();
                    break;
                case Tables.Employees:
                    entityType = db.Model.FindEntityType(typeof(Employees));
                    countColumns = entityType.GetProperties().Count();
                    break;
                case Tables.GarageFacilities:
                    entityType = db.Model.FindEntityType(typeof(GarageFacilities));
                    countColumns = entityType.GetProperties().Count();
                    break;
            }
        }

        private void AddAndSaveData(object sender, RoutedEventArgs e)
        {
            using AppDBContex db = new AppDBContex();

            try
            {
                switch (_currentTable)
                {
                    case Tables.Vehicles:
                        Vehicles vehicles = new Vehicles
                        {
                            VehicleName = _textBoxes["VehicleName"].Text,
                            OperatingHours = int.Parse(_textBoxes["OperatingHours"].Text),
                            Mileage = int.Parse(_textBoxes["Mileage"].Text),
                            RepairsCount = int.Parse(_textBoxes["RepairsCount"].Text),
                            Characteristics = _textBoxes["Characteristics"].Text,
                        };
                        db.Vehicles.Add(vehicles);
                        break;
                    case Tables.Routes:
                        Routes routes = new Routes
                        {
                            RouteName = _textBoxes["RouteName"].Text,
                            VehicleID = int.Parse(_textBoxes["VehicleID"].Text),
                            DriverID = int.Parse(_textBoxes["DriverID"].Text),
                            WorkSchedule = _textBoxes["WorkSchedule"].Text,
                        };
                        db.Routes.Add(routes);
                        break;
                    case Tables.Drivers:
                        Drivers drivers = new Drivers
                        {
                            LastName = _textBoxes["LastName"].Text,
                            FirstName = _textBoxes["FirstName"].Text,
                            Patronymic = _textBoxes["Patronymic"].Text,
                            BirthYear = int.Parse(_textBoxes["BirthYear"].Text),
                            HireYear = int.Parse(_textBoxes["HireYear"].Text),
                            Experience = int.Parse(_textBoxes["Experience"].Text),
                            Position = _textBoxes["Position"].Text,
                            Gender = _textBoxes["Gender"].Text,
                            Address = _textBoxes["Address"].Text,
                            City = _textBoxes["City"].Text,
                            Phone = _textBoxes["Phone"].Text,
                        };
                        db.Drivers.Add(drivers);
                        break;
                    case Tables.Employees:
                        Employees employees = new Employees()
                        {
                            Position = _textBoxes["Position"].Text,
                            LastName = _textBoxes["LastName"].Text,
                            FirstName = _textBoxes["FirstName"].Text,
                            Patronymic = _textBoxes["Patronymic"].Text,
                            BirthYear = int.Parse(_textBoxes["BirthYear"].Text),
                            HireYear = int.Parse(_textBoxes["HireYear"].Text),
                            Experience = int.Parse(_textBoxes["Experience"].Text),
                            Gender = _textBoxes["Gender"].Text,
                            Address = _textBoxes["Address"].Text,
                            City = _textBoxes["City"].Text,
                            Phone = _textBoxes["Phone"].Text,
                        };
                        db.Employees.Add(employees);
                        break;
                    case Tables.GarageFacilities:
                        GarageFacilities garageFacilities = new GarageFacilities()
                        {
                            GarageName = _textBoxes["GarageName"].Text,
                            VehicleID = int.Parse(_textBoxes["VehicleID"].Text),
                            RepairType = _textBoxes["RepairType"].Text,
                            AdmissionDate = DateTime.Parse(_textBoxes["AdmissionDate"].Text),
                            IssueDate = DateTime.Parse(_textBoxes["IssueDate"].Text),
                            RepairResult = _textBoxes["RepairResult"].Text,
                            EmployeeID = int.Parse(_textBoxes["EmployeeID"].Text)
                        };
                        db.GarageFacilities.Add(garageFacilities);
                        break;
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Не удалось добавить.\n{ex.Message}");
            }

            Close();
        }
    }
}
