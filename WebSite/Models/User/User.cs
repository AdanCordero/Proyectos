using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using DAL.SqlServer.DataBase;
using Shared;

namespace WebSite.Models.User
{
    public class User
    {
        public int ID { get; set; }
        public int Role_Id { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string BusinessName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Salt { get; set; }
        public DateTime SystemCreationDate { get; set; }
        public bool IsEnable { get; set; }

        public Role Role { get; set; }


        public List<User> GetUsers()
        {
            List<User> users = new List<User>();

            try
            {
                using (EntityDataContext db = new EntityDataContext())
                {
                    users = db.Users
                        .Select(s => new User
                        {
                            ID = s.ID,
                            UserName = s.UserName,
                            Role_Id = s.Role_ID,
                            FirstName = s.FirstName,
                            LastName = s.LastName,
                            BusinessName = s.BusinessName,
                            Email = s.Email,
                            SystemCreationDate = s.SystemCreationDate,
                            IsEnable = s.IsEnable,

                            Role = new Role()
                            {
                                ID = s.Role_ID,
                                Name = s.Roles.Name
                            }

                        }).ToList();
                }

                return users;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return users;
            }
        }


        public User GetUser(int ID)
        {
            User user = new User();

            try
            {
                using (EntityDataContext db = new EntityDataContext())
                {
                    user = db.Users
                        .Where(w => w.ID == ID)
                        .Select(s => new User
                        {
                            ID = s.ID,
                            UserName = s.UserName,
                            Role_Id = s.Role_ID,
                            FirstName = s.FirstName,
                            LastName = s.LastName,
                            BusinessName = s.BusinessName,
                            Email = s.Email,
                            SystemCreationDate = s.SystemCreationDate,
                            IsEnable = s.IsEnable,

                            Role = new Role()
                            {
                                ID = s.Role_ID,
                                Name = s.Roles.Name
                            }

                        }).FirstOrDefault();
                }

                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return user;
            }
        }


        public User GetUserByName(string userName)
        {
            try
            {
                User user = new User();
                
                using (EntityDataContext db = new EntityDataContext())
                {
                    user = db.Users
                        .Where(w => w.UserName == userName)
                        .Select(s => new User
                        {
                            ID = s.ID,
                            UserName = s.UserName,
                            FirstName = s.FirstName,
                            LastName = s.LastName,
                            Email = s.Email,
                            BusinessName = s.BusinessName,
                            PasswordHash = s.PasswordHash,
                            Salt = s.Salt,
                            SystemCreationDate = s.SystemCreationDate,
                            IsEnable = s.IsEnable,

                            Role = new Role
                            {
                                ID = s.Role_ID,
                                Name = s.Roles.Name
                            }
                        }).FirstOrDefault();
                }

                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                throw ex;
            }
        }


        public bool CreateUser(User user)
        {
            try
            {
                using (EntityDataContext db = new EntityDataContext())
                {
                    db.Users.Add(new Users
                    {
                        ID = user.ID,
                        UserName = user.UserName,
                        Role_ID = user.Role_Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        BusinessName = user.BusinessName,
                        Email = user.Email,
                        PasswordHash = user.PasswordHash,
                        Salt = user.Salt,
                        SystemCreationDate = user.SystemCreationDate,
                        IsEnable = user.IsEnable
                    });

                    db.SaveChanges();
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return false;
            }
        }


        public bool UpdateUser(User user)
        {
            try
            {
                using (EntityDataContext db = new EntityDataContext())
                {
                    Users userFound = db.Users.Where(w => w.ID == user.ID).FirstOrDefault();

                    userFound.UserName = user.UserName;
                    userFound.Role_ID = user.Role_Id;
                    userFound.FirstName = user.FirstName;
                    userFound.LastName = user.LastName;
                    userFound.BusinessName = user.BusinessName;
                    userFound.Email = user.Email;
                    userFound.PasswordHash = user.PasswordHash;
                    userFound.Salt = user.Salt;
                    userFound.IsEnable = user.IsEnable;

                    db.SaveChanges();
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return false;
            }
        }
    }
}