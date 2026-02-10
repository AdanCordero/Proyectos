using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebSite.Models
{
    public class VM_WhereResult
    {
        public int ID { get; set; }
        public string EPC { get; set; }
        public string Product_Name { get; set; }
        public string ReaderName { get; set; }
        public string Antenna { get; set; }
        public DateTime SystemCreationDate { get; set; }

    }
}