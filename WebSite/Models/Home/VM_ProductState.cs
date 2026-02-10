using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebSite.Models.Home
{
    public class VM_ProductState
    {
        public string Description { get; set; }
        public string ProductModel { get; set; }
        public string State { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public string Warranty { get; set; }
        public string Location { get; set; }
        public string Owner { get; set; }
    }
}