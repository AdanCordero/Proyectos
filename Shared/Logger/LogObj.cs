using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class LogObj
    {
        public string User { get; private set; }
        public string Source { get; private set; }
        public string Msg { get; private set; }
        public DateTime Date { get; private set; }


        public LogObj(string _Source, string _Msg, DateTime _Date, string _User = "System")
        {
            Source = _Source;
            Msg = _Msg;
            Date = _Date;
            User = _User;
        }
        public LogObj(string _Source, string _Msg, string _User = "System")
            : this(_Source, _Msg, DateTime.Now, _User)
        { }

    }
}
