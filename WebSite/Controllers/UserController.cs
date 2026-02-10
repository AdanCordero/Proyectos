using DAL.SqlServer.DataBase;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Owin.Security.Provider;
using Shared;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using WebSite.Helpers;
using WebSite.Models;
using WebSite.Models.User;

namespace WebSite.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        [Authorize(Roles = "Admin")]
        public ActionResult Index()
        {
            return View();
        }




        [Authorize(Roles = "Admin")]
        public JsonResult GetUsers()
        {
            try
            {
                List<VM_UserGrid> results = new User().GetUsers().Select(s => new VM_UserGrid
                {
                    ID = s.ID,
                    UserName = s.UserName,
                    RolID = s.Role_Id,
                    RolName = s.Role.Name,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    BusinessName = s.BusinessName,
                    Email = s.Email,
                    
                    SystemCreationDate = s.SystemCreationDate.ToString(),
                    IsEnable = s.IsEnable
                }).ToList();

                return Json(new { data = results }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }


        [Authorize(Roles = "Admin")]
        public JsonResult GetUser(int ID)
        {
            try
            {
                User user = new User().GetUser(ID);

                return Json(user, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }


        [Authorize(Roles = "Admin")]
        public JsonResult GetRoles()
        {
            try
            {
                List<Role> roles = new Role().GetRoles();

                return Json(new { data = roles }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }







        [Authorize(Roles = "Admin")]
        [Cooldown(CooldownSeconds = 30)]
        public JsonResult CreateUser(string UserName, int RoleID, string FirstName, string LastName, string email, string Password, bool IsEnable, string PhoneNumber)
        {
            try
            {
                if (!string.IsNullOrEmpty(PhoneNumber))
                {
                    // Si entra aquí es posible que sea un bot
                    return Json(false, JsonRequestBehavior.AllowGet);
                }

                if (!ValidateUserStrings(UserName, FirstName, LastName, email, Password))
                {
                    return Json(false, JsonRequestBehavior.AllowGet);
                }

                User user = GenerateNewUser(UserName, RoleID, FirstName, LastName, "BusinessName", email, Password, IsEnable);

                bool response = new User().CreateUser(user);

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        [Authorize(Roles = "Admin")]
        public JsonResult UpdateUser(int id, string userName, int roleID, string firstName, string lastName, string customer, string email, string password, bool isEnable)
        {
            try
            {
                User updatedUser = GenerateUpdatedUser(id, userName, roleID, firstName, lastName, customer, email, password, isEnable);

                bool response = new User().UpdateUser(updatedUser);

                return Json(response, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }




        private User GenerateNewUser(string UserName, int RoleID, string FirstName, string LastName, string customer, string email, string Password, bool IsEnable)
        {
            User user = new User();

            try
            {
                string salt = new SecurityHelper().CreateSalt($"{"Demarka"}{DateTime.Now}");
                string hashedPassword = new SecurityHelper().HashPassword($"{Password}{salt}");
                
                user.UserName = UserName;
                user.Role_Id = RoleID;
                user.FirstName = FirstName;
                user.LastName = LastName;
                user.BusinessName = customer;
                user.Email = email;
                user.PasswordHash = hashedPassword;
                user.Salt = salt;
                user.SystemCreationDate = DateTime.Now;
                user.IsEnable = IsEnable;

                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return user;
            }
        }



        private User GenerateUpdatedUser(int id, string userName, int roleID, string firstName, string lastName, string customer, string email, string password, bool isEnable)
        {
            User user = new User();

            try
            {
                string salt = new SecurityHelper().CreateSalt($"{"Demarka"}{DateTime.Now}");
                string hashedPassword = new SecurityHelper().HashPassword($"{password}{salt}");

                user.ID = id;
                user.UserName = userName;
                user.Role_Id = roleID;
                user.FirstName = firstName;
                user.LastName = lastName;
                user.BusinessName = customer;
                user.Email = email;
                user.PasswordHash = hashedPassword;
                user.Salt = salt;
                user.IsEnable = isEnable;

                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return user;
            }
        }


        private bool ValidateSpecialCharacters(string text)
        {
            return Regex.IsMatch(text, @"^[a-zA-Z0-9]+$");
        }

        private bool ValidateEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private bool ValidateUserStrings(string UserName, string FirstName, string LastName, string email, string Password)
        {
            if (!string.IsNullOrEmpty(email))
            {
                if (!ValidateEmail(email))
                {
                    return false;
                }
            }

            if (!ValidateSpecialCharacters(UserName))
            {
                return false;
            }
            else if (!ValidateSpecialCharacters(FirstName))
            {
                return false;
            }
            else if (!ValidateSpecialCharacters(LastName))
            {
                return false;
            }
            else if (!ValidateSpecialCharacters(Password))
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}