using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Enrollment
{
    public class BadEnrollment
    {
        public int ID { get; set; }
        public string EPC { get; set; }
        public int product_ID { get; set; }
        public string ProductName { get; set; }
        public string cause { get; set; }
    }
}