using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBDuginova.Class
{
    internal class LibraryFunds
    {
        [Key]
        public int FundID { get; set; }
        public string? FundName { get; set; }
        public int LibraryID { get; set; }
        public int BooksCount { get; set; }
        public int MagazinesCount { get; set; }
        public int NewspapersCount { get; set; }
        public int CollectionsCount { get; set; }
        public int DissertationsCount { get; set; }
        public int AbstractsCount { get; set; }
    }
}
