using DAL.SqlServer.DataBase;
using Newtonsoft.Json;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using WebAPI.Helpers;
using WebAPI.Models;
using WebAPI.Models.Configuration;
using WebAPI.Models.Sync;

namespace WebAPI.Controllers
{
    public class ConfigurationController : ApiController
    {
        // GET: Configuration
        public HttpResponseMessage Get()
        {
            try
            {
                List<DTO_Configuration> configurations = new List<DTO_Configuration>();
                List<DTO_Configuration> configurationList = new List<DTO_Configuration>();

                using (EntityDataContext db = new EntityDataContext())
                {
                    string stringData = db.Settings.Where(p => p.Key == "FieldUniqueCodes").FirstOrDefault()?.Data;
                    string result = null;

                    if (stringData != null)
                    {
                        byte[] decodedBytes = Convert.FromBase64String(stringData);
                        result = new EncoderHelper().Unzip(decodedBytes);
                    }

                    List<Field> FieldsData = stringData != null ? new Tools().DeserializeFromStringXml<List<Field>>(result) : new List<Field>();

                    configurations = FieldsData
                        .Select(s => new DTO_Configuration
                        {
                            Id = s.Id,
                            Name = s.Name,
                            Type = s.Type,
                            IsEnabled = s.IsEnabled
                        }).ToList();

                    configurationList.AddRange(configurations.Where(w => w.Id.Contains("String")));
                    configurationList.AddRange(configurations.Where(w => w.Id.Contains("Int")));
                    configurationList.AddRange(configurations.Where(w => w.Id.Contains("Decimal")));
                    configurationList.AddRange(configurations.Where(w => w.Id.Contains("DateTime")));
                    configurationList.AddRange(configurations.Where(w => w.Id.Contains("Bool")));
                }

                string json = JsonConvert.SerializeObject(configurationList, Formatting.Indented);

                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.OK);
                response.Content = new StringContent(json, Encoding.UTF8, "application/json");

                return response;
            }
            catch (Exception ex)
            {
                string controller = ControllerContext.ControllerDescriptor.ControllerName;
                string method = System.Reflection.MethodBase.GetCurrentMethod().Name;
                string locationError = controller + "|" + method;
                Logger.LogException(locationError, ex);
                Logger.Log(locationError, ex.Message);
                HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
                return response;
            }
        }
    }
}