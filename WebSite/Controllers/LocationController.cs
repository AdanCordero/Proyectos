using DAL.SqlServer.DataBase;
using DocumentFormat.OpenXml.Spreadsheet;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebSite.Models.Location;
using WebSite.Models.User;

namespace WebSite.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LocationController : Controller
    {
        // GET: Location
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetLocations()
        {
            try
            {
                List<VM_Location> locations = new List<VM_Location>();

                using (EntityDataContext db = new EntityDataContext())
                {
                    locations = db.Locations.Select(s => new VM_Location
                    {
                        ID = int.Parse(s.ID),
                        LocationName = s.LocationName
                    }).OrderBy(o => o.ID).ToList();
                }

                return Json(new { data = locations }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetLocation(int ID)
        {
            try
            {
                VM_Location location = new VM_Location();

                using (EntityDataContext db = new EntityDataContext())
                {
                    location = db.Locations
                        .Where(w => w.ID == ID.ToString())
                        .Select(s => new VM_Location
                        {
                            ID = int.Parse(s.ID),
                            LocationName = s.LocationName
                        }).FirstOrDefault();
                }

                return Json(location, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult CreateLocation(string locationName)
        {
            try
            {
                using (EntityDataContext db = new EntityDataContext())
                {
                    Locations location = new Locations();

                    location.LocationName = locationName;

                    db.Locations.Add(location);
                    db.SaveChanges();
                }

                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult UpdateLocation(int locationID, string locationName)
        {
            try
            {
                Locations location = new Locations();

                using (EntityDataContext db = new EntityDataContext())
                {
                    location = db.Locations
                        .Where(w => w.ID == locationID.ToString())
                        .FirstOrDefault();

                    location.LocationName = locationName;

                    db.SaveChanges();
                }

                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Logger.Log(MethodBase.GetCurrentMethod().Name, ex.Message);
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }
    }
}