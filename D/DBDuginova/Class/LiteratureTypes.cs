using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBDuginova.Class
{
    internal class LiteratureTypes
    {
        [Key]
        public int LiteratureTypeID { get; set; }
        public string? TypeName { get; set; }
    }
}
