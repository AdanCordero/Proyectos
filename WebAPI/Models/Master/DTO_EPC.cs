using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
//using System.Text.Json;
using System.Web;

namespace WebAPI.Models.Master
{
    public class DTO_EPC
    {
        public int ID { get; set; }
        public string EPC { get; set; }
        public string Product_ID { get; set; }
        public string ProductName { get; set; }
        public string CurrentLocation { get; set; }


        // string
        //public string FieldString01 { get; set; }
        //public string FieldString02 { get; set; }
        //public string FieldString03 { get; set; }
        //public string FieldString04 { get; set; }
        //public string FieldString05 { get; set; }
        //public string FieldString06 { get; set; }
        //public string FieldString07 { get; set; }
        //public string FieldString08 { get; set; }
        //public string FieldString09 { get; set; }
        //public string FieldString10 { get; set; }
        //public string FieldString11 { get; set; }
        //public string FieldString12 { get; set; }
        //public string FieldString13 { get; set; }
        //public string FieldString14 { get; set; }
        //public string FieldString15 { get; set; }
        //public string FieldString16 { get; set; }
        //public string FieldString17 { get; set; }
        //public string FieldString18 { get; set; }
        //public string FieldString19 { get; set; }
        //public string FieldString20 { get; set; }


        //// int
        //public int? FieldInt01 { get; set; }
        //public int? FieldInt02 { get; set; }
        //public int? FieldInt03 { get; set; }
        //public int? FieldInt04 { get; set; }
        //public int? FieldInt05 { get; set; }


        //// decimal
        //public decimal? FieldDecimal01 { get; set; }
        //public decimal? FieldDecimal02 { get; set; }
        //public decimal? FieldDecimal03 { get; set; }
        //public decimal? FieldDecimal04 { get; set; }
        //public decimal? FieldDecimal05 { get; set; }


        //// DateTime
        //[JsonConverter(typeof(CustomDateTimeConverter))]
        //public DateTime? FieldDateTime01 { get; set; }

        //[JsonConverter(typeof(CustomDateTimeConverter))]
        //public DateTime? FieldDateTime02 { get; set; }

        //[JsonConverter(typeof(CustomDateTimeConverter))]
        //public DateTime? FieldDateTime03 { get; set; }

        //[JsonConverter(typeof(CustomDateTimeConverter))]
        //public DateTime? FieldDateTime04 { get; set; }

        //[JsonConverter(typeof(CustomDateTimeConverter))]
        //public DateTime? FieldDateTime05 { get; set; }


        //// bool
        //public bool? FieldBool01 { get; set; }
        //public bool? FieldBool02 { get; set; }
        //public bool? FieldBool03 { get; set; }
        //public bool? FieldBool04 { get; set; }
        //public bool? FieldBool05 { get; set; }


        // Default

        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime SystemCreationDate { get; set; }



        private class CustomDateTimeConverter : JsonConverter<DateTime?>
        {
            private static readonly string DateFormat = "dd-MM-yyyy HH:mm";

            public override DateTime? ReadJson(JsonReader reader, Type objectType, DateTime? existingValue, bool hasExistingValue, JsonSerializer serializer)
            {
                if (reader.TokenType == JsonToken.Null)
                {
                    return null;
                }

                if (reader.TokenType == JsonToken.String)
                {
                    var dateString = (string)reader.Value;

                    if (DateTime.TryParseExact(dateString, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    {
                        return date;
                    }
                }

                return null;
            }

            public override void WriteJson(JsonWriter writer, DateTime? value, JsonSerializer serializer)
            {
                if (value.HasValue)
                {
                    writer.WriteValue(value.Value.ToString(DateFormat));
                }
                else
                {
                    writer.WriteNull();
                }
            }
        }

    }
}