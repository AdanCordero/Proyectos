using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebSite.Models.Login
{
    public class LoginAlert
    {
        public const string AlertKey = "TempDataAlerts";
        public string Message { get; set; }
        public string Debug { get; set; }
    }
}