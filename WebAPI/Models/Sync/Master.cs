using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Sync
{
    public class Master
    {
        public string tagID { get; set; }
        public int Code { get; set; }
        public string Description { get; set; }
        public string Owner { get; set; }
    }
}