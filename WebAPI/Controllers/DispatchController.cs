using DAL.SqlServer.DataBase;
using Microsoft.Ajax.Utilities;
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
using WebAPI.Models;
using WebAPI.Models.Dispatch;

namespace WebAPI.Controllers
{
    public class DispatchController : ApiController
    {
        // GET: Dispatch
        public HttpResponseMessage Post([FromBody] List<DTO_Dispatch> dispatches)
        {
            try
            {
                using (EntityDataContext db = new EntityDataContext())
                {
                    foreach (DTO_Dispatch dispatch in dispatches)
                    {
                        Dispatches newDispatch = new Dispatches();

                        newDispatch.DispatchName = dispatch.DispatchName;
                        newDispatch.SystemCreationDate = dispatch.DispatchDate;
                        newDispatch.IsEnable = true;

                        db.Dispatches.Add(newDispatch);
                        db.SaveChanges();

                        foreach (DTO_DispatchDetail detail in dispatch.Detail)
                        {
                            UniqueCodes uc = db.UniqueCodes.Where(w => w.ID == detail.UniqueCode_ID).FirstOrDefault();

                            if (uc != null)
                            {
                                uc.CurrentLocation = "DESPACHADO";
                                uc.LastUpdateDate = newDispatch.SystemCreationDate;
                                uc.IsEnable = false;
                            }

                            DispatchDetails newDetail = new DispatchDetails();

                            newDetail.Dispatch_ID = newDispatch.ID;
                            newDetail.UniqueCode_ID = detail.UniqueCode_ID;

                            db.DispatchDetails.Add(newDetail);

                            Logs log = new Logs();

                            log.EPC = detail.EPC;
                            log.ReaderName = dispatch.BuildVersion + " - " + dispatch.ReaderName;
                            log.InventoryName = "DESPACHO";
                            log.Location = dispatch.Location;
                            log.SystemCreationDate = dispatch.DispatchDate;
                            log.IsEnable = true;

                            db.Logs.Add(log);
                            db.SaveChanges();
                        }
                    }
                }

                string message = "Despachos recibidos: " + dispatches.Count();

                string json = new JSON_Response().GetJsonArrayObjectResponse(HttpStatusCode.OK, message);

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