using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebSite.Models
{
    public class VM_UserGrid
    {
        public int ID { get; set; }
        public string UserName { get; set; }
        public int RolID { get; set; }
        public string RolName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string BusinessName { get; set; }
        public string Email { get; set; }
        public string SystemCreationDate { get; set; }
        public bool IsEnable { get; set; }
    }
}