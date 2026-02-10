using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebSite.Models
{
    public class Field
    {
        public string Id { get; set; } //Id ej: FieldString1
        public string Name { get; set; } 
        public string Type { get; set; } 
        public bool IsRequired { get; set; } 
        public bool IsEnabled { get; set; } 
        public bool IsVisibleOnGrid { get; set; } 
    }
}
