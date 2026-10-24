using DBKomarov.Class;
using Microsoft.EntityFrameworkCore;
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
    /// <summary>
    /// Логика взаимодействия для UpdateWindows.xaml
    /// </summary>
    public partial class UpdateWindows : Window
    {
        private Tables _currentTable;
        private int _recordId;
        private object _loadedEntity; 

        private Dictionary<string, TextBox> _generatedTextBoxes = new Dictionary<string, TextBox>();

        public UpdateWindows(Tables tables)
        {
            InitializeComponent();
            _currentTable = tables;
            Title = $"Редактирование записи ({_currentTable})";
        }

        private void FindButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TxtUpdateID.Text, out _recordId))
            {
                MessageBox.Show("Введите корректный числовой ID!", "Ошибка");
                return;
            }

            DynamicFieldsContainer.Children.Clear();
            _generatedTextBoxes.Clear();
            BtnSave.IsEnabled = false;

            using AppDBContex db = new AppDBContex();

            switch (_currentTable)
            {
                case Tables.Vehicles: _loadedEntity = db.Vehicles.Find(_recordId); break;
                case Tables.Routes: _loadedEntity = db.Routes.Find(_recordId); break;
                case Tables.Drivers: _loadedEntity = db.Drivers.Find(_recordId); break;
                case Tables.Employees: _loadedEntity = db.Employees.Find(_recordId); break;
                case Tables.GarageFacilities: _loadedEntity = db.GarageFacilities.Find(_recordId); break;
            }

            if (_loadedEntity == null)
            {
                MessageBox.Show("Запись с таким ID не найдена!", "Ошибка");
                return;
            }

            var entityType = db.Model.FindEntityType(_loadedEntity.GetType());
            if (entityType != null)
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.IsPrimaryKey()) continue;

                    TextBlock label = new TextBlock
                    {
                        Text = $"{property.Name} ({property.ClrType.Name}):",
                        Margin = new Thickness(0, 10, 0, 3),
                        FontWeight = FontWeights.Bold
                    };

                    object currentValue = property.PropertyInfo.GetValue(_loadedEntity);

                    TextBox textBox = new TextBox
                    {
                        Name = $"txt_{property.Name}",
                        Text = currentValue?.ToString() ?? string.Empty,
                        Height = 25,
                        HorizontalAlignment = HorizontalAlignment.Stretch
                    };

                    _generatedTextBoxes.Add(property.Name, textBox);
                    DynamicFieldsContainer.Children.Add(label);
                    DynamicFieldsContainer.Children.Add(textBox);
                }

                BtnSave.IsEnabled = true; 
                TxtUpdateID.IsEnabled = false;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            using AppDBContex db = new AppDBContex();

            try
            {

                db.Attach(_loadedEntity);

    
                switch (_currentTable)
                {
                    case Tables.Vehicles:
                        var veh = (Vehicles)_loadedEntity;
                        veh.VehicleName = _generatedTextBoxes["VehicleName"].Text;
                        veh.OperatingHours = int.Parse(_generatedTextBoxes["OperatingHours"].Text);
                        veh.Mileage = int.Parse(_generatedTextBoxes["Mileage"].Text);
                        veh.RepairsCount = int.Parse(_generatedTextBoxes["RepairsCount"].Text);
                        veh.Characteristics = _generatedTextBoxes["Characteristics"].Text;
                        break;

                    case Tables.Routes:
                        var route = (Routes)_loadedEntity;
                        route.RouteName = _generatedTextBoxes["RouteName"].Text;
                        route.VehicleID = int.Parse(_generatedTextBoxes["VehicleID"].Text);
                        route.DriverID = int.Parse(_generatedTextBoxes["DriverID"].Text);
                        route.WorkSchedule = _generatedTextBoxes["WorkSchedule"].Text;
                        break;

                    case Tables.Drivers:
                        var drv = (Drivers)_loadedEntity;
                        drv.LastName = _generatedTextBoxes["LastName"].Text;
                        drv.FirstName = _generatedTextBoxes["FirstName"].Text;
                        drv.Patronymic = _generatedTextBoxes["Patronymic"].Text;
                        drv.BirthYear = int.Parse(_generatedTextBoxes["BirthYear"].Text);
                        drv.HireYear = int.Parse(_generatedTextBoxes["HireYear"].Text);
                        drv.Experience = int.Parse(_generatedTextBoxes["Experience"].Text);
                        drv.Position = _generatedTextBoxes["Position"].Text;
                        drv.Gender = _generatedTextBoxes["Gender"].Text;
                        drv.Address = _generatedTextBoxes["Address"].Text;
                        drv.City = _generatedTextBoxes["City"].Text;
                        drv.Phone = _generatedTextBoxes["Phone"].Text;
                        break;

                    case Tables.Employees:
                        var emp = (Employees)_loadedEntity;
                        emp.Position = _generatedTextBoxes["Position"].Text;
                        emp.LastName = _generatedTextBoxes["LastName"].Text;
                        emp.FirstName = _generatedTextBoxes["FirstName"].Text;
                        emp.Patronymic = _generatedTextBoxes["Patronymic"].Text;
                        emp.BirthYear = int.Parse(_generatedTextBoxes["BirthYear"].Text);
                        emp.HireYear = int.Parse(_generatedTextBoxes["HireYear"].Text);
                        emp.Experience = int.Parse(_generatedTextBoxes["Experience"].Text);
                        emp.Gender = _generatedTextBoxes["Gender"].Text;
                        emp.Address = _generatedTextBoxes["Address"].Text;
                        emp.City = _generatedTextBoxes["City"].Text;
                        emp.Phone = _generatedTextBoxes["Phone"].Text;
                        break;

                    case Tables.GarageFacilities:
                        var gar = (GarageFacilities)_loadedEntity;
                        gar.GarageName = _generatedTextBoxes["GarageName"].Text;
                        gar.VehicleID = int.Parse(_generatedTextBoxes["VehicleID"].Text);
                        gar.RepairType = _generatedTextBoxes["RepairType"].Text;
                        gar.AdmissionDate = DateTime.Parse(_generatedTextBoxes["AdmissionDate"].Text);
                        gar.IssueDate = DateTime.Parse(_generatedTextBoxes["IssueDate"].Text);
                        gar.RepairResult = _generatedTextBoxes["RepairResult"].Text;
                        gar.EmployeeID = int.Parse(_generatedTextBoxes["EmployeeID"].Text);
                        break;
                }


                db.SaveChanges();

                MessageBox.Show("Изменения успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                string message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Не удалось обновить запись: {message}", "Ошибка БД");
            }
        }
    }
}
