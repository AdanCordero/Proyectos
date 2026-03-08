using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebSite.Models.Indicators
{
    public class VM_LocationCount
    {
        public string Location { get; set; }
        public int Count { get; set; }
    }

    public class VM_DateCount
    {
        public string Date { get; set; }
        public int Count { get; set; }
    }
}
