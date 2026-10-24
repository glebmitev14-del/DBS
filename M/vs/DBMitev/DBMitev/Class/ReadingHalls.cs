using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBMitev.Class
{
    internal class ReadingHalls
    {
        [Key]
        public int ReadingHallID { get; set; }
        public string? Name { get; set; }
        public int LibraryID { get; set; }
        public int LiteratureUnitsCount { get; set; }
        public int SeatsCount { get; set; }
        public string? WorkingHours { get; set; }
        public int Floor { get; set; }
        public int EmployeesCount { get; set; }
    }
}
