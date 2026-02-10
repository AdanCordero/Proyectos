using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public static class Logger
    {
        private static object LogTransaction = new object();
        private static object LogLocker = new object();

        private static string ProductName
        {
            get
            {
                return System.Configuration.ConfigurationManager.AppSettings["ProductName"];
            }
        }
        private static string ClientName
        {
            get
            {
                return System.Configuration.ConfigurationManager.AppSettings["ClientName"];
            }
        }
        private static string LogPath
        {
            get
            {
                //string _Path = System.Configuration.ConfigurationManager.AppSettings["LogFolder"] + ProductName + "_Log";
                string _Path = System.Configuration.ConfigurationManager.AppSettings["LogFolder"];
                if (!Directory.Exists(_Path))
                    Directory.CreateDirectory(_Path);
                return _Path;
            }
        }

        private static List<IExParse> ExParsers;

        #region Public Methods
        public static void Log(string Source, string Msg, string User = "System")
        {
            try
            {
                lock (LogTransaction)
                {
                    string LogPathFileName = LogPath + "\\Msgs " + DateTime.Now.ToString("yyyy-MM-dd") + ".log";
                    try
                    {
                        string Txt_toDebugOutput = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + User + " | " + Source + " | " + Msg + Environment.NewLine;
                        string Txt_toFile = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "|" + User + "|" + Source + "|" + Msg + Environment.NewLine; ;

                        if (!Directory.Exists(Path.GetDirectoryName(LogPathFileName)))
                            Directory.CreateDirectory(Path.GetDirectoryName(LogPathFileName));

                        AppendToEOF(Txt_toFile, LogPathFileName);
                    }
                    catch (Exception Ex)
                    {
                        AppendToEOF("*** ERROR! LOG SYSTEM FAILED *** " + Ex.Message + Environment.NewLine, LogPathFileName);
                    }
                }
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
        
        public static void LogException(string Source, Exception Ex, string User = "System")
        {

            try
            {
                string LogPathFileName = LogPath + "\\Exceptions " + DateTime.Now.ToString("yyyy-MM-dd") + ".log";
                // Inicializa Lista de parsers de excepciones
                if (ExParsers == null)
                {
                    ExParsers = new List<IExParse>();
                }

                // Temp Exceptions
                Exception Exc = null;
                Exception e = null;

                // Busca parser indicado para procesar excepción
                if (ExParsers.Count > 0)
                    foreach (IExParse p in ExParsers)
                        if (p.IsParseable(Ex))
                            Exc = p.Parse(Ex);

                // No se encontró ningún parser adecuado, se procede a parsear como excepción común
                if (Exc == null)
                    Exc = Ex;

                e = Exc;
                int eCount = 0;
                List<LogObj> Logs = new List<LogObj>();
                while (e != null)
                {
                    eCount++;
                    Logs.Add(new LogObj(Source, eCount + ".- " + e.Message, DateTime.Now, User));
                    e = e.InnerException;
                }
                LogObject(Logs);

                // Log exception 
                string ExMsg = LogException(Exc, User);
                if (!Directory.Exists(Path.GetDirectoryName(LogPathFileName)))
                    Directory.CreateDirectory(Path.GetDirectoryName(LogPathFileName));

                AppendToEOF(ExMsg, LogPathFileName);
            }
            catch (Exception E)
            {
                throw E;
            }

        }
        #endregion


        #region Private Methods
        private static void LogObject(List<LogObj> LogObjs)
        {
            try
            {
                LogObject(LogObjs, LogPath + "\\Msgs " + DateTime.Now.ToString("yyyy-MM-dd") + ".log");
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
        private static void LogObject(List<LogObj> LogObjs, string LogPathFileName)
        {
            try
            {

                lock (LogTransaction)
                {
                    try
                    {
                        foreach (LogObj LO in LogObjs)
                        {
                            //string Txt_toDebugOutput = LO.Date.ToString("yyyy-MM-dd HH:mm:ss") + " | " + LO.User + " | " + LO.Source + " | " + LO.Msg + Environment.NewLine;
                            string Txt_toFile = LO.Date.ToString("yyyy-MM-dd HH:mm:ss") + "|" + LO.User + "|" + LO.Source + "|" + LO.Msg + Environment.NewLine; ;

                            if (!Directory.Exists(Path.GetDirectoryName(LogPathFileName)))
                                Directory.CreateDirectory(Path.GetDirectoryName(LogPathFileName));

                            AppendToEOF(Txt_toFile, LogPathFileName);

                            //if (Loggers != null)
                            //{
                            //    foreach (ILogUI Dbg in Loggers)
                            //        Dbg.AppendText(Txt_toDebugOutput);
                            //}
                            //Txt_toDebugOutput = null;
                            Txt_toFile = null;
                            LogObjs = null;
                        }
                    }
                    catch (Exception Ex)
                    {
                        AppendToEOF("*** ERROR! LOG SYSTEM FAILED *** " + Ex.Message + Environment.NewLine, LogPathFileName);
                    }
                }
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
        public static void AppendToEOF(string txt, string fileName)
        {
            lock (LogLocker)
            {
                try
                {
                    using (FileStream Fl = new FileStream(fileName, FileMode.Append, FileAccess.Write))
                    {
                        StreamWriter Fs = new StreamWriter(Fl);
                        Fs.Write(txt.ToCharArray());
                        Fs.Close();
                        Fl.Close();
                    }
                }
                catch (Exception Ex)
                {
                    throw Ex;
                }
            }
        }
        private static string LogException(Exception exception, string User="System")
        {

            StringBuilder error = new StringBuilder();
            try
            {
                error.AppendLine("Mensajes de error:");
                error.AppendLine("");
                Exception e = exception;
                int eCount = 0;

                while (e != null)
                {
                    eCount++;
                    error.AppendLine(eCount.ToString() + ".- " + e.Message);
                    e = e.InnerException;
                }

                error.AppendLine("");
                error.AppendLine("Información técnica:");
                error.AppendLine("");
                error.AppendLine("Client             " + ClientName);
                error.AppendLine("User               " + User);
                error.AppendLine("Application        " + System.Windows.Forms.Application.ProductName);
                error.AppendLine("Version            " + System.Windows.Forms.Application.ProductVersion);
                error.AppendLine("Date               " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                error.AppendLine("Computer name      " + System.Windows.Forms.SystemInformation.ComputerName);
                error.AppendLine("User name          " + System.Windows.Forms.SystemInformation.UserName);
                error.AppendLine("OS                 " + Environment.OSVersion.ToString());
                error.AppendLine("Culture            " + System.Globalization.CultureInfo.CurrentCulture.Name);
                error.AppendLine("Resolution         " + System.Windows.Forms.SystemInformation.PrimaryMonitorSize.ToString());
                error.AppendLine("System up time     " + GetSystemUpTime());
                error.AppendLine("App up time        " +
                  (DateTime.Now - System.Diagnostics.Process.GetCurrentProcess().StartTime).ToString());

                MEMORYSTATUSEX memStatus = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(memStatus))
                {
                    error.AppendLine("Total memory       " + memStatus.ullTotalPhys / (1024 * 1024) + "Mb");
                    error.AppendLine("Available memory   " + memStatus.ullAvailPhys / (1024 * 1024) + "Mb");
                }
                error.AppendLine("");

                // Stack Call
                StackTrace st = new StackTrace(exception);
                error.AppendLine("Method Call Sequence:");
                error.AppendLine("");
                for (int iMethod = st.FrameCount - 1; iMethod >= 0; iMethod--)
                {
                    string Msg = "";
                    try
                    {
                        StackFrame sf = st.GetFrame(iMethod);
                        System.Reflection.MethodBase mb = sf.GetMethod();
                        Msg += mb.DeclaringType.Name + " " + mb.Name + "(";
                        bool ParamParser = false;
                        foreach (ParameterInfo Param in sf.GetMethod().GetParameters())
                        {
                            if (ParamParser)
                                Msg += ", ";
                            Msg += Param.ParameterType.Name + " " + Param.Name;
                        }
                        error.AppendLine(Msg + ");");
                    }
                    catch { }
                }

                error.AppendLine("");
                int InnerLevel = 0;
                ParseException(error, exception, ref InnerLevel);
                System.Diagnostics.Process thisProcess = System.Diagnostics.Process.GetCurrentProcess();
                error.AppendLine("Loaded Modules:");


                foreach (System.Diagnostics.ProcessModule module in thisProcess.Modules)
                {
                    error.AppendLine(module.FileName + " " + module.FileVersionInfo.FileVersion);
                }
            }
            catch (Exception Ex)
            {
                error.AppendLine("*** Module list load failed *** " + Ex.Message);
            }

            return error.ToString();
        }
        private static void ParseException(StringBuilder error, Exception exception, ref int InnerLevel)
        {
            try
            {
                if (InnerLevel > 0)
                {
                    error.AppendLine("******************************");
                    error.AppendLine("Exception level: " + InnerLevel);
                }

                error.AppendLine("Exception classes:   ");
                error.Append(GetExceptionTypeStack(exception));
                error.AppendLine("");
                error.AppendLine("Exception messages: ");
                error.Append(GetExceptionMessageStack(exception));
                error.AppendLine("");
                error.AppendLine("Stack Traces:");
                error.Append(GetExceptionCallStack(exception));
                error.AppendLine("");
                if (exception.InnerException != null)
                {
                    InnerLevel++;
                    ParseException(error, exception.InnerException, ref InnerLevel);
                }
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
        private static string GetExceptionCallStack(Exception e)
        {
            try
            {
                if (e.InnerException != null)
                {
                    StringBuilder message = new StringBuilder();
                    message.AppendLine(GetExceptionCallStack(e.InnerException));
                    message.AppendLine("--- Next Call Stack:");
                    message.AppendLine(e.StackTrace);
                    return (message.ToString());
                }
                else
                {
                    return e.StackTrace;
                }
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
        private static TimeSpan GetSystemUpTime()
        {
            try
            {
                System.Diagnostics.PerformanceCounter upTime = new System.Diagnostics.PerformanceCounter("System", "System Up Time");
                upTime.NextValue();
                return TimeSpan.FromSeconds(upTime.NextValue());
            }
            catch
            {
                return new TimeSpan(0, 0, 0);
            }
        }

        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);
        private static string GetExceptionMessageStack(Exception e)
        {
            try
            {
                if (e.InnerException != null)
                {
                    StringBuilder message = new StringBuilder();
                    message.AppendLine(GetExceptionMessageStack(e.InnerException));
                    message.AppendLine("   " + e.Message);
                    return (message.ToString());
                }
                else
                {
                    return "   " + e.Message;
                }
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
        private static string GetExceptionTypeStack(Exception e)
		{
            try
            {
                if (e.InnerException != null)
                {
                    StringBuilder message = new StringBuilder();
                    message.AppendLine(GetExceptionTypeStack(e.InnerException));
                    message.AppendLine("   " + e.GetType().ToString());
                    return (message.ToString());
                }
                else
                {
                    return "   " + e.GetType().ToString();
                }
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
        #endregion

    }
}
