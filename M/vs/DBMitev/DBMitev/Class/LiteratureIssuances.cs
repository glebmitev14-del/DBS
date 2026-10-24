using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBMitev.Class
{
    internal class LiteratureIssuances
    {
        [Key]
        public int IssuanceID  { get; set; }
        public int ReaderID { get; set; }
        public int LiteratureID { get; set; }
        public DateTime IssueDate { get; set; }
        public string? IssuePeriod { get; set; }
        public string? IssuanceType { get; set; }
        public bool HasDeposit { get; set; }
    }
}
