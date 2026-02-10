using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Inventory
{
    public class Tag
    {
        public int ID { get; set; }
        public string EPC { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public bool Edited { get; set; }
    }
}