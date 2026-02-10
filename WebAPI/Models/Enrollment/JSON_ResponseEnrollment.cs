using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Enrollment
{
    public class JSON_ResponseEnrollment
    {
        public int HttpStatusCode { get; set; }
        public string Message { get; set; }

        public int EnrollmentQty { get; set; }
        public List<BadEnrollment> BadEnrollments { get; set; }
        public string Detail { get; set; }
    }
}