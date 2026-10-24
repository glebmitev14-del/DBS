using DBKomarov.Class;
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
                    case Tables.Vehicles:
                        entityToDelete = db.Vehicles.Find(idToDelete);
                        if (entityToDelete != null) db.Vehicles.Remove((Vehicles)entityToDelete);
                        break;

                    case Tables.Routes:
                        entityToDelete = db.Routes.Find(idToDelete);
                        if (entityToDelete != null) db.Routes.Remove((Routes)entityToDelete);
                        break;

                    case Tables.Drivers:
                        entityToDelete = db.Drivers.Find(idToDelete);
                        if (entityToDelete != null) db.Drivers.Remove((Drivers)entityToDelete);
                        break;

                    case Tables.Employees:
                        entityToDelete = db.Employees.Find(idToDelete);
                        if (entityToDelete != null) db.Employees.Remove((Employees)entityToDelete);
                        break;

                    case Tables.GarageFacilities:
                        entityToDelete = db.GarageFacilities.Find(idToDelete);
                        if (entityToDelete != null) db.GarageFacilities.Remove((GarageFacilities)entityToDelete);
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
