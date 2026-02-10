//using DAL.Oracle.DataBase;
using DAL.SqlServer.DataBase;
using Newtonsoft.Json;
using WebSite.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace WebSite.Controllers
{
    [Authorize(Roles = "Admin")]
    public class GraphicsController : Controller
    {
        public async Task<ActionResult> GetAntennas(string Reader)
        {
            try
            {
                ContentResult CR = new ContentResult();
                Dictionary<string, string> DicAntennas = new Dictionary<string, string>();
                using (EntityDataContext EC = new EntityDataContext())
                {
                    if (Reader == "")
                    {
                        DicAntennas = await Task.Run(() => EC.Logs.GroupBy(p => p.ReaderAntenna).Select(p => p.Key).OrderBy(p => p).ToDictionary(p => p, p => p));
                    }
                    else
                    {
                        DicAntennas = await Task.Run(() => EC.Logs.Where(p => p.ReaderName == Reader).GroupBy(p => p.ReaderAntenna).Select(p => p.Key).OrderBy(p => p).ToDictionary(p => p, p => p));
                    }
                }
                CR.Content = JsonConvert.SerializeObject(DicAntennas.Select(p => new { p.Key, p.Value }));
                return CR;
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }


        // GET: Graphics
        public async Task<ActionResult> Date()
        {
            try
            {
                using (EntityDataContext EC = new EntityDataContext())
                {
                    ViewBag.Readers = await Task.Run(() => EC.Logs.GroupBy(p => p.ReaderName).Select(p => p.Key).ToDictionary(p => p, p => p));
                }

                ViewBag.GetData = "GetDataByDate";
                return View();
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }

        //[HttpPost]
        //public async Task<ActionResult> GetDataByDate(string ProductName, DateTime StartDate, DateTime EndDate, string Reader, string Antenna)
        //{
        //    try
        //    {
        //        //string EPC = "";

        //        EndDate = EndDate.AddDays(1);
        //        ContentResult CR = new ContentResult();
        //        VM_GraphData Graph = new VM_GraphData();
        //        using (EntityDataContext db = new EntityDataContext())
        //        {
        //            IQueryable<Logs> WhereResult;
        //            IQueryable<VM_WhereResult> whereResults;
        //            if (Reader != "" && Antenna == "")
        //            {
                        
        //                if (ProductName == "")
        //                {
        //                    whereResults = db.Logs
        //                        .Join(db.UniqueCodes, l => l.EPC, u => u.EPC, (Logs, UCodes) => new { Logs, UCodes })
        //                        .Where(p => p.UCodes.Logs.SystemCreationDate >= StartDate && p.UCodes.Logs.SystemCreationDate < EndDate
        //                        && p.UCodes.Logs.ReaderName == Reader)
        //                        .Select(s => new VM_WhereResult
        //                        {
        //                            EPC = s.UCodes.Logs.EPC,
        //                            Product_Name = s.Products.Description,
        //                            ReaderName = s.UCodes.Logs.ReaderName,
        //                            Antenna = s.UCodes.Logs.ReaderAntenna,
        //                            SystemCreationDate = s.UCodes.Logs.SystemCreationDate
        //                        });
        //                }
        //                else
        //                {
        //                    whereResults = db.Logs
        //                        .Join(db.UniqueCodes, l => l.EPC, u => u.EPC, (Logs, UCodes) => new { Logs, UCodes })
        //                        .Join(db.Products, u => u.UCodes.PartNumber, p => p.PartNumber, (UCodes, Products) => new { UCodes, Products })
        //                        .Where(p => p.UCodes.Logs.SystemCreationDate >= StartDate && p.UCodes.Logs.SystemCreationDate < EndDate
        //                            && p.UCodes.Logs.ReaderName == Reader && p.Products.Description.ToLower() == ProductName.ToLower())
        //                        .Select(s => new VM_WhereResult
        //                        {
        //                            EPC = s.UCodes.Logs.EPC,
        //                            Product_Name = s.Products.Description,
        //                            ReaderName = s.UCodes.Logs.ReaderName,
        //                            Antenna = s.UCodes.Logs.ReaderAntenna,
        //                            SystemCreationDate = s.UCodes.Logs.SystemCreationDate
        //                        });
        //                }

        //            }
        //            else if (Reader != "" && Antenna != "")
        //            {
        //                if (ProductName == "")
        //                {
        //                    whereResults = db.Logs
        //                        .Join(db.UniqueCodes, l => l.EPC, u => u.EPC, (Logs, UCodes) => new { Logs, UCodes })
        //                        .Join(db.Products, u => u.UCodes.PartNumber, p => p.PartNumber, (UCodes, Products) => new { UCodes, Products })
        //                        .Where(p => p.UCodes.Logs.SystemCreationDate >= StartDate && p.UCodes.Logs.SystemCreationDate < EndDate
        //                        && p.UCodes.Logs.ReaderName == Reader && p.UCodes.Logs.ReaderAntenna == Antenna)
        //                        .Select(s => new VM_WhereResult
        //                        {
        //                            EPC = s.UCodes.Logs.EPC,
        //                            Product_Name = s.Products.Description,
        //                            ReaderName = s.UCodes.Logs.ReaderName,
        //                            Antenna = s.UCodes.Logs.ReaderAntenna,
        //                            SystemCreationDate = s.UCodes.Logs.SystemCreationDate
        //                        });
        //                }
        //                else
        //                {
        //                    whereResults = db.Logs
        //                        .Join(db.UniqueCodes, l => l.EPC, u => u.EPC, (Logs, UCodes) => new { Logs, UCodes })
        //                        .Join(db.Products, u => u.UCodes.PartNumber, p => p.PartNumber, (UCodes, Products) => new { UCodes, Products })
        //                        .Where(p => p.UCodes.Logs.SystemCreationDate >= StartDate && p.UCodes.Logs.SystemCreationDate < EndDate
        //                            && p.UCodes.Logs.ReaderName == Reader && p.UCodes.Logs.ReaderAntenna == Antenna && p.Products.Description.ToLower() == ProductName.ToLower())
        //                        .Select(s => new VM_WhereResult
        //                        {
        //                            EPC = s.UCodes.Logs.EPC,
        //                            Product_Name = s.Products.Description,
        //                            ReaderName = s.UCodes.Logs.ReaderName,
        //                            Antenna = s.UCodes.Logs.ReaderAntenna,
        //                            SystemCreationDate = s.UCodes.Logs.SystemCreationDate
        //                        });
        //                }
        //            }
        //            else
        //            {

        //                if (ProductName == "")
        //                {
        //                    whereResults = db.Logs
        //                        .Join(db.UniqueCodes, l => l.EPC, u => u.EPC, (Logs, UCodes) => new { Logs, UCodes })
        //                        .Join(db.Products, u => u.UCodes.PartNumber, p => p.PartNumber, (UCodes, Products) => new { UCodes, Products })
        //                        .Where(p => p.UCodes.Logs.SystemCreationDate >= StartDate && p.UCodes.Logs.SystemCreationDate < EndDate)
        //                        .Select(s => new VM_WhereResult
        //                        {
        //                            EPC = s.UCodes.Logs.EPC,
        //                            Product_Name = s.Products.Description,
        //                            ReaderName = s.UCodes.Logs.ReaderName,
        //                            Antenna = s.UCodes.Logs.ReaderAntenna,
        //                            SystemCreationDate = s.UCodes.Logs.SystemCreationDate
        //                        });
        //                }
        //                else
        //                {
        //                    whereResults = db.Logs
        //                        .Join(db.UniqueCodes, l => l.EPC, u => u.EPC, (Logs, UCodes) => new { Logs, UCodes })
        //                        .Join(db.Products, u => u.UCodes.PartNumber, p => p.PartNumber, (UCodes, Products) => new { UCodes, Products })
        //                        .Where(p => p.UCodes.Logs.SystemCreationDate >= StartDate && p.UCodes.Logs.SystemCreationDate < EndDate && p.Products.Description.ToLower() == ProductName.ToLower())
        //                        .Select(s => new VM_WhereResult
        //                        {
        //                            EPC = s.UCodes.Logs.EPC,
        //                            Product_Name = s.Products.Description,
        //                            ReaderName = s.UCodes.Logs.ReaderName,
        //                            Antenna = s.UCodes.Logs.ReaderAntenna,
        //                            SystemCreationDate = s.UCodes.Logs.SystemCreationDate
        //                        });
        //                }

        //            }

        //            List<VM_WhereResult> asd = whereResults.ToList();

        //            IQueryable<DateGraphData> QueryResult = whereResults.GroupBy(p => DbFunctions.TruncateTime(p.SystemCreationDate))
        //                    .Select(p => new DateGraphData
        //                    {
        //                        Sum = p.Count(),
        //                        Label = p.Key
        //                    }).OrderBy(p => p.Label);

                    
        //            Graph.Data = await Task.Run(() => QueryResult.Select(p => p.Sum).ToList());
        //            Graph.Labels = await Task.Run(() => QueryResult.OrderBy(p => p.Label).ToList().Select(p => Convert.ToString(p.Label.Value.Date.ToShortDateString())).ToList());

        //        }

        //        DateTime DT = StartDate;
        //        int Index = 0;
        //        while (DT < EndDate)
        //        {
        //            if (!Graph.Labels.Contains(Convert.ToString(DT.Date.ToShortDateString())))
        //            {
        //                Graph.Labels.Insert(Index, Convert.ToString(DT.Date.ToShortDateString()));
        //                Graph.Data.Insert(Index, 0);
        //            }
        //            Index++;
        //            DT = DT.AddDays(1);
        //        }

        //        CR.Content = JsonConvert.SerializeObject(Graph);
        //        return CR;
        //    }
        //    catch (Exception Ex)
        //    {
        //        Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
        //        return RedirectToAction("Index", "Error", new { Ex.Message });
        //    }
        //}



        public async Task<ActionResult> Hour()
        {
            try
            {
                using (EntityDataContext EC = new EntityDataContext())
                {
                    ViewBag.Readers = await Task.Run(() => EC.Logs.GroupBy(p => p.ReaderName).Select(p => p.Key).ToDictionary(p => p, p => p));
                }

                ViewBag.GetData = "GetDataByHour";
                return View();
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }


        [HttpPost]
        public async Task<ActionResult> GetDataByHour(string EPC, DateTime StartDate, DateTime EndDate, string Reader, string Antenna)
        {
            try
            {
                //string EPC = "";
                EndDate = EndDate.AddDays(1);
                ContentResult CR = new ContentResult();
                VM_GraphData Graph = new VM_GraphData();
                using (EntityDataContext EC = new EntityDataContext())
                {
                    IQueryable<Logs> WhereResult;
                    if (Reader != "" && Antenna == "") //Reader definido & Cualquier antena
                    {
                        if (EPC == "")
                        {
                            WhereResult = EC.Logs
                            .Where(p => p.SystemCreationDate >= StartDate && p.SystemCreationDate < EndDate
                            && p.ReaderName == Reader);
                        }
                        else
                        {
                            WhereResult = EC.Logs
                            .Where(p => p.SystemCreationDate >= StartDate && p.SystemCreationDate < EndDate
                            && p.ReaderName == Reader && p.EPC == EPC);
                        }
                    }
                    else if (Reader != "" && Antenna != "") //Reader definido & Antena definida
                    {
                        if (EPC == "")
                        {
                            WhereResult = EC.Logs
                            .Where(p => p.SystemCreationDate >= StartDate && p.SystemCreationDate < EndDate
                            && p.ReaderName == Reader && p.ReaderAntenna == Antenna);
                        }
                        else
                        {
                            WhereResult = EC.Logs
                            .Where(p => p.SystemCreationDate >= StartDate && p.SystemCreationDate < EndDate
                            && p.ReaderName == Reader && p.ReaderAntenna == Antenna && p.EPC == EPC);
                        }
                    }
                    else //Cualquier Reader & Cualquier Antena
                    {
                        if (EPC == "")
                        {
                            WhereResult = EC.Logs
                            .Where(p => p.SystemCreationDate >= StartDate && p.SystemCreationDate < EndDate);
                        }
                        else
                        {
                            WhereResult = EC.Logs
                            .Where(p => p.SystemCreationDate >= StartDate && p.SystemCreationDate < EndDate && p.EPC == EPC);
                        }
                    }

                    IQueryable<HourGraphData> QueryResult = WhereResult
                            .GroupBy(p => p.SystemCreationDate.Hour)
                            .Select(p => new HourGraphData
                            {
                                Sum = p.Count(),
                                Label = p.Key
                            }).OrderBy(p => p.Label);


                    Graph.Data = await Task.Run(() => QueryResult.Select(p => p.Sum).ToList());
                    Graph.Labels = await Task.Run(() => QueryResult.ToList().Select(p => Convert.ToString(p.Label)).ToList());

                }

                int Index = 0;
                for (int i = 0; i < 24; i++)
                {
                    if (Index >= Graph.Labels.Count)
                    {
                        Graph.Labels.Add(i.ToString());
                        Graph.Data.Add(0);
                    }
                    else if (Graph.Labels[Index] != i.ToString() && Index < Graph.Labels.Count)
                    {
                        Graph.Labels.Insert(Index, i.ToString());
                        Graph.Data.Insert(Index, 0);
                    }
                    Index++;
                }

                CR.Content = JsonConvert.SerializeObject(Graph);
                return CR;

            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }


    }
}