using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebSite.Models.File
{
    public class XLSX_ProductTemplate
    {
        [Display(Name = "Part Number")]
        public string PartNumber { get; set; }

        [Display(Name = "ID Proveedor")]
        public int SupplierID { get; set; }

        [Display(Name = "ID Categoría")]
        public int CategoryID { get; set; }

        [Display(Name = "Material")]
        public string Material { get; set; }

        [Display(Name = "Descripción")]
        public string Description { get; set; }

        [Display(Name = "Modelo")]
        public string ProductModel { get; set; }
    }
}