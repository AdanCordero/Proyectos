using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Synchronizer
{
    public class DTO_Product
    {
        public bool success { get; set; }
        public List<Product> data { get; set; }
    }

    public class Product
    {
        public string ITEMID { get; set; }
        public string NAME { get; set; }
        public string UNITID { get; set; }
    }
}