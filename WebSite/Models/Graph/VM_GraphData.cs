using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebSite.Models
{
    public class VM_GraphData
    {
        public VM_GraphData()
        {
            Data = new List<int>();
            Labels = new List<string>();
        }

        public  List<int> Data { get; set; }
        public List<string> Labels { get; set; }
    }
}