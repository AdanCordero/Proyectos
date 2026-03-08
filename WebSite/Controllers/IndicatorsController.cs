using DAL.SqlServer.DataBase;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.Mvc;
using WebSite.Models.Indicators;

namespace WebSite.Controllers
{
    [Authorize]
    public class IndicatorsController : Controller
    {
        // GET: Indicators
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Retorna cantidad de productos agrupados por ubicación (CurrentLocation)
        /// para el gráfico de torta.
        /// </summary>
        [HttpGet]
        public JsonResult GetProductsByLocation()
        {
            try
            {
                using (EntityDataContext db = new EntityDataContext())
                {
                    var data = db.UniqueCodes
                        .Where(w => w.CurrentLocation != null && w.CurrentLocation != "")
                        .GroupBy(g => g.CurrentLocation)
                        .Select(s => new VM_LocationCount
                        {
                            Location = s.Key,
                            Count = s.Count()
                        })
                        .OrderByDescending(o => o.Count)
                        .ToList();

                    // Agrupar ubicaciones con pocos productos en "Otros" para mejorar legibilidad
                    return Json(new { success = true, data = data }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Retorna productos recibidos (SystemCreationDate) después de una fecha dada.
        /// </summary>
        [HttpGet]
        public JsonResult GetProductsAfterDate(string fromDate)
        {
            try
            {
                if (!DateTime.TryParse(fromDate, out DateTime parsedDate))
                {
                    return Json(new { success = false, message = "Fecha inválida." }, JsonRequestBehavior.AllowGet);
                }

                using (EntityDataContext db = new EntityDataContext())
                {
                    // Agrupar por día para mostrar la evolución temporal
                    var raw = db.UniqueCodes
                        .Where(w => w.SystemCreationDate >= parsedDate)
                        .ToList(); // traer a memoria para agrupar por fecha

                    var data = raw
                        .GroupBy(g => g.SystemCreationDate.Date)
                        .Select(s => new VM_DateCount
                        {
                            Date = s.Key.ToString("yyyy-MM-dd"),
                            Count = s.Count()
                        })
                        .OrderBy(o => o.Date)
                        .ToList();

                    int total = raw.Count();

                    return Json(new { success = true, data = data, total = total }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
