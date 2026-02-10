using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.User
{
    public class DTO_User
    {
        public int ID { get; set; }
        public string Role { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public string Salt { get; set; }
    }
}