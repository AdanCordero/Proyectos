using DAL.SqlServer.DataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebSite.Models.User;

namespace WebSite.Models
{
    public class LoginVerification
    {
        public bool verificated { get; set; }
        public string validationMessage { get; set; }

        public Models.User.User user { get; set; }
    }
}