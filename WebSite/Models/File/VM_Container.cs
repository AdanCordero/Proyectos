using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebSite.Models.File
{
    public class VM_Container
    {
        public string tagID { get; set; }
        public string Product_ID { get; set; }
        public string Description { get; set; }
        public string SubFamily { get; set; }
        public decimal? Stock { get; set; }
    }
}