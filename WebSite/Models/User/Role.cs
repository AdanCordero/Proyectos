using DAL.SqlServer.DataBase;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;

namespace WebSite.Models.User
{
    public class Role
    {
        public int ID { get; set; }
        public string Name { get; set; }


        public List<User> Users { get; set; }

        public Role()
        {
            Users = new List<User>();
        }

        public List<Role> GetRoles()
        {
            List<Role> results = new List<Role>();

            try
            {
                using (EntityDataContext db = new EntityDataContext())
                {
                    results = db.Roles
                        .Select(s => new Role
                        {
                            ID = (int)s.ID,
                            Name = s.Name
                        }).ToList();
                }

                return results;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return results;
            }
        }
    }
}