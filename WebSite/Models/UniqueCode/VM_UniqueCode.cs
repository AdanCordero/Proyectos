using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebSite.Models
{
    public class VM_UniqueCode
    {
        public int Id { get; set; }

        [Display(Name = "EPC"), Required]
        //[RegularExpression(@"\A\b[0-9a-fA-F]+\b\Z", ErrorMessage = "Se requiere valor hexadecimal.")]
        [RegularExpression(@"^[0-9a-fA-F]*$", ErrorMessage = "Se requiere valor hexadecimal.")]
        public string EPC { get; set; }


        //Creación Multiple
        [Display(Name = "Rellenar con ceros hasta")]
        //[Range(1, int.MaxValue, ErrorMessage = "Se requiere un valor mayor que 1.")]
        public int FillZero { get; set; } //Rellenar con ceros hasta

        [Display(Name = "EPC Requeridos")]
        //[Range(1, int.MaxValue, ErrorMessage = "Se requiere un valor mayor que 1.")]
        public int NewEPCs { get; set; } //Cantidad de id requeridas

        [Display(Name = "Incremento decimal")]
        public bool DecimalIncrement { get; set; } //El numero debe ser convertido a hexadecimal


        //Texto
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


        //Entero
        public int? FieldInt01 { get; set; }
        public int? FieldInt02 { get; set; }
        public int? FieldInt03 { get; set; }
        public int? FieldInt04 { get; set; }
        public int? FieldInt05 { get; set; }


        //Decimal
        public decimal? FieldDecimal01 { get; set; }
        public decimal? FieldDecimal02 { get; set; }
        public decimal? FieldDecimal03 { get; set; }
        public decimal? FieldDecimal04 { get; set; }
        public decimal? FieldDecimal05 { get; set; }


        //Fecha
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FieldDateTime01 { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FieldDateTime02 { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FieldDateTime03 { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FieldDateTime04 { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? FieldDateTime05 { get; set; }


        //Booleano
        public bool? FieldBool01 { get; set; }
        public bool? FieldBool02 { get; set; }
        public bool? FieldBool03 { get; set; }
        public bool? FieldBool04 { get; set; }
        public bool? FieldBool05 { get; set; }

        [Display(Name = "Ubicación actual")]
        public string CurrentLocation { get; set; }

        [Display(Name = "Habilitado")]
        public bool isEnabled { get; set; }
    }
}