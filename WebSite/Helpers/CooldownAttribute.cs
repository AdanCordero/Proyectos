using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebSite.Helpers
{
    public class CooldownAttribute : ActionFilterAttribute
    {
        private static readonly Dictionary<string, DateTime> LastTry = new Dictionary<string, DateTime>();
        private static readonly object _lock = new object();
        public int CooldownSeconds { get; set; } = 60;

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var ip = filterContext.HttpContext.Request.UserHostAddress;

            lock (_lock)
            {
                if (LastTry.ContainsKey(ip) &&
                    DateTime.Now < LastTry[ip].AddSeconds(CooldownSeconds))
                {
                    filterContext.Result = new ContentResult
                    {
                        Content = $"Vuelva a intentarlo en {CooldownSeconds} segundos.",
                    };

                    return;
                }

                LastTry[ip] = DateTime.Now;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}