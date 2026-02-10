using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WebSite.Models
{
    public class VM_UniqueCodeIndex
    {
        public int Id { get; set; }
        public string EPC { get; set; }
        public string CurrentLocation { get; set; }

        public string FieldString01 { get; set; }
        public string FieldString02 { get; set; }
        public string FieldString03 { get; set; }
        public string FieldString04 { get; set; }
        public string FieldString05 { get; set; }
        public string FieldString06 { get; set; }
        public string FieldString07 { get; set; }
        public string FieldString08 { get; set; }
        public string FieldString09 { get; set; }
        public string FieldString10 { get; set; }
        public string FieldString11 { get; set; }
        public string FieldString12 { get; set; }
        public string FieldString13 { get; set; }
        public string FieldString14 { get; set; }
        public string FieldString15 { get; set; }
        public string FieldString16 { get; set; }
        public string FieldString17 { get; set; }
        public string FieldString18 { get; set; }
        public string FieldString19 { get; set; }
        public string FieldString20 { get; set; }


        public int? FieldInt01 { get; set; }
        public int? FieldInt02 { get; set; }
        public int? FieldInt03 { get; set; }
        public int? FieldInt04 { get; set; }
        public int? FieldInt05 { get; set; }

        public decimal? FieldDecimal01 { get; set; }
        public decimal? FieldDecimal02 { get; set; }
        public decimal? FieldDecimal03 { get; set; }
        public decimal? FieldDecimal04 { get; set; }
        public decimal? FieldDecimal05 { get; set; }

        public DateTime? FieldDateTime01 { get; set; }
        public DateTime? FieldDateTime02 { get; set; }
        public DateTime? FieldDateTime03 { get; set; }
        public DateTime? FieldDateTime04 { get; set; }
        public DateTime? FieldDateTime05 { get; set; }

        public bool? FieldBool01 { get; set; }
        public bool? FieldBool02 { get; set; }
        public bool? FieldBool03 { get; set; }
        public bool? FieldBool04 { get; set; }
        public bool? FieldBool05 { get; set; }

        public DateTime SystemCreationDate { get; set; }
        public bool IsEnable { get; set; }
    }
}