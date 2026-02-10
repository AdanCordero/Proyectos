using DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Threading.Tasks;
using Shared;
using WebSite.Models.Home;
using DAL.SqlServer.DataBase;
using System.Web.DynamicData;
using Microsoft.AspNet.Identity;

namespace WebSite.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }




        //public async Task<JsonResult> GetTagQty()
        //{
        //    try
        //    {
        //        List<VM_TagQty> results = new List<VM_TagQty>();

        //        using (EntityDataContext db = new EntityDataContext())
        //        {
        //            if (User.IsInRole("Cliente"))
        //            {
        //                int userID = int.Parse(User.Identity.GetUserId());
        //                string businessName = db.Users.Where(w => w.ID == userID).FirstOrDefault().BusinessName;

        //                results = await Task.Run(() => db.UniqueCodes
        //                .Include(i => i.Products)
        //                .Where(w => w.FieldString04 == businessName)
        //                .GroupBy(g => new { g.Products.Description, g.Products.Model })
        //                .Select(s => new VM_TagQty
        //                {
        //                    Description = s.Key.Description,
        //                    ProductModel = s.Key.Model,
        //                    TagQty = s.Count()
        //                }).ToList());
        //            }
        //            else
        //            {
        //                results = await Task.Run(() => db.UniqueCodes
        //                .Include(i => i.Products)
        //                .GroupBy(g => new { g.Products.Description, g.Products.Model })
        //                .Select(s => new VM_TagQty
        //                {
        //                    Description = s.Key.Description,
        //                    ProductModel = s.Key.Model,
        //                    TagQty = s.Count()
        //                }).ToList());
        //            }
        //        }

        //        return Json(new { data = results }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
        //        return null;
        //    }
        //}

        //public async Task<JsonResult> GetMaintenances()
        //{
        //    try
        //    {
        //        List<VM_Maintenance> results = new List<VM_Maintenance>();

        //        using (EntityDataContext db = new EntityDataContext())
        //        {
        //            results = await Task.Run(() => db.UniqueCodes
        //            .Include(i => i.Products)
        //            .Where(w => w.FieldDateTime03 != null)
        //            .OrderBy(o => o.FieldDateTime03)
        //            .Take(10)
        //            .Select(s => new VM_Maintenance
        //            {
        //                Description = s.Products.Description,
        //                ProductModel = s.Products.Model,
        //                NextMaintenance = s.FieldDateTime03
        //            }).ToList());
        //        }

        //        return Json(new { data = results }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
        //        return null;
        //    }
        //}

        //public async Task<JsonResult> GetProductStates()
        //{
        //    try
        //    {
        //        List<VM_ProductState> results = new List<VM_ProductState>();

        //        using (EntityDataContext db = new EntityDataContext())
        //        {
        //            results = await Task.Run(() => db.UniqueCodes
        //            .Include(i => i.Products)
        //            .Include(i => i.Maintenances)
        //            .Select(s => new VM_ProductState
        //            {
        //                Description = s.Products.Description,
        //                ProductModel = s.Products.Model,
        //                State = s.FieldString05,
        //                LastMaintenanceDate = s.Maintenances
        //                    .OrderByDescending(o => o.SystemCreationDate)
        //                    .FirstOrDefault().SystemCreationDate,
        //                Warranty = s.FieldString02,
        //                Location = s.Maintenances
        //                    .OrderByDescending(o => o.SystemCreationDate)
        //                    .FirstOrDefault().Location,
        //                Owner = s.FieldString04
        //            }).ToList());
        //        }

        //        return Json(new { data = results }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
        //        return null;
        //    }
        //}

        //public async Task<JsonResult> GetProductStatesFiltered()
        //{
        //    List<VM_ProductStateFiltered> results = new List<VM_ProductStateFiltered>();

        //    using (EntityDataContext db = new EntityDataContext())
        //    {
        //        if (User.IsInRole("Cliente"))
        //        {
        //            int userID = int.Parse(User.Identity.GetUserId());
        //            string businessName = db.Users.Where(w => w.ID == userID).FirstOrDefault().BusinessName;

        //            results = await Task.Run(() => db.UniqueCodes
        //            .Include(i => i.Products)
        //            .Where(w => w.FieldDateTime03 != null && w.FieldString04 == businessName)
        //            .Select(s => new VM_ProductStateFiltered
        //            {
        //                Description = s.Products.Description,
        //                ProductModel = s.Products.Model,
        //                State = s.FieldString05,
        //                NextMaintenance = s.FieldDateTime03
        //            }).ToList());
        //        }
        //        else
        //        {
        //            results = await Task.Run(() => db.UniqueCodes
        //                                .Include(i => i.Products)
        //                                .Where(w => w.FieldDateTime03 != null)
        //                                .Select(s => new VM_ProductStateFiltered
        //                                {
        //                                    Description = s.Products.Description,
        //                                    ProductModel = s.Products.Model,
        //                                    State = s.FieldString05,
        //                                    NextMaintenance = s.FieldDateTime03
        //                                }).ToList());
        //        }
        //    }

        //    return Json(new { data = results }, JsonRequestBehavior.AllowGet);
        //}
    }
}