using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI.WebControls;

namespace WebSite.Models
{
    public class VM_LogBoard
    {
        public int ID { get; set; }
        public string EPC { get; set; }
        public string product { get; set; }
        public string InventoryName { get; set; }
        public string Location { get; set; }
        public string ReaderName { get; set; }
        public string ReaderHost { get; set; }
        public int? ReaderPort { get; set; }
        public string USBPort { get; set; }
        public DateTime SystemCreationDate { get; set; }
        public bool IsEnable { get; set; }
    }
}