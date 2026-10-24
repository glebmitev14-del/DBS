using Microsoft.EntityFrameworkCore;
using System.Data;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace DBMitev.Class
{
    internal class AppDBContex:DbContext
    {

        public DbSet<Libraries> Libraries { get; set; }
        public DbSet<Literature> Literature { get; set; }
        public DbSet<LiteratureIssuances> LiteratureIssuances { get; set; }
        public DbSet<Readers> Readers { get; set; }
        public DbSet<ReadingHalls> ReadingHalls { get; set; }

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
