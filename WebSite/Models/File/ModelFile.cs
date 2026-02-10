using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebSite.Models.File
{
    public class ModelFile
    {
        //Product
        public string PartNumber { get; set; }
        public int Supplier_ID { get; set; }
        public int ProductCategory_ID { get; set; }
        public string Material { get; set; }
        public string Description { get; set; }
        public string Model { get; set; }
    }
}