using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBKomarov.Class
{
    internal class Vehicles
    {
        [Key]
        public int VehicleID { get; set; }
        public string? VehicleName { get; set; }
        public int OperatingHours { get; set; }
        public int Mileage { get; set; }
        public int RepairsCount { get; set; }
        public string? Characteristics { get; set; }
    }
}
