using DAL.SqlServer.DataBase;
using WebSite.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using System.Security.Claims;
using System.Web;
using WebSite.Helpers;


namespace WebSite.Controllers
{
    [Authorize]
    public class LogController : Controller
    {
        public static bool autoRefreshEnable = false;


        // GET: Log
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Index()
        {
            try
            {
                //Response.AddHeader("Refresh", "7");

                EntityDataContext Context = new EntityDataContext();

                return await Task.Run(() => View(GetLogs(Context)));
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        private IQueryable<VM_LogIndex> GetLogs(EntityDataContext db)
        {
            try
            {
                IQueryable<VM_LogIndex> Result = db.Logs.Select(p => new VM_LogIndex
                {
                    Log_Id = (int) p.ID,
                    Log_EPC = p.EPC,
                    Log_ReaderName = p.ReaderName,
                    Log_ReaderHost = p.ReaderHost,
                    Log_ReaderPort = (int) p.ReaderPort,
                    Log_ReaderAntenna = p.ReaderAntenna,
                    Log_InventoryName = p.InventoryName,
                    RSSI = (int) p.RSSI,
                    Sense = p.Sense,
                    Location = p.Location,
                    Log_Date = p.SystemCreationDate
                }).OrderByDescending(p => p.Log_Id);

                return Result;
            }
            catch (Exception ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
                return null;
            }
        }


        public IQueryable<VM_ProductLog> GetProductLog(bool withTop100, EntityDataContext db)
        {
            IQueryable<VM_ProductLog> results;
            try
            {
                if (User.IsInRole("Admin"))
                {
                    if (withTop100)
                    {
                        results = db.Logs.Join(db.UniqueCodes, p => p.EPC, p => p.EPC, (Logs, UCodes) => new { Logs, UCodes })
                                    .OrderByDescending(o => o.Logs.ID)
                                    .Take(100)
                                    .Select(s => new VM_ProductLog
                                    {
                                        Log_Id = (int)s.Logs.ID,
                                        Log_EPC = s.Logs.EPC,

                                        Sense = s.Logs.Sense,
                                        Location = s.Logs.Location,
                                        Log_Date = s.Logs.SystemCreationDate,

                                        FieldString01 = s.UCodes.FieldString01,
                                        FieldString02 = s.UCodes.FieldString02,
                                        FieldString03 = s.UCodes.FieldString03,
                                        FieldString04 = s.UCodes.FieldString04,
                                        FieldString05 = s.UCodes.FieldString05,
                                        FieldString06 = s.UCodes.FieldString06,
                                        FieldString07 = s.UCodes.FieldString07,
                                        FieldString08 = s.UCodes.FieldString08,
                                        FieldString09 = s.UCodes.FieldString09,
                                        FieldString10 = s.UCodes.FieldString10,
                                        FieldString11 = s.UCodes.FieldString11,
                                        FieldString12 = s.UCodes.FieldString12,
                                        FieldString13 = s.UCodes.FieldString13,
                                        FieldString14 = s.UCodes.FieldString14,
                                        FieldString15 = s.UCodes.FieldString15
                                    });
                    }
                    else
                    {
                        results = db.Logs.Join(db.UniqueCodes, p => p.EPC, p => p.EPC, (Logs, UCodes) => new { Logs, UCodes })
                                    .OrderByDescending(o => o.Logs.ID)
                                    .Select(p => new VM_ProductLog
                                    {
                                        Log_Id = (int)p.Logs.ID,
                                        Log_EPC = p.Logs.EPC,
                                        Log_ReaderName = p.Logs.ReaderName,
                                        Log_ReaderAntenna = p.Logs.ReaderAntenna,
                                        Log_InventoryName = p.Logs.InventoryName,
                                        RSSI = (int)p.Logs.RSSI,
                                        Sense = p.Logs.Sense,
                                        Location = p.Logs.Location,
                                        Log_Date = p.Logs.SystemCreationDate,

                                        FieldString01 = p.UCodes.FieldString01,
                                        FieldString02 = p.UCodes.FieldString02,
                                        FieldString03 = p.UCodes.FieldString03,
                                        FieldString04 = p.UCodes.FieldString04,
                                        FieldString05 = p.UCodes.FieldString05,
                                        FieldString06 = p.UCodes.FieldString06,
                                        FieldString07 = p.UCodes.FieldString07,
                                        FieldString08 = p.UCodes.FieldString08,
                                        FieldString09 = p.UCodes.FieldString09,
                                        FieldString10 = p.UCodes.FieldString10,
                                        FieldString11 = p.UCodes.FieldString11,
                                        FieldString12 = p.UCodes.FieldString12,
                                        FieldString13 = p.UCodes.FieldString13,
                                        FieldString14 = p.UCodes.FieldString14,
                                        FieldString15 = p.UCodes.FieldString15,
                                        FieldString16 = p.UCodes.FieldString16,
                                        FieldString17 = p.UCodes.FieldString17,
                                        FieldString18 = p.UCodes.FieldString18,
                                        FieldString19 = p.UCodes.FieldString19,
                                        FieldString20 = p.UCodes.FieldString20,
                                        FieldInt01 = p.UCodes.FieldInt01,
                                        FieldInt02 = p.UCodes.FieldInt02,
                                        FieldInt03 = p.UCodes.FieldInt03,
                                        FieldInt04 = p.UCodes.FieldInt04,
                                        FieldInt05 = p.UCodes.FieldInt05,
                                        FieldDecimal01 = p.UCodes.FieldDecimal01,
                                        FieldDecimal02 = p.UCodes.FieldDecimal02,
                                        FieldDecimal03 = p.UCodes.FieldDecimal03,
                                        FieldDecimal04 = p.UCodes.FieldDecimal04,
                                        FieldDecimal05 = p.UCodes.FieldDecimal05,
                                        FieldDateTime01 = p.UCodes.FieldDateTime01,
                                        FieldDateTime02 = p.UCodes.FieldDateTime02,
                                        FieldDateTime03 = p.UCodes.FieldDateTime03,
                                        FieldDateTime04 = p.UCodes.FieldDateTime04,
                                        FieldDateTime05 = p.UCodes.FieldDateTime05,
                                        FieldBool01 = p.UCodes.FieldBool01,
                                        FieldBool02 = p.UCodes.FieldBool02,
                                        FieldBool03 = p.UCodes.FieldBool03,
                                        FieldBool04 = p.UCodes.FieldBool04,
                                        FieldBool05 = p.UCodes.FieldBool05
                                    });
                    }
                }
                else
                {
                    int userID = int.Parse(User.Identity.GetUserId());
                    string location = db.Users.Where(w => w.ID == userID).FirstOrDefault().BusinessName;


                    results = db.Logs.Join(db.UniqueCodes, p => p.EPC, p => p.EPC, (Logs, UCodes) => new { Logs, UCodes })
                                    .Where(w => w.UCodes.FieldString01 == location)
                                    .OrderByDescending(o => o.Logs.ID)
                                    .Select(p => new VM_ProductLog
                                    {
                                        Log_Id = (int)p.Logs.ID,
                                        Log_EPC = p.Logs.EPC,
                                        Log_ReaderName = p.Logs.ReaderName,
                                        Log_ReaderAntenna = p.Logs.ReaderAntenna,
                                        Log_InventoryName = p.Logs.InventoryName,
                                        RSSI = (int)p.Logs.RSSI,
                                        Sense = p.Logs.Sense,
                                        Location = p.Logs.Location,
                                        Log_Date = p.Logs.SystemCreationDate,

                                        FieldString01 = p.UCodes.FieldString01,
                                        FieldString02 = p.UCodes.FieldString02,
                                        FieldString03 = p.UCodes.FieldString03,
                                        FieldString04 = p.UCodes.FieldString04,
                                        FieldString05 = p.UCodes.FieldString05,
                                        FieldString06 = p.UCodes.FieldString06,
                                        FieldString07 = p.UCodes.FieldString07,
                                        FieldString08 = p.UCodes.FieldString08,
                                        FieldString09 = p.UCodes.FieldString09,
                                        FieldString10 = p.UCodes.FieldString10,
                                        FieldString11 = p.UCodes.FieldString11,
                                        FieldString12 = p.UCodes.FieldString12,
                                        FieldString13 = p.UCodes.FieldString13,
                                        FieldString14 = p.UCodes.FieldString14,
                                        FieldString15 = p.UCodes.FieldString15,
                                        FieldString16 = p.UCodes.FieldString16,
                                        FieldString17 = p.UCodes.FieldString17,
                                        FieldString18 = p.UCodes.FieldString18,
                                        FieldString19 = p.UCodes.FieldString19,
                                        FieldString20 = p.UCodes.FieldString20,
                                        FieldInt01 = p.UCodes.FieldInt01,
                                        FieldInt02 = p.UCodes.FieldInt02,
                                        FieldInt03 = p.UCodes.FieldInt03,
                                        FieldInt04 = p.UCodes.FieldInt04,
                                        FieldInt05 = p.UCodes.FieldInt05,
                                        FieldDecimal01 = p.UCodes.FieldDecimal01,
                                        FieldDecimal02 = p.UCodes.FieldDecimal02,
                                        FieldDecimal03 = p.UCodes.FieldDecimal03,
                                        FieldDecimal04 = p.UCodes.FieldDecimal04,
                                        FieldDecimal05 = p.UCodes.FieldDecimal05,
                                        FieldDateTime01 = p.UCodes.FieldDateTime01,
                                        FieldDateTime02 = p.UCodes.FieldDateTime02,
                                        FieldDateTime03 = p.UCodes.FieldDateTime03,
                                        FieldDateTime04 = p.UCodes.FieldDateTime04,
                                        FieldDateTime05 = p.UCodes.FieldDateTime05,
                                        FieldBool01 = p.UCodes.FieldBool01,
                                        FieldBool02 = p.UCodes.FieldBool02,
                                        FieldBool03 = p.UCodes.FieldBool03,
                                        FieldBool04 = p.UCodes.FieldBool04,
                                        FieldBool05 = p.UCodes.FieldBool05
                                    });
                }
                


                return results;
            }
            catch (Exception ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
                return null;
            }
        }


        private List<VM_ProductLog> getListProductLog(EntityDataContext db)
        {
            try
            {
                List<VM_ProductLog> results = new List<VM_ProductLog>();

                results = db.Logs.Join(db.UniqueCodes, p => p.EPC, p => p.EPC, (Logs, UCodes) => new { Logs, UCodes })
                                .Where(w => w.UCodes.IsEnable == true)
                                .OrderByDescending(o => o.Logs.ID)
                                .Take(1000)
                                .Select(s => new VM_ProductLog
                                {
                                    Log_Id = (int) s.Logs.ID,
                                    Log_EPC = s.Logs.EPC,

                                    Sense = s.Logs.Sense,
                                    Location = s.Logs.Location,
                                    Log_Date = s.Logs.SystemCreationDate,

                                    FieldString01 = s.UCodes.FieldString01,
                                    FieldString02 = s.UCodes.FieldString02,
                                    FieldString03 = s.UCodes.FieldString03,
                                    FieldString04 = s.UCodes.FieldString04,
                                    FieldString05 = s.UCodes.FieldString05,
                                    FieldString06 = s.UCodes.FieldString06,
                                    FieldString07 = s.UCodes.FieldString07,
                                    FieldString08 = s.UCodes.FieldString08,
                                    FieldString09 = s.UCodes.FieldString09,
                                    FieldString10 = s.UCodes.FieldString10,
                                    FieldString11 = s.UCodes.FieldString11,
                                    FieldString12 = s.UCodes.FieldString12,
                                    FieldString13 = s.UCodes.FieldString13,
                                    FieldString14 = s.UCodes.FieldString14,
                                    FieldString15 = s.UCodes.FieldString15
                                }).ToList();

                return results;
            }
            catch (Exception ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
                return null;
            }
        }



        public async Task<ActionResult> Product()
        {
            try
            {
                #region Old Query
                //IQueryable<VM_ProductLog> Result = await Task.Run(() => Context.Logs
                //.Join(Context.UniqueCodes.Include(p => p.Product), p => p.EPC, p => p.EPC, (Logs, UCodes) => new { Logs, UCodes })
                //.Select(p => new VM_ProductLog
                //{
                //    Log_Id = p.Logs.Id,
                //    Log_EPC = p.Logs.EPC,
                //    Log_ReaderName = p.Logs.ReaderName,
                //    Log_ReaderAntenna = p.Logs.ReaderAntenna,
                //    Log_InventoryName = p.Logs.InventoryName,
                //    RSSI = p.Logs.RSSI,
                //    Sense = p.Logs.Sense,
                //    Location = p.Logs.Location,
                //    Log_Date = p.Logs.SystemCreationDate,

                //    Product_Name = p.UCodes.Product.Name,
                //    Product_Code = p.UCodes.Product.Code,

                //    FieldString01 = p.UCodes.FieldString01,
                //    FieldString02 = p.UCodes.FieldString02,
                //    FieldString03 = p.UCodes.FieldString03,
                //    FieldString04 = p.UCodes.FieldString04,
                //    FieldString05 = p.UCodes.FieldString05,
                //    FieldString06 = p.UCodes.FieldString06,
                //    FieldString07 = p.UCodes.FieldString07,
                //    FieldString08 = p.UCodes.FieldString08,
                //    FieldString09 = p.UCodes.FieldString09,
                //    FieldString10 = p.UCodes.FieldString10,
                //    FieldString11 = p.UCodes.FieldString11,
                //    FieldString12 = p.UCodes.FieldString12,
                //    FieldString13 = p.UCodes.FieldString13,
                //    FieldString14 = p.UCodes.FieldString14,
                //    FieldString15 = p.UCodes.FieldString15,
                //    FieldString16 = p.UCodes.FieldString16,
                //    FieldString17 = p.UCodes.FieldString17,
                //    FieldString18 = p.UCodes.FieldString18,
                //    FieldString19 = p.UCodes.FieldString19,
                //    FieldString20 = p.UCodes.FieldString20,
                //    FieldInt01 = p.UCodes.FieldInt01,
                //    FieldInt02 = p.UCodes.FieldInt02,
                //    FieldInt03 = p.UCodes.FieldInt03,
                //    FieldInt04 = p.UCodes.FieldInt04,
                //    FieldInt05 = p.UCodes.FieldInt05,
                //    FieldDecimal01 = p.UCodes.FieldDecimal01,
                //    FieldDecimal02 = p.UCodes.FieldDecimal02,
                //    FieldDecimal03 = p.UCodes.FieldDecimal03,
                //    FieldDecimal04 = p.UCodes.FieldDecimal04,
                //    FieldDecimal05 = p.UCodes.FieldDecimal05,
                //    FieldDateTime01 = p.UCodes.FieldDateTime01,
                //    FieldDateTime02 = p.UCodes.FieldDateTime02,
                //    FieldDateTime03 = p.UCodes.FieldDateTime03,
                //    FieldDateTime04 = p.UCodes.FieldDateTime04,
                //    FieldDateTime05 = p.UCodes.FieldDateTime05,
                //    FieldBool01 = p.UCodes.FieldBool01,
                //    FieldBool02 = p.UCodes.FieldBool02,
                //    FieldBool03 = p.UCodes.FieldBool03,
                //    FieldBool04 = p.UCodes.FieldBool04,
                //    FieldBool05 = p.UCodes.FieldBool05

                //}).OrderByDescending(p => p.Log_Id));
                #endregion

                EntityDataContext Context = new EntityDataContext();

                string StringData = Context.Settings.Where(p => p.Key == "FieldUniqueCodes").FirstOrDefault()?.Data;
                string result = null;

                if (StringData != null)
                {
                    byte[] decodedBytes = Convert.FromBase64String(StringData);
                    result = new SecurityHelper().Unzip(decodedBytes);
                }

                List<Field> Fields = StringData != null ? new Tools().DeserializeFromStringXml<List<Field>>(result) : new List<Field>();
                ViewBag.Fields = Fields.Where(p => p.IsEnabled == true && p.IsVisibleOnGrid == true).Select(p => new VM_Field { Id = p.Id, Name = p.Name, Type = p.Type, IsRequired = p.IsRequired }).ToList();

                return await Task.Run(() => View(GetProductLog(false, Context)));
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }


        public JsonResult GetAutoRefreshState()
        {
            return Json(autoRefreshEnable, JsonRequestBehavior.AllowGet);
        }


        public JsonResult ToggleAutoRefresh()
        {
            try
            {
                if (autoRefreshEnable)
                {
                    autoRefreshEnable = false;
                }
                else
                {
                    autoRefreshEnable = true;
                }

                return Json(autoRefreshEnable, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Logger.Log(System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message);
                throw ex;
            }
        }




        




        public ActionResult ReadsByEPC()
        {
            try
            {
                #region LinQ
                //results = await Task.Run(() =>
                //    from l in db.Logs
                //    join u in db.UniqueCodes on l.EPC equals u.EPC
                //    join p in db.Products on u.Product_Id equals p.Id
                //    select new VM_ReadsByEPC
                //    {
                //        EPC = l.EPC,
                //        product_name = p.Name,
                //        LastReadDate = l.SystemCreationDate,
                //        ReadQty = l.InventoryName.Count()
                //    }
                //);


                //results = await Task.Run(() =>
                //            db.Logs
                //            .Join(db.UniqueCodes, l => l.EPC, u => u.EPC, (Logs, UCodes) => new { Logs, UCodes })
                //            .Join(db.Products, u => u.UCodes.Product_Id, p => p.Id, (UCodes, Products) => new { UCodes, Products })
                //            .GroupBy(g => new { g.UCodes.Logs.EPC, g.Products.Name })
                //            .Select(s => new VM_ReadsByEPC
                //            {
                //                EPC = s.Key.EPC,
                //                product_name = s.Key.Name,
                //                LastReadDate = s.Max(m => m.UCodes.Logs.SystemCreationDate),
                //                ReadQty = s.SelectMany(x => x.UCodes.Logs.InventoryName).Count()
                //            }).OrderBy(o => o.ReadQty).ThenBy(o => o.LastReadDate)
                //        );
                #endregion


                List<VM_ReadsByEPC> view = new List<VM_ReadsByEPC>();
                //string connectionStr = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;
                string connectionStr = ConfigurationManager.ConnectionStrings["EntityDataContext"].ConnectionString;
                
                using (SqlConnection cnn = new SqlConnection(connectionStr))
                {
                    string query = "SELECT * FROM ReadsByEPC ORDER BY QTY, LastReadDate;";
                    cnn.Open();

                    using (SqlCommand command = new SqlCommand(query, cnn))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                view.Add(new VM_ReadsByEPC
                                {
                                    EPC = reader["EPC"].ToString(),
                                    product_name = reader["NAME"].ToString(),
                                    LastReadDate = DateTime.Parse(reader["LastReadDate"].ToString()),
                                    ReadQty = int.Parse(reader["QTY"].ToString())
                                });
                            }
                        }
                    }
                    cnn.Close();
                }

                IQueryable<VM_ReadsByEPC> results = view.AsQueryable();

                return View(results);
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }


        public ActionResult ReadsByEPC_CSV()
        {
            try
            {
                List<VM_ReadsByEPC> view = new List<VM_ReadsByEPC>();
                //string connectionStr = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;
                string connectionStr = ConfigurationManager.ConnectionStrings["EntityDataContext"].ConnectionString;

                using (SqlConnection cnn = new SqlConnection(connectionStr))
                {
                    string query = "SELECT * FROM ReadsByEPC ORDER BY QTY, LastReadDate;";
                    cnn.Open();

                    using (SqlCommand command = new SqlCommand(query, cnn))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                view.Add(new VM_ReadsByEPC
                                {
                                    EPC = reader["EPC"].ToString(),
                                    product_name = reader["NAME"].ToString(),
                                    LastReadDate = DateTime.Parse(reader["LastReadDate"].ToString()),
                                    ReadQty = int.Parse(reader["QTY"].ToString())
                                });
                            }
                        }
                    }
                    cnn.Close();
                }

                var csv = new StringBuilder();
                string header = "EPC;Prenda;Última lectura registrada;Cant. de lecturas registradas";

                csv.AppendLine(header);

                view.ForEach(line =>
                {
                    String res = "";

                    res =
                        line.EPC + ";" +
                        line.product_name+ ";" +
                        line.LastReadDate + ";" +
                        line.ReadQty;

                    csv.AppendLine(res);
                });

                byte[] buffer = Encoding.Default.GetBytes(csv.ToString());

                return File(buffer, System.Net.Mime.MediaTypeNames.Application.Octet, "Historial de lecturas RFID.csv");
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }


