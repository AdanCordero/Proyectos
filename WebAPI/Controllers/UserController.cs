using DAL.SqlServer.DataBase;
using Newtonsoft.Json;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using WebAPI.Models.Sync;
using WebAPI.Models.User;

namespace WebAPI.Controllers
{
    public class UserController : ApiController
    {
        // GET: User
        public HttpResponseMessage Get()
        {
            try
            {
                List<DTO_User> users = new List<DTO_User>();

                using (EntityDataContext db = new EntityDataContext())
                {
                    users = db.Users
                        .Where(w => w.IsEnable == true)
                        .Select(s => new DTO_User
                        {
                            ID = s.ID,
                            Role = s.Roles.Name,
                            UserName = s.UserName,
                            PasswordHash = s.PasswordHash,
                            Salt = s.Salt
                        }).ToList();
                }

                string json = JsonConvert.SerializeObject(users, Formatting.Indented);

                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.OK);
                response.Content = new StringContent(json, Encoding.UTF8, "application/json");

                return response;
            }
            catch (Exception ex)
            {
                string controller = ControllerContext.ControllerDescriptor.ControllerName;
                string method = System.Reflection.MethodBase.GetCurrentMethod().Name;
                string locationError = controller + "|" + method;
                Logger.LogException(locationError, ex);
                Logger.Log(locationError, ex.Message);
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
                return response;
            }
        }
    }
}