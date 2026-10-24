using Microsoft.EntityFrameworkCore;
using System.Data;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace DBDuginova.Class
{
    internal class AppDBContex : DbContext
    {
        public DbSet<Libraries> Libraries { get; set; }
        public DbSet<LibraryFunds> LibraryFunds { get; set; }
        public DbSet<LiteratureTypes> LiteratureTypes { get; set; }
        public DbSet<Employees> Employees { get; set; }
        public DbSet<FundReplenishments> FundReplenishments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Libraries>(entry => entry.ToTable(tb => tb.HasTrigger("TR_Libraries")));
            modelBuilder.Entity<LibraryFunds>(entry => entry.ToTable(tb => tb.HasTrigger("TR_LibraryFunds")));
            modelBuilder.Entity<LiteratureTypes>(entry => entry.ToTable(tb => tb.HasTrigger("TR_LiteratureTypes")));
            modelBuilder.Entity<Employees>(entry => entry.ToTable(tb => tb.HasTrigger("TR_Employees")));
            modelBuilder.Entity<FundReplenishments>(entry => entry.ToTable(tb => tb.HasTrigger("TR_FundReplenishments")));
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