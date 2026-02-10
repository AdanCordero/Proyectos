using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Enrollment
{
    public class DTO_EnrollementResult
    {
        public string message { get; set; }
        public int enrolledQty { get; set; }
        public List<BadEnrollment> badEnrollments { get; set; }
    }
}