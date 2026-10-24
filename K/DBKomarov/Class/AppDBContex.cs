using Microsoft.EntityFrameworkCore;
using System.Data;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace DBKomarov.Class
{
    internal class AppDBContex : DbContext
    {
        public DbSet<Vehicles> Vehicles { get; set; }
        public DbSet<Routes> Routes { get; set; }
        public DbSet<Drivers> Drivers { get; set; }
        public DbSet<Employees> Employees { get; set; }
        public DbSet<GarageFacilities> GarageFacilities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vehicles>(entry => entry.ToTable(tb => tb.HasTrigger("TR_Vehicles")));
            modelBuilder.Entity<Routes>(entry => entry.ToTable(tb => tb.HasTrigger("TR_Routes")));
            modelBuilder.Entity<Drivers>(entry => entry.ToTable(tb => tb.HasTrigger("TR_Drivers")));
            modelBuilder.Entity<Employees>(entry => entry.ToTable(tb => tb.HasTrigger("TR_Employees")));
            modelBuilder.Entity<GarageFacilities>(entry => entry.ToTable(tb => tb.HasTrigger("TR_GarageFacilities")));
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string Server = string.Empty;
            string DataBase = string.Empty;
            try
            {
                string pathSql = File.ReadAllText(@".\JSON\configDB.json");
                using JsonDocument doc = JsonDocument.Parse(pathSql);

                JsonElement db = doc.RootElement.GetProperty("database");

                Server = "Server=" + db.GetProperty("server") + ";";
                DataBase = "Database=" + db.GetProperty("database") + ";";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к базе данных " + ex.Message);
            }

            optionsBuilder.UseSqlServer(Server + DataBase);
        }
    }
}