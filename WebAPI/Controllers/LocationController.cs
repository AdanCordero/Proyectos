using DAL.SqlServer.DataBase;
using Newtonsoft.Json;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using WebAPI.Models.Sync;
using WebAPI.Models.Location;
using System.Diagnostics.Metrics;

namespace WebAPI.Controllers
{
    public class LocationController : ApiController
    {
        // GET: Location
        public HttpResponseMessage Get()
        {
            try
            {
                List<DTO_Location> locations = new List<DTO_Location>();

                using (EntityDataContext db = new EntityDataContext())
                {
                    locations = db.Locations.Select(s => new DTO_Location
                    {
                        ID = s.ID,
                        Name = s.LocationName
                    }).ToList();
                }

                string json = JsonConvert.SerializeObject(locations, Formatting.Indented);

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