using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBMitev.Class
{
    internal class Libraries
    {
        [Key]
        public int LibraryID {  get; set; }
        public string? Name {  get; set; }
        public string? Address {  get; set; }
        public string? City {  get; set; }
    }
}
