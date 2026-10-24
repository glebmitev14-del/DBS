using DBMitev.Class;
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

                    case Tables.Literature:
                        entityToDelete = db.Literature.Find(idToDelete);
                        if (entityToDelete != null) db.Literature.Remove((Literature)entityToDelete);
                        break;

                    case Tables.LiteratureIssuances:
                        entityToDelete = db.LiteratureIssuances.Find(idToDelete);
                        if (entityToDelete != null) db.LiteratureIssuances.Remove((LiteratureIssuances)entityToDelete);
                        break;

                    case Tables.Readers:
                        entityToDelete = db.Readers.Find(idToDelete);
                        if (entityToDelete != null) db.Readers.Remove((Readers)entityToDelete);
                        break;

                    case Tables.ReadingHalls:
                        entityToDelete = db.ReadingHalls.Find(idToDelete);
                        if (entityToDelete != null) db.ReadingHalls.Remove((ReadingHalls)entityToDelete);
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
