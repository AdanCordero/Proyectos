using Quartz;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace WebAPI.SyncMaestros
{
    public class SyncJob : IJob
    {
        public async Task Execute(IJobExecutionContext context)
        {
            try
            {

                using (Synchronizer Sync = new Synchronizer())
                {
                    await Sync.Execute();
                }
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                Logger.Log(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex.Message);
            }
        }
    }
}