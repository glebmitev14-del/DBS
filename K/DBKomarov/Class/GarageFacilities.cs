using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBKomarov.Class
{
    internal class GarageFacilities
    {
        [Key]
        public int GarageRecordID { get; set; }
        public string? GarageName { get; set; }
        public int VehicleID { get; set; }
        public string? RepairType { get; set; }
        public DateTime AdmissionDate { get; set; }
        public DateTime IssueDate { get; set; }
        public string? RepairResult { get; set; }
        public int EmployeeID { get; set; }
    }
}
