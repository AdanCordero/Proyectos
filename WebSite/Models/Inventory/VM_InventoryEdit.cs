using DAL.SqlServer.DataBase;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebSite.Models.Inventory
{
    public class VM_InventoryEdit
    {
        [Required, Display(Name = "ID")]
        public int ID { get; set; }


        [Required, Display(Name = "Nombre de inventario")]
        public string InventoryName { get; set; }


        [Required, Display(Name = "ID ubicación")]
        public int LocationID { get; set; }


        [Display(Name = "Ubicaciones")]
        public List<Locations> locationList { get; set; }
    }
}