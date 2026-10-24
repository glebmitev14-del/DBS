using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBDuginova.Class
{
    internal class Employees
    {
        [Key]
        public int EmployeeID { get; set; }
        public string? LastName { get; set; }
        public int LibraryID { get; set; }
        public string? Position { get; set; }
        public int BirthYear { get; set; }
        public int HireYear { get; set; }
        public string? Education { get; set; }
        public decimal Salary { get; set; }
    }
}
