using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBKomarov.Class
{
    internal class Routes
    {
        [Key]
        public int RouteID { get; set; }
        public string? RouteName { get; set; }
        public int VehicleID { get; set; }
        public int DriverID { get; set; }
        public string? WorkSchedule { get; set; }
    }
}
