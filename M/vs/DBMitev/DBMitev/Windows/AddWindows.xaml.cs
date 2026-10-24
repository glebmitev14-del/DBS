using DBMitev.Class;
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

namespace DBMitev.Windows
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
                case Tables.Libraries:
                    entityType = db.Model.FindEntityType(typeof(Libraries));
                    countColumns = entityType.GetProperties().Count();
                    break;
                case Tables.Literature:
                    entityType = db.Model.FindEntityType(typeof(Literature));
                    countColumns = entityType.GetProperties().Count();
                    break;
                case Tables.LiteratureIssuances:
                    entityType = db.Model.FindEntityType(typeof(LiteratureIssuances));
                    countColumns = entityType.GetProperties().Count();
                    break;
                case Tables.Readers:
                    entityType = db.Model.FindEntityType(typeof(Readers));
                    countColumns = entityType.GetProperties().Count();
                    break;
                case Tables.ReadingHalls:
                    entityType = db.Model.FindEntityType(typeof(ReadingHalls));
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
                    case Tables.Libraries:
                        Libraries libraries = new Libraries
                        {
                            Name = _textBoxes["Name"].Text,
                            Address = _textBoxes["Address"].Text,
                            City = _textBoxes["City"].Text,
                        };
                        db.Libraries.Add(libraries);
                        break;
                    case Tables.Literature:
                        Literature literature = new Literature
                        {
                            Authors = _textBoxes["Authors"].Text,
                            Category = _textBoxes["Category"].Text,
                            PageCount = int.Parse(_textBoxes["PageCount"].Text),
                            PublicationYear = int.Parse(_textBoxes["PublicationYear"].Text),
                            Publisher = _textBoxes["Publisher"].Text,
                            ReadingHallID = int.Parse(_textBoxes["ReadingHallID"].Text),
                            Title = _textBoxes["Title"].Text,
                        };
                        db.Literature.Add(literature);
                        break;
                    case Tables.LiteratureIssuances:
                        LiteratureIssuances literatureIssuances = new LiteratureIssuances
                        {
                            HasDeposit = bool.Parse(_textBoxes["HasDeposit"].Text),
                            IssuanceType = _textBoxes["IssuanceType"].Text,
                            IssueDate = DateTime.Parse(_textBoxes["IssueDate"].Text),
                            IssuePeriod = _textBoxes["IssuePeriod"].Text,
                            LiteratureID = int.Parse(_textBoxes["LiteratureID"].Text),
                            ReaderID = int.Parse(_textBoxes["ReaderID"].Text),
                        };
                        db.LiteratureIssuances.Add(literatureIssuances);
                        break;
                    case Tables.Readers:
                        Readers readers = new Readers()
                        {
                            Age = int.Parse(_textBoxes["Age"].Text),
                            Category = _textBoxes["Category"].Text,
                            LastName = _textBoxes["LastName"].Text,
                            FirstName = _textBoxes["FirstName"].Text,
                            Patronymic = _textBoxes["Patronymic"].Text,
                            RegistrationDate = DateTime.Parse(_textBoxes["RegistrationDate"].Text),
                            WorkplaceOrStudy = _textBoxes["WorkplaceOrStudy"].Text,
                        };
                        db.Readers.Add(readers);
                        break;
                    case Tables.ReadingHalls:
                        ReadingHalls readingHalls = new ReadingHalls()
                        {
                            EmployeesCount = int.Parse(_textBoxes["EmployeesCount"].Text),
                            Floor = int.Parse(_textBoxes["Floor"].Text),
                            LiteratureUnitsCount = int.Parse(_textBoxes["LiteratureUnitsCount"].Text),
                            Name = _textBoxes["Name"].Text,
                            LibraryID = int.Parse(_textBoxes["LibraryID"].Text),
                            WorkingHours = _textBoxes["WorkingHours"].Text,
                            SeatsCount = int.Parse(_textBoxes["SeatsCount"].Text)
                        };
                        db.ReadingHalls.Add(readingHalls);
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
