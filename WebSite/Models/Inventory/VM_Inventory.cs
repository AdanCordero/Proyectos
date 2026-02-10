using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebSite.Models.Inventory
{
    public class VM_Inventory
    {
        [Required, Display(Name = "ID")]
        public int ID { get; set; }

        [Required, Display(Name = "Nombre de inventario")]
        public string InventoryName { get; set; }

        [Required, Display(Name = "ID ubicación")]
        public int LocationID { get; set; }

        [Display(Name = "Ubicación")]
        public string LocationName { get; set; }

        [Display(Name = "Total de lecturas")]
        public int ReadQty { get; set; }

        [Display(Name = "Fecha de inventario")]
        public DateTime SystemCreationDate { get; set; }

    }
}