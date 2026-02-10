//using DAL.Oracle.DataBase;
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
using WebAPI.Models.Master;

namespace WebAPI.Controllers
{
    public class MasterController : ApiController
    {
        // GET: Master
        public HttpResponseMessage Get()
        {
            try
            {
                List<DTO_EPC> master = new List<DTO_EPC>();

                using (EntityDataContext db = new EntityDataContext())
                {
                    master = db.UniqueCodes
                        .Where(w => w.IsEnable == true)
                        .Select(s => new DTO_EPC
                        {
                            ID = s.ID,
                            EPC = s.EPC,
                            Product_ID = s.Product_ID,
                            ProductName = s.Products.Name,

                            #region Default Fields
                            //FieldString01 = s.FieldString01,
                            //FieldString02 = s.FieldString02,
                            //FieldString03 = s.FieldString03,
                            //FieldString04 = s.FieldString04,
                            //FieldString05 = s.FieldString05,
                            //FieldString06 = s.FieldString06,
                            //FieldString07 = s.FieldString07,
                            //FieldString08 = s.FieldString08,
                            //FieldString09 = s.FieldString09,
                            //FieldString10 = s.FieldString10,
                            //FieldString11 = s.FieldString11,
                            //FieldString12 = s.FieldString12,
                            //FieldString13 = s.FieldString13,
                            //FieldString14 = s.FieldString14,
                            //FieldString15 = s.FieldString15,
                            //FieldString16 = s.FieldString16,
                            //FieldString17 = s.FieldString17,
                            //FieldString18 = s.FieldString18,
                            //FieldString19 = s.FieldString19,
                            //FieldString20 = s.FieldString20,

                            //FieldInt01 = s.FieldInt01,
                            //FieldInt02 = s.FieldInt02,
                            //FieldInt03 = s.FieldInt03,
                            //FieldInt04 = s.FieldInt04,
                            //FieldInt05 = s.FieldInt05,

                            //FieldDecimal01 = s.FieldDecimal01,
                            //FieldDecimal02 = s.FieldDecimal02,
                            //FieldDecimal03 = s.FieldDecimal03,
                            //FieldDecimal04 = s.FieldDecimal04,
                            //FieldDecimal05 = s.FieldDecimal05,

                            //FieldDateTime01 = s.FieldDateTime01,
                            //FieldDateTime02 = s.FieldDateTime02,
                            //FieldDateTime03 = s.FieldDateTime03,
                            //FieldDateTime04 = s.FieldDateTime04,
                            //FieldDateTime05 = s.FieldDateTime05,

                            //FieldBool01 = s.FieldBool01,
                            //FieldBool02 = s.FieldBool02,
                            //FieldBool03 = s.FieldBool03,
                            //FieldBool04 = s.FieldBool04,
                            //FieldBool05 = s.FieldBool05,
                            #endregion

                            CurrentLocation = s.CurrentLocation,
                            SystemCreationDate = s.SystemCreationDate,
                        }).ToList();
                }

                string json = JsonConvert.SerializeObject(master, Formatting.None);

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