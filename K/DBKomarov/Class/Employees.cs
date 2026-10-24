using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBKomarov.Class
{
    internal class Employees
    {
        [Key]
        public int EmployeeID { get; set; }
        public string? Position { get; set; }
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public string? Patronymic { get; set; }
        public int BirthYear { get; set; }
        public int HireYear { get; set; }
        public int Experience { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Phone { get; set; }
    }
}
