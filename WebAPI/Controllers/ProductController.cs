using DAL.SqlServer.DataBase;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using WebAPI.Models.Product;
using Shared;

namespace WebAPI.Controllers
{
    public class ProductController : ApiController
    {
        // GET: Product
        public HttpResponseMessage Get()
        {
            try
            {
                List<DTO_Product> products = new List<DTO_Product>();

                using (EntityDataContext db = new EntityDataContext())
                {
                    products = db.Products
                        .Where(w => w.IsEnable == true)
                        .Select(s => new DTO_Product
                        {
                            ID = s.ID,
                            Name = s.Name,
                            Unit_ID = s.Unit_ID
                        }).ToList();
                }

                string json = JsonConvert.SerializeObject(products, Formatting.None);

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