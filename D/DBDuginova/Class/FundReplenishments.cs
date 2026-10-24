using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBDuginova.Class
{
    internal class FundReplenishments
    {
        [Key]
        public int ReplenishmentID { get; set; }
        public int FundID { get; set; }
        public int EmployeeID { get; set; }
        public DateTime ReplenishmentDate { get; set; }
        public string? SourceTitle { get; set; }
        public int LiteratureTypeID { get; set; }
        public string? Publisher { get; set; }
        public DateTime PublishDate { get; set; }
        public int CopiesCount { get; set; }
    }
}
