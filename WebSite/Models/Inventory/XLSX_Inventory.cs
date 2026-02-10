using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebSite.Models.Inventory
{
    public class XLSX_Inventory
    {
        [Display(Name = "ID")]
        public int ID { get; set; }

        [Display(Name = "Nombre de inventario")]
        public string InventoryName { get; set; }

        [Display(Name = "Ubicación")]
        public string LocationName { get; set; }

        [Display(Name = "Total de lecturas")]
        public int ReadQty { get; set; }

        [Display(Name = "Fecha de inventario")]
        public DateTime SystemCreationDate { get; set; }
    }
}