using DAL.SqlServer.DataBase;
using Newtonsoft.Json;
using Shared;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using WebAPI.Models;
using WebAPI.Models.Enrollment;
using WebAPI.Models.Inventory;
using WebAPI.Models.Sync;

namespace WebAPI.Controllers
{
    public class EnrollmentController : ApiController
    {
        // GET: Enrollment
        public HttpResponseMessage Post([FromBody] List<DTO_EnrolledTags> enrollmentData)
        {
            try
            {
                DateTime datetimeNow = DateTime.Now;
                int row_ID = 0;
                int enrolled_Qty = 0;

                using (EntityDataContext db = new EntityDataContext())
                {
                    using (DbContextTransaction transact = db.Database.BeginTransaction())
                    {
                        foreach (var tag in enrollmentData)
                        {
                            UniqueCodes uniqueCodes = db.UniqueCodes.Where(w => w.EPC.Equals(tag.EPC)).FirstOrDefault();

                            if (uniqueCodes == null)
                            {
                                UniqueCodes UC = new UniqueCodes();

                                UC.EPC = tag.EPC;
                                UC.FieldString01 = tag.SerialNumber;
                                UC.FieldString02 = tag.Warranty;
                                UC.FieldString03 = tag.OC;
                                UC.FieldString04 = tag.Customer;
                                UC.FieldDateTime01 = tag.DispatchDate;
                                UC.FieldDateTime02 = tag.StarUpDate;
                                UC.FieldDateTime03 = tag.ScheduledMaintenance;
                                UC.SystemCreationDate = datetimeNow;
                                UC.IsEnable = true;

                                db.UniqueCodes.Add(UC);

                                enrolled_Qty++;
                                row_ID++;
                            }
                            else
                            {
                                row_ID++;
                            }

                        }

                        db.SaveChanges();
                        transact.Commit();
                    }
                }

                string message = "Se enrolaron " + enrolled_Qty + " tags";

                string json = new JSON_Response().GetJsonArrayObjectResponse(HttpStatusCode.OK, message);

                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.OK);
                response.Content = new StringContent(json, Encoding.UTF8, "application/json");

                return response;
            }
            catch (Exception Ex)
            {
                string controller = ControllerContext.ControllerDescriptor.ControllerName;
                string method = System.Reflection.MethodBase.GetCurrentMethod().Name;
                string locationError = controller + "|" + method;
                Logger.LogException(locationError, Ex);
                Logger.Log(locationError, Ex.Message);
                return Request.CreateResponse(HttpStatusCode.InternalServerError, Ex.Message);
            }
        }
    }
}