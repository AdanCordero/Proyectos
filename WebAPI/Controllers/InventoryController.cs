using Newtonsoft.Json;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using WebAPI.Models.Inventory;
using DAL.SqlServer.DataBase;
using WebAPI.Models;
using System.Data.Entity;

namespace WebAPI.Controllers
{
    public class InventoryController : ApiController
    {
        public HttpResponseMessage Post([FromBody] List<DTO_Inventory> inventories)
        {
            try
            {
                using (EntityDataContext db = new EntityDataContext())
                {
                    using (DbContextTransaction transact = db.Database.BeginTransaction())
                    {
                        try
                        {
                            foreach (DTO_Inventory inventory in inventories)
                            {
                                Inventories newInventory = new Inventories();
                                string currentLocation = db.Locations.Where(w => w.ID == inventory.Location_ID).FirstOrDefault().LocationName;

                                newInventory.InventoryName = inventory.InventoryName;
                                newInventory.Location_Id = inventory.Location_ID;
                                newInventory.SystemCreationDate = inventory.ReadDate;

                                db.Inventories.Add(newInventory);
                                db.SaveChanges();

                                foreach (Tag tag in inventory.Tags)
                                {
                                    InventoryDetails inventoryDetails = new InventoryDetails();
                                    UniqueCodes uc = db.UniqueCodes.Where(w => w.ID == tag.ID).FirstOrDefault();

                                    inventoryDetails.Inventory_Id = newInventory.ID;
                                    inventoryDetails.UniqueCode_Id = tag.ID;

                                    db.InventoryDetails.Add(inventoryDetails);

                                    if (uc != null)
                                    {
                                        uc.CurrentLocation = currentLocation;
                                        uc.LastUpdateDate = newInventory.SystemCreationDate;
                                        db.SaveChanges();
                                    }

                                    Logs log = new Logs();

                                    log.EPC = tag.EPC;
                                    log.ReaderName = inventory.BuildVersion + " - " + inventory.ReaderName;
                                    log.InventoryName = "INVENTARIO";
                                    log.Location = tag.Location;
                                    log.SystemCreationDate = inventory.ReadDate;
                                    log.IsEnable = true;

                                    db.Logs.Add(log);
                                    db.SaveChanges();
                                }
                            }

                            db.SaveChanges();
                            transact.Commit();
                        }
                        catch (Exception ex)
                        {
                            string controller = ControllerContext.ControllerDescriptor.ControllerName;
                            string method = System.Reflection.MethodBase.GetCurrentMethod().Name;
                            string locationError = controller + "|" + method;
                            Logger.LogException(locationError, ex);
                            Logger.Log(locationError, ex.Message);
                            HttpResponseMessage transactResponse = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
                            return transactResponse;
                        }
                    }
                }


                string message = "Inventarios recibidos: " + inventories.Count();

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