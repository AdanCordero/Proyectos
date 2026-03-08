using Quartz.Impl;
using Quartz;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using Shared;

namespace WebAPI.SyncMaestros
{
    public static class JobScheduler
    {
        private static IScheduler sched;

        public async static void Start()
        {
            try
            {
                if (sched == null)
                {
                    string[] UpdateTime = ConfigurationManager.AppSettings["DailyUpdate"].Split(':');

                    int Hour = Convert.ToInt32(UpdateTime[0]);
                    int Minutes = Convert.ToInt32(UpdateTime[1]);
                    //int IntervalUpdate = Convert.ToInt32(ConfigurationManager.AppSettings["IntervalUpdateMaestros"]);


                    StdSchedulerFactory schedFact = new StdSchedulerFactory();
                    
                    /*IScheduler */
                    sched = await schedFact.GetScheduler();
                    await sched.Start();

                    IJobDetail job = JobBuilder.Create<SyncJob>().WithIdentity("myJob", "group1").Build();

                    ITrigger trigger = TriggerBuilder.Create()
                                        .WithIdentity("trigger1", "group1")
                                        .WithSchedule(CronScheduleBuilder.DailyAtHourAndMinute(Hour, Minutes))
                                        .ForJob(job)
                                        .Build();


                    // Ejecutar cada 10 minutos
                    //ITrigger trigger = TriggerBuilder.Create()
                    //    .WithIdentity("trigger1", "group1")
                    //    .StartNow()
                    //    .WithSimpleSchedule(x => x
                    //        .WithIntervalInMinutes(IntervalUpdate)
                    //        .RepeatForever())
                    //    .Build();


                    await sched.ScheduleJob(job, trigger);
                }

            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                Logger.Log(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex.Message);
            }
        }



        public async static void Stop()
        {
            try
            {
                if (sched != null)
                {
                    await sched.Shutdown();
                    sched = null;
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