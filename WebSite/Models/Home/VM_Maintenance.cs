using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebSite.Models.Home
{
    public class VM_Maintenance
    {
        public string Description { get; set; }
        public string ProductModel { get; set; }
        public DateTime? NextMaintenance { get; set; }
    }
}