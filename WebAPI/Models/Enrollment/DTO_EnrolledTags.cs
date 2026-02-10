using System;
using System.Collections.Generic;
using System.Linq;
//using System.Text.Json.Serialization;
using Newtonsoft.Json;
using System.Globalization;
using System.Web;

namespace WebAPI.Models.Enrollment
{
    public class DTO_EnrolledTags
    {
        public string EPC { get; set; }
        public string SerialNumber { get; set; }
        public string Warranty { get; set; }
        public string OC { get; set; }
        public string Customer { get; set; }

        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? DispatchDate { get; set; }

        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? StarUpDate { get; set; }

        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? ScheduledMaintenance { get; set; }
        public string PartNumber { get; set; }
    }


    public class CustomDateTimeConverter : JsonConverter<DateTime?>
    {
        private static readonly string DateFormat = "dd-MM-yyyy";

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