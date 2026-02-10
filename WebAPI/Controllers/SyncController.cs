using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
//using DAL.Oracle.DataBase;
using DAL.SqlServer.DataBase;
using Newtonsoft.Json;
using Shared;
using WebAPI.Models.Sync;

namespace WebAPI.Controllers
{
    public class SyncController : Controller
    {
        // GET: Sync
        public string GetTest()
        {
            return "OK";
        }

        public string GetMasterBase64()
        {
            try
            {
                List<Master> master = new List<Master>();

                //using (EntityDataContext db = new EntityDataContext())
                //{
                //    master = db.UniqueCodes.Join(db.Products, Uq => Uq.Product_ID, P => P.ID, (Uq, P) => new { Uq, P })
                //            .Select(x => new Master()
                //            {
                //                tagID = x.Uq.EPC,
                //                Code = x.P.ID,
                //                Description = x.P.Description,
                //            }).ToList();
                //}

                string json = JsonConvert.SerializeObject(master, Formatting.Indented);

                //string testResult = "EPC;Code;Description;SubFamily;Stock\r\n000000000000000000000001;R.40231.000.0;TORNILLOS K M5X10 (05000-PC-0749) 14484;CLIPEADORA POLY CLIP MOD. FCA 120;30\r\n000000000000000000000002;R.40228.000.0;BUSHING RING 12X24X1.5 (05000-PC-0374)(12434);CLIPEADORA POLY CLIP MOD. FCA 120;1\r\n000000000000000000000003;R.40228.000.0;BUSHING RING 12X24X1.5 (05000-PC-0374)(12434);CLIPEADORA POLY CLIP MOD. FCA 120;1\r\n000000000000000000000004;R.40228.000.0;BUSHING RING 12X24X1.5 (05000-PC-0374)(12434);CLIPEADORA POLY CLIP MOD. FCA 120;1\r\n000000000000000000000005;R.40229.000.0;SEALING RING(05000-PC-2392)(13234);CLIPEADORA POLY CLIP MOD. FCA 120;1\r\n000000000000000000000006;R.40230.000.0;ZYL STIFT(05000-PC-3162)(13628);CLIPEADORA POLY CLIP MOD. FCA 120;1\r\n000000000000000000000007;R.40232.000.0;ARANDELA(05000-PC-0086)(22962);CLIPEADORA POLY CLIP MOD. FCA 120;1\r\n";

                string result = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));

                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }
}