using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBMitev.Class
{
    internal class Literature
    {
        [Key]
        public int LiteratureID { get; set; }
        public string? Title { get; set; }
        public string? Category { get; set; }
        public string? Authors { get; set; }
        public string? Publisher { get; set; }
        public int PublicationYear { get; set; }
        public int PageCount { get; set; }
        public int ReadingHallID { get; set; }
    }
}
