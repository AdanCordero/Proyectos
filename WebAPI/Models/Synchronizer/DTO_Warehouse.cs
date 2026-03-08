using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Synchronizer
{
    public class DTO_Warehouse
    {
        public bool success { get; set; }
        public List<Warehouse> data { get; set; }
    }

    public class Warehouse
    {
        public string InventLocationId { get; set; }
        public string NAME { get; set; }
    }
}