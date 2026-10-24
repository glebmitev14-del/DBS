using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBMitev.Class
{
    internal class Readers
    {
        [Key]
        public int ReaderID { get; set; }
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public string? Patronymic { get; set; }
        public string? Category { get; set; }
        public string? WorkplaceOrStudy { get; set; }
        public int Age { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}
