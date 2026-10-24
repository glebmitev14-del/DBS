using DBDuginova.Class;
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

namespace DBDuginova.Windows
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

        // КНОПКА «НАЙТИ»: Загружает данные из БД и строит интерфейс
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
                case Tables.Libraries: _loadedEntity = db.Libraries.Find(_recordId); break;
                case Tables.LibraryFunds: _loadedEntity = db.LibraryFunds.Find(_recordId); break;
                case Tables.LiteratureTypes: _loadedEntity = db.LiteratureTypes.Find(_recordId); break;
                case Tables.Employees: _loadedEntity = db.Employees.Find(_recordId); break;
                case Tables.FundReplenishments: _loadedEntity = db.FundReplenishments.Find(_recordId); break;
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
                    case Tables.Libraries:
                        var lib = (Libraries)_loadedEntity;
                        lib.Name = _generatedTextBoxes["Name"].Text;
                        lib.Address = _generatedTextBoxes["Address"].Text;
                        lib.City = _generatedTextBoxes["City"].Text;
                        break;

                    case Tables.LibraryFunds:
                        var fund = (LibraryFunds)_loadedEntity;
                        fund.FundName = _generatedTextBoxes["FundName"].Text;
                        fund.LibraryID = int.Parse(_generatedTextBoxes["LibraryID"].Text);
                        fund.BooksCount = int.Parse(_generatedTextBoxes["BooksCount"].Text);
                        fund.MagazinesCount = int.Parse(_generatedTextBoxes["MagazinesCount"].Text);
                        fund.NewspapersCount = int.Parse(_generatedTextBoxes["NewspapersCount"].Text);
                        fund.CollectionsCount = int.Parse(_generatedTextBoxes["CollectionsCount"].Text);
                        fund.DissertationsCount = int.Parse(_generatedTextBoxes["DissertationsCount"].Text);
                        fund.AbstractsCount = int.Parse(_generatedTextBoxes["AbstractsCount"].Text);
                        break;

                    case Tables.LiteratureTypes:
                        var lt = (LiteratureTypes)_loadedEntity;
                        lt.TypeName = _generatedTextBoxes["TypeName"].Text;
                        break;

                    case Tables.Employees:
                        var emp = (Employees)_loadedEntity;
                        emp.LastName = _generatedTextBoxes["LastName"].Text;
                        emp.LibraryID = int.Parse(_generatedTextBoxes["LibraryID"].Text);
                        emp.Position = _generatedTextBoxes["Position"].Text;
                        emp.BirthYear = int.Parse(_generatedTextBoxes["BirthYear"].Text);
                        emp.HireYear = int.Parse(_generatedTextBoxes["HireYear"].Text);
                        emp.Education = _generatedTextBoxes["Education"].Text;
                        emp.Salary = decimal.Parse(_generatedTextBoxes["Salary"].Text);
                        break;

                    case Tables.FundReplenishments:
                        var rep = (FundReplenishments)_loadedEntity;
                        rep.FundID = int.Parse(_generatedTextBoxes["FundID"].Text);
                        rep.EmployeeID = int.Parse(_generatedTextBoxes["EmployeeID"].Text);
                        rep.ReplenishmentDate = DateTime.Parse(_generatedTextBoxes["ReplenishmentDate"].Text);
                        rep.SourceTitle = _generatedTextBoxes["SourceTitle"].Text;
                        rep.LiteratureTypeID = int.Parse(_generatedTextBoxes["LiteratureTypeID"].Text);
                        rep.Publisher = _generatedTextBoxes["Publisher"].Text;
                        rep.PublishDate = DateTime.Parse(_generatedTextBoxes["PublishDate"].Text);
                        rep.CopiesCount = int.Parse(_generatedTextBoxes["CopiesCount"].Text);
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
