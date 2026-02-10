using Newtonsoft.Json;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebAPI.Models.Enrollment;
using WebAPI.Models.Sync;

namespace WebAPI.Models
{
    public class JSON_Response
    {
        public int HttpStatusCode { get; set; }
        public string Message { get; set; }
        public string Detail { get; set; }

        


        public string GetJsonObjectResponse(HttpStatusCode httpStatusCode, string resultDetail)
        {
            try
            {
                JSON_Response json = new JSON_Response();

                json.HttpStatusCode = (int)httpStatusCode;
                json.Message = httpStatusCode.ToString();
                json.Detail = resultDetail;

                string strContent = JsonConvert.SerializeObject(json, Formatting.Indented, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });

                return strContent;
            }
            catch (Exception ex)
            {
                Logger.Log(System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message);
                return null;
            }
        }

        public string GetJsonArrayObjectResponse(HttpStatusCode httpStatusCode, string resultDetail)
        {
            try
            {
                List<JSON_Response> list = new List<JSON_Response>();
                JSON_Response json = new JSON_Response();

                json.HttpStatusCode = (int)httpStatusCode;
                json.Message = httpStatusCode.ToString();
                json.Detail = resultDetail;

                list.Add(json);

                string strContent = JsonConvert.SerializeObject(list, Formatting.Indented, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });

                return strContent;
            }
            catch (Exception ex)
            {
                Logger.Log(System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message);
                return null;
            }
        }
    }
}