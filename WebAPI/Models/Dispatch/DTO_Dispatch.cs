using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Dispatch
{
    public class DTO_Dispatch
    {
        public string DispatchName { get; set; }
        public DateTime DispatchDate { get; set; }
        public string Location { get; set; }
        public string ReaderName { get; set; }
        public string BuildVersion { get; set; }
        public List<DTO_DispatchDetail> Detail { get; set; }
    }

    public class DTO_DispatchDetail
    {
        public int UniqueCode_ID { get; set; }
        public string EPC { get; set; }
    }
}