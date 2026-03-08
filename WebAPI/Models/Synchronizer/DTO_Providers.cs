using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Synchronizer
{
    public class DTO_Providers
    {
        public bool success { get; set; }
        public List<Provider> data { get; set; }
    }

    public class Provider
    {
        public string Empresa { get; set; }
        public string AccountNum { get; set; }
        public string Name { get; set; }
        public string OrgNumber { get; set; }
    }
}