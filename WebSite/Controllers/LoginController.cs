//using BLL.SqlServer;
//using BLL.Oracle;
//using DAL.Oracle.DataBase;
//using Entities;
using DAL.SqlServer.DataBase;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.UI.WebControls;
using WebSite.Helpers;
using WebSite.Models;
using WebSite.Models.User;

namespace WebSite.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(LoginModel model, string returnUrl)
        {
            try
            {
                returnUrl = "Index";

                if (!ModelState.IsValid)
                {
                    return View();
                }

                LoginVerification loginVerification = UserVerification(model);

                if (loginVerification.verificated)
                {
                    model = GetUserRole(model);
                    
                    bool response = SetFormAuth(model);
                    
                    if (response)
                    {
                        return RedirectToAction(returnUrl, "Home");
                    }
                    else
                    {
                        return View();
                    }
                }
                else
                {
                    return View();
                }


                // Login de prueba

                //if (model.UserName == "admin" && model.password == "1234")
                //{
                //    FormsAuthentication.SetAuthCookie(model.UserName, false);
                //    return RedirectToAction(returnUrl, "Home");
                //}
                //else
                //{
                //    return View();
                //}
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return RedirectToAction("Index", "Error", new { ex.Message });
            }
        }

        private bool SetFormAuth(LoginModel model)
        {
            try
            {
                // Create user identity
                var identity = new GenericIdentity(model.UserName, "Forms");
                List<string> roles = new List<string>() { model.Role };
                var principal = new GenericPrincipal(identity, roles.ToArray());

                HttpContext.User = principal;
                var a = HttpContext.User.Identity;

                // Create the authentication ticket
                FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                    1,                              // Ticket version
                    model.UserName,                 // UserName
                    DateTime.Now,                   // Emission datetime
                    DateTime.Now.AddMinutes(30),    // Expiration datetime
                    false,                          // persistent or not
                    String.Join(",", model.Role)    // additional ticket data (User roles)
                );

                string encryptedTicket = FormsAuthentication.Encrypt(ticket);

                // Create the authentication cookie
                HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
                Response.Cookies.Add(cookie);

                //FormsAuthentication.SetAuthCookie(model.UserName, false);
                
                return true;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Logger.Log(System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message);
                return false;
            }
        }


        [HttpGet]
        public ActionResult LogOut()
        {
            try
            {
                FormsAuthentication.SignOut();
                return RedirectToAction("Login", "Login");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return RedirectToAction("Index", "Error", new { ex.Message });
            }
        }




        private LoginVerification UserVerification(LoginModel model)
        {
            LoginVerification login = new LoginVerification();
            
            try
            {
                User user = new User();
                user = new User().GetUserByName(model.UserName);

                if (user != null)
                {
                    if (user.IsEnable == true)
                    {
                        string inputHashPass = new SecurityHelper().HashPassword($"{model.password}{user.Salt}");

                        if (user.PasswordHash == inputHashPass)
                        {
                            login.verificated = true;
                            login.validationMessage = "Usuario verificado.";

                            return login;
                        }
                        else
                        {
                            login.verificated = false;
                            login.validationMessage = "El usuario o la contraseña son incorrectos.";

                            return login;
                        }
                    }
                    else
                    {
                        login.verificated = false;
                        login.validationMessage = "El usuario se encuentra deshabilitado";

                        return login;
                    }
                }
                else
                {
                    login.verificated = false;
                    login.validationMessage = "El usuario no existe.";

                    return login;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                login.verificated = false;
                login.validationMessage = ex.Message;
                
                return login;
            }
        }

        private LoginModel GetUserRole(LoginModel model)
        {
            try
            {
                model.Role = new User().GetUserByName(model.UserName).Role.Name;

                return model;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Logger.Log(System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message);
                throw ex;
            }
        }
    }
}