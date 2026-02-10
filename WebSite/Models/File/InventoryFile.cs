using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebSite.Models.File
{
    public class InventoryFile
    {
        public string TagID { get; set; }
        
        public string PrendaID { get; set; }
        public string State { get; set; }
        
        public string InventoryName { get; set; }
        public string Location { get; set; }
        public DateTime? ReadTime { get; set; }
    }
}