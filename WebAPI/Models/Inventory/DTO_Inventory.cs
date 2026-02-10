using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Inventory
{
    public class DTO_Inventory
    {
        public string InventoryName { get; set; }
        public string ReaderName { get; set; }
        public string BuildVersion { get; set; }
        public string Location_ID { get; set; }
        public DateTime ReadDate { get; set; }
        public List<Tag> Tags { get; set; }
    }
}