using DBMitev.Class;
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

namespace DBMitev.Windows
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
                case Tables.Literature: _loadedEntity = db.Literature.Find(_recordId); break;
                case Tables.LiteratureIssuances: _loadedEntity = db.LiteratureIssuances.Find(_recordId); break;
                case Tables.Readers: _loadedEntity = db.Readers.Find(_recordId); break;
                case Tables.ReadingHalls: _loadedEntity = db.ReadingHalls.Find(_recordId); break;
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

                    case Tables.Literature:
                        var lit = (Literature)_loadedEntity;
                        lit.Title = _generatedTextBoxes["Title"].Text;
                        lit.Category = _generatedTextBoxes["Category"].Text;
                        lit.Authors = _generatedTextBoxes["Authors"].Text;
                        lit.Publisher = _generatedTextBoxes["Publisher"].Text;
                        lit.PublicationYear = int.Parse(_generatedTextBoxes["PublicationYear"].Text);
                        lit.PageCount = int.Parse(_generatedTextBoxes["PageCount"].Text);
                        lit.ReadingHallID = int.Parse(_generatedTextBoxes["ReadingHallID"].Text);
                        break;

                    case Tables.LiteratureIssuances:
                        var iss = (LiteratureIssuances)_loadedEntity;
                        iss.ReaderID = int.Parse(_generatedTextBoxes["ReaderID"].Text);
                        iss.LiteratureID = int.Parse(_generatedTextBoxes["LiteratureID"].Text);
                        iss.IssueDate = DateTime.Parse(_generatedTextBoxes["IssueDate"].Text);
                        iss.IssuePeriod = _generatedTextBoxes["IssuePeriod"].Text;
                        iss.IssuanceType = _generatedTextBoxes["IssuanceType"].Text;

                        string txtDeposit = _generatedTextBoxes["HasDeposit"].Text.ToLower();
                        iss.HasDeposit = txtDeposit == "true" || txtDeposit == "1";
                        break;

                    case Tables.Readers:
                        var reader = (Readers)_loadedEntity;
                        reader.LastName = _generatedTextBoxes["LastName"].Text;
                        reader.FirstName = _generatedTextBoxes["FirstName"].Text;
                        reader.Patronymic = _generatedTextBoxes["Patronymic"].Text;
                        reader.Category = _generatedTextBoxes["Category"].Text;
                        reader.WorkplaceOrStudy = _generatedTextBoxes["WorkplaceOrStudy"].Text;
                        reader.Age = int.Parse(_generatedTextBoxes["Age"].Text);
                        reader.RegistrationDate = DateTime.Parse(_generatedTextBoxes["RegistrationDate"].Text);
                        break;

                    case Tables.ReadingHalls:
                        var hall = (ReadingHalls)_loadedEntity;
                        hall.Name = _generatedTextBoxes["Name"].Text;
                        hall.LibraryID = int.Parse(_generatedTextBoxes["LibraryID"].Text);
                        hall.LiteratureUnitsCount = int.Parse(_generatedTextBoxes["LiteratureUnitsCount"].Text);
                        hall.SeatsCount = int.Parse(_generatedTextBoxes["SeatsCount"].Text);
                        hall.WorkingHours = _generatedTextBoxes["WorkingHours"].Text;
                        hall.Floor = int.Parse(_generatedTextBoxes["Floor"].Text);
                        hall.EmployeesCount = int.Parse(_generatedTextBoxes["EmployeesCount"].Text);
                        break;
                }


                db.SaveChanges();

                MessageBox.Show("Изменения успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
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
