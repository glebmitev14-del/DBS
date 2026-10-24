using DBDuginova.Class;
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
    /// Логика взаимодействия для DeleteWindows.xaml
    /// </summary>
    public partial class DeleteWindows : Window
    {
        private Tables _currentTable;

        public DeleteWindows(Tables tables)
        {
            InitializeComponent();
            _currentTable = tables;

            
            TxtInfo.Text = $"Удаление из таблицы: {_currentTable}";
            Title = $"Удаление записи ({_currentTable})";
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TxtDeleteID.Text, out int idToDelete))
            {
                MessageBox.Show("Пожалуйста, введите корректный числовой ID!", "Ошибка ввода");
                return;
            }

            using AppDBContex db = new AppDBContex();

            try
            {
                object entityToDelete = null;

                switch (_currentTable)
                {
                    case Tables.Libraries:
                        entityToDelete = db.Libraries.Find(idToDelete);
                        if (entityToDelete != null) db.Libraries.Remove((Libraries)entityToDelete);
                        break;

                    case Tables.LibraryFunds:
                        entityToDelete = db.LibraryFunds.Find(idToDelete);
                        if (entityToDelete != null) db.LibraryFunds.Remove((LibraryFunds)entityToDelete);
                        break;

                    case Tables.LiteratureTypes:
                        entityToDelete = db.LiteratureTypes.Find(idToDelete);
                        if (entityToDelete != null) db.LiteratureTypes.Remove((LiteratureTypes)entityToDelete);
                        break;

                    case Tables.Employees:
                        entityToDelete = db.Employees.Find(idToDelete);
                        if (entityToDelete != null) db.Employees.Remove((Employees)entityToDelete);
                        break;

                    case Tables.FundReplenishments:
                        entityToDelete = db.FundReplenishments.Find(idToDelete);
                        if (entityToDelete != null) db.FundReplenishments.Remove((FundReplenishments)entityToDelete);
                        break;
                }

                if (entityToDelete == null)
                {
                    MessageBox.Show($"Запись с ID {idToDelete} не найдена в таблице {_currentTable}.", "Ошибка удаления");
                    return;
                }

                db.SaveChanges();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось удалить запись: {ex.Message}", "Ошибка БД");
            }
        }
    }
}