        public ActionResult ReadsByEPC_Filtered_CSV(DateTime? StartDate, DateTime? EndDate)
        {
            try
            {
                List<VM_ReadsByEPC> view = new List<VM_ReadsByEPC>();
                //string connectionStr = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;
                string connectionStr = ConfigurationManager.ConnectionStrings["EntityDataContext"].ConnectionString;
                string query = "";
                string df = "yyyy-MM-dd HH:mm:ss";

                using (SqlConnection cnn = new SqlConnection(connectionStr))
                {
                    if (StartDate != null && EndDate != null)
                    {
                        query = "SELECT * FROM ReadsByEPC WHERE LastReadDate >= '" + StartDate.Value.ToString(df) + "' AND LastReadDate <= '" + EndDate.Value.ToString(df) + "' ORDER BY QTY, LastReadDate;";
                    }
                    else if (StartDate != null && EndDate == null)
                    {
                        query = "SELECT * FROM ReadsByEPC WHERE LastReadDate >= '" + StartDate.Value.ToString(df) + "' ORDER BY QTY, LastReadDate;";
                    }
                    else if (StartDate == null && EndDate != null)
                    {
                        query = "SELECT * FROM ReadsByEPC WHERE LastReadDate <= '" + EndDate.Value.ToString(df) + "' ORDER BY QTY, LastReadDate;";
                    }
                    else
                    {
                        query = "SELECT * FROM ReadsByEPC ORDER BY QTY, LastReadDate;";
                    }

                    cnn.Open();

                    using (SqlCommand command = new SqlCommand(query, cnn))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                view.Add(new VM_ReadsByEPC
                                {
                                    EPC = reader["EPC"].ToString(),
                                    product_name = reader["NAME"].ToString(),
                                    LastReadDate = DateTime.Parse(reader["LastReadDate"].ToString()),
                                    ReadQty = int.Parse(reader["QTY"].ToString())
                                });
                            }
                        }
                    }
                    cnn.Close();
                }

                var csv = new StringBuilder();
                string header = "EPC;Prenda;Última lectura registrada;Cant. de lecturas registradas";

                csv.AppendLine(header);

                view.ForEach(line =>
                {
                    String res = "";

                    res =
                        line.EPC + ";" +
                        line.product_name + ";" +
                        line.LastReadDate + ";" +
                        line.ReadQty;

                    csv.AppendLine(res);
                });

                byte[] buffer = Encoding.Default.GetBytes(csv.ToString());

                return File(buffer, System.Net.Mime.MediaTypeNames.Application.Octet, "Historial de lecturas RFID.csv");
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }

    }
}
 