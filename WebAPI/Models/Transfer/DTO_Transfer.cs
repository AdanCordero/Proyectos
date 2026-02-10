using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Transfer
{
    public class DTO_Transfer
    {
        public string TransferName { get; set; }
        public string PreviousLocation { get; set; }
        public string NewLocation { get; set; }
        public string ReaderName { get; set; }
        public string BuildVersion { get; set; }
        public DateTime TransferDate { get; set; }
        public List<DTO_TransferDetail> detail { get; set; }
    }

    public class DTO_TransferDetail
    {
        public int UniqueCode_ID { get; set; }
        public string EPC { get; set; }
    }
}