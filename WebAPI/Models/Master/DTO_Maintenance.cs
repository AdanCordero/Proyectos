using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Master
{
    public class DTO_Maintenance
    {
        public int ID { get; set; }
        public string Type { get; set; }
        public string Altitude { get; set; }
        public string Temperature { get; set; }
        public string Voltage { get; set; }
        public string FlowAndPresure { get; set; }
        public string EnginePower { get; set; }
        public string TurningSpeed { get; set; }
        public string Location { get; set; }
        public DateTime MaintenanceDate { get; set; }
        
        public List<DTO_Replacement> Replacements { get; set; }
    }
}