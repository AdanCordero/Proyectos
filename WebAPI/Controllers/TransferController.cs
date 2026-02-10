using DAL.SqlServer.DataBase;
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
using WebAPI.Models.Transfer;

namespace WebAPI.Controllers
{
    public class TransferController : ApiController
    {
        // GET: Transfer
        public HttpResponseMessage Post([FromBody] List<DTO_Transfer> transfers)
        {
            try
            {
                using (EntityDataContext db = new EntityDataContext())
                {
                    foreach (DTO_Transfer transfer in transfers)
                    {
                        Transfers newTransfer = new Transfers();

                        newTransfer.TransferName = transfer.TransferName;
                        newTransfer.PreviousLocation = transfer.PreviousLocation;
                        newTransfer.NewLocation = transfer.NewLocation;
                        newTransfer.SystemCreationDate = transfer.TransferDate;

                        db.Transfers.Add(newTransfer);
                        db.SaveChanges();

                        foreach (DTO_TransferDetail detail in transfer.detail)
                        {
                            UniqueCodes uc = db.UniqueCodes.Where(w => w.ID == detail.UniqueCode_ID).FirstOrDefault();

                            if (uc != null)
                            {
                                uc.CurrentLocation = newTransfer.NewLocation;
                                uc.LastUpdateDate = newTransfer.SystemCreationDate;
                            }

                            TransferDetails newDetail = new TransferDetails();

                            newDetail.Transfer_ID = newTransfer.ID;
                            newDetail.UniqueCode_ID = detail.UniqueCode_ID;

                            db.TransferDetails.Add(newDetail);

                            Logs log = new Logs();

                            log.EPC = detail.EPC;
                            log.ReaderName = transfer.BuildVersion + " - " + transfer.ReaderName;
                            log.InventoryName = "TRANSFERENCIA";
                            log.Location = transfer.PreviousLocation;
                            log.SystemCreationDate = transfer.TransferDate;
                            log.IsEnable = true;

                            db.Logs.Add(log);
                            db.SaveChanges();
                        }
                    }
                }

                string message = "Transferencias recibidas: " + transfers.Count();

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