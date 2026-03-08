using DAL.SqlServer.DataBase;
using Microsoft.Ajax.Utilities;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using WebSite.Helpers;
using WebSite.Models;
using WebSite.Models.User;
using WebSite.Models.Login;

namespace WebSite.Controllers
{
    public class AccountController : Controller
    {

        
        private IAuthenticationManager _authenticationManager => HttpContext.GetOwinContext().Authentication;


        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel model, string returnUrl)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View();
                }

                LoginVerification loginVerification = UserVerification(model);

                Console.WriteLine($"=== DEBUG LOGIN ===");
                Console.WriteLine($"Usuario ingresado: '{model.UserName}'");
                Console.WriteLine($"Contraseña ingresada: '{model.password}'");
                Console.WriteLine($"Verificado: {loginVerification.verificated}");
                Console.WriteLine($"Mensaje: {loginVerification.validationMessage}");
                Console.WriteLine($"===================");

                if (loginVerification.verificated)
                {



                    User user = loginVerification.user;

                    var identity = new ClaimsIdentity(DefaultAuthenticationTypes.ApplicationCookie);

                    identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.ID.ToString()));
                    identity.AddClaim(new Claim(ClaimTypes.Name, user.UserName));
                    identity.AddClaim(new Claim(ClaimTypes.Role, user.Role.Name));
                    identity.AddClaim(new Claim(ClaimTypes.GivenName, user.FirstName + " " + user.LastName));
                    identity.AddClaim(new Claim("http://schemas.microsoft.com/accesscontrolservice/2010/07/claims/identityprovider", "LocalProvider"));

                    AuthenticationProperties authProperties = new AuthenticationProperties
                    {
                        IsPersistent = false,
                        IssuedUtc = DateTime.UtcNow,
                        ExpiresUtc = DateTime.UtcNow.AddHours(1),
                        AllowRefresh = true,
                        RedirectUri = "Account/Login"
                    };

                    var context = HttpContext.GetOwinContext();
                    var authManager = context.Authentication;

                    authManager.SignIn(authProperties, identity);

                    if (Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    Flash("Usuario o contraseña incorrectos");
                    return View();
                }


                #region Bypass Login

                //if (model.UserName == "admin" && model.password == "1234")
                //{
                //    FormsAuthentication.SetAuthCookie(model.UserName, false);
                //    return RedirectToAction(returnUrl, "Home");
                //}
                //else
                //{
                //    return View();
                //}

                #endregion
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Flash(ex.Message, ex.InnerException.Message);
                return View();
            }
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        public ClaimsIdentity GenerateClaimsIdentity(User user)
        {
            var identity = new ClaimsIdentity(DefaultAuthenticationTypes.ApplicationCookie);

            // Agregar claims
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.ID.ToString()));
            identity.AddClaim(new Claim(ClaimTypes.Name, user.UserName));

            return identity;
        }

        protected void Flash(string message, string debug = null)
        {
            var alerts = TempData.ContainsKey(LoginAlert.AlertKey) ?
                (List<LoginAlert>)TempData[LoginAlert.AlertKey] :
                new List<LoginAlert>();

            alerts.Add(new LoginAlert
            {
                Message = message,
                Debug = debug
            });

            TempData[LoginAlert.AlertKey] = alerts;
        }




        [HttpGet]
        public ActionResult LogOut()
        {
            try
            {
                var context = HttpContext.GetOwinContext();
                var authManager = context.Authentication;

                authManager.SignOut();


                _authenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
                //FormsAuthentication.SignOut();
                return RedirectToAction("Login", "Account");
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
                            login.user = user;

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