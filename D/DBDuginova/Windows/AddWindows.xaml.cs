using DBDuginova.Class;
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

namespace DBDuginova.Windows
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
                case Tables.LibraryFunds:
                    entityType = db.Model.FindEntityType(typeof(LibraryFunds));
                    countColumns = entityType.GetProperties().Count();
                    break;
                case Tables.LiteratureTypes:
                    entityType = db.Model.FindEntityType(typeof(LiteratureTypes));
                    countColumns = entityType.GetProperties().Count();
                    break;
                case Tables.Employees:
                    entityType = db.Model.FindEntityType(typeof(Employees));
                    countColumns = entityType.GetProperties().Count();
                    break;
                case Tables.FundReplenishments:
                    entityType = db.Model.FindEntityType(typeof(FundReplenishments));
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
                    case Tables.LibraryFunds:
                        LibraryFunds libraryFunds = new LibraryFunds
                        {
                            FundName = _textBoxes["FundName"].Text,
                            LibraryID = int.Parse(_textBoxes["LibraryID"].Text),
                            BooksCount = int.Parse(_textBoxes["BooksCount"].Text),
                            MagazinesCount = int.Parse(_textBoxes["MagazinesCount"].Text),
                            NewspapersCount = int.Parse(_textBoxes["NewspapersCount"].Text),
                            CollectionsCount = int.Parse(_textBoxes["CollectionsCount"].Text),
                            DissertationsCount = int.Parse(_textBoxes["DissertationsCount"].Text),
                            AbstractsCount = int.Parse(_textBoxes["AbstractsCount"].Text),
                        };
                        db.LibraryFunds.Add(libraryFunds);
                        break;
                    case Tables.LiteratureTypes:
                        LiteratureTypes literatureTypes = new LiteratureTypes
                        {
                            TypeName = _textBoxes["TypeName"].Text,
                        };
                        db.LiteratureTypes.Add(literatureTypes);
                        break;
                    case Tables.Employees:
                        Employees employees = new Employees()
                        {
                            LastName = _textBoxes["LastName"].Text,
                            LibraryID = int.Parse(_textBoxes["LibraryID"].Text),
                            Position = _textBoxes["Position"].Text,
                            BirthYear = int.Parse(_textBoxes["BirthYear"].Text),
                            HireYear = int.Parse(_textBoxes["HireYear"].Text),
                            Education = _textBoxes["Education"].Text,
                            Salary = decimal.Parse(_textBoxes["Salary"].Text),
                        };
                        db.Employees.Add(employees);
                        break;
                    case Tables.FundReplenishments:
                        FundReplenishments fundReplenishments = new FundReplenishments()
                        {
                            FundID = int.Parse(_textBoxes["FundID"].Text),
                            EmployeeID = int.Parse(_textBoxes["EmployeeID"].Text),
                            ReplenishmentDate = DateTime.Parse(_textBoxes["ReplenishmentDate"].Text),
                            SourceTitle = _textBoxes["SourceTitle"].Text,
                            LiteratureTypeID = int.Parse(_textBoxes["LiteratureTypeID"].Text),
                            Publisher = _textBoxes["Publisher"].Text,
                            PublishDate = DateTime.Parse(_textBoxes["PublishDate"].Text),
                            CopiesCount = int.Parse(_textBoxes["CopiesCount"].Text)
                        };
                        db.FundReplenishments.Add(fundReplenishments);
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
