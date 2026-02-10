using WebSite.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebSite;
using System.IO.Compression;
using System.IO;
using System.Text;
using DAL.SqlServer.DataBase;

namespace WebSite.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SettingController : Controller
    {
        // GET: Setting
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<ActionResult> UniqueCodesFields()
        {
            try
            {
                string StringData;
                string result = null;
                using (EntityDataContext Context = new EntityDataContext())
                {
                    StringData = await Task.Run(() => Context.Settings.FirstOrDefault(p => p.Key == "FieldUniqueCodes")?.Data);
                    if (StringData != null)
                    {
                        byte[] decodedBytes = Convert.FromBase64String(StringData);
                        result = Unzip(decodedBytes);
                    }
                }
                //string asd = "<?xml version=\"1.0\" encoding=\"utf-16\"?>\r\n<ArrayOfField xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">\r\n  <Field>\r\n    <Id>FieldBool01</Id>\r\n    <Name>Bien Patrimonial</Name>\r\n    <Type>System.Nullable`1[System.Boolean]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>true</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldBool02</Id>\r\n    <Type>System.Nullable`1[System.Boolean]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldBool03</Id>\r\n    <Type>System.Nullable`1[System.Boolean]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldBool04</Id>\r\n    <Type>System.Nullable`1[System.Boolean]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldBool05</Id>\r\n    <Type>System.Nullable`1[System.Boolean]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldDateTime01</Id>\r\n    <Type>System.Nullable`1[System.DateTime]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldDateTime02</Id>\r\n    <Type>System.Nullable`1[System.DateTime]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldDateTime03</Id>\r\n    <Type>System.Nullable`1[System.DateTime]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldDateTime04</Id>\r\n    <Type>System.Nullable`1[System.DateTime]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldDateTime05</Id>\r\n    <Type>System.Nullable`1[System.DateTime]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldDecimal01</Id>\r\n    <Type>System.Nullable`1[System.Decimal]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldDecimal02</Id>\r\n    <Type>System.Nullable`1[System.Decimal]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldDecimal03</Id>\r\n    <Type>System.Nullable`1[System.Decimal]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldDecimal04</Id>\r\n    <Type>System.Nullable`1[System.Decimal]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldDecimal05</Id>\r\n    <Type>System.Nullable`1[System.Decimal]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldInt01</Id>\r\n    <Name>AltaBienId</Name>\r\n    <Type>System.Nullable`1[System.Int32]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldInt02</Id>\r\n    <Name>UbicacionId</Name>\r\n    <Type>System.Nullable`1[System.Int32]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldInt03</Id>\r\n    <Name>EstadoBienId</Name>\r\n    <Type>System.Nullable`1[System.Int32]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldInt04</Id>\r\n    <Name>NivelId</Name>\r\n    <Type>System.Nullable`1[System.Int32]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldInt05</Id>\r\n    <Name>TipoAltaId</Name>\r\n    <Type>System.Nullable`1[System.Int32]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldInt06</Id>\r\n    <Name>TipoBienId</Name>\r\n    <Type>System.Nullable`1[System.Int32]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldInt07</Id>\r\n    <Name>AsignadoId</Name>\r\n    <Type>System.Nullable`1[System.Int32]</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString01</Id>\r\n    <Name>Codigo Bien</Name>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>true</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString02</Id>\r\n    <Name>Descripción</Name>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>true</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString03</Id>\r\n    <Name>Agrupación Bien</Name>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>true</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString04</Id>\r\n    <Name>Ubicación</Name>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>true</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString05</Id>\r\n    <Name>Estado Bien</Name>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>true</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString06</Id>\r\n    <Name>Clasificación</Name>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>true</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString07</Id>\r\n    <Name>Tipo Alta</Name>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>true</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString08</Id>\r\n    <Name>Tipo Bien</Name>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>true</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString09</Id>\r\n    <Name>Asignado</Name>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>true</IsEnabled>\r\n    <IsVisibleOnGrid>true</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString10</Id>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString11</Id>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString12</Id>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString13</Id>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString14</Id>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString15</Id>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString16</Id>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString17</Id>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString18</Id>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString19</Id>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n  <Field>\r\n    <Id>FieldString20</Id>\r\n    <Type>System.String</Type>\r\n    <IsRequired>false</IsRequired>\r\n    <IsEnabled>false</IsEnabled>\r\n    <IsVisibleOnGrid>false</IsVisibleOnGrid>\r\n  </Field>\r\n</ArrayOfField>";
                List<Field> Fields = result != null ? new Tools().DeserializeFromStringXml<List<Field>>(result) : new List<Field>();
                VM_FieldSettings vm = new Utils().FieldsToVM_FS(Fields);

                return View(vm);
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UniqueCodesFields(VM_FieldSettings Model)
        {
            try
            {
                PropertyInfo[] Properties = typeof(VM_FieldSettings).GetProperties().Where(p => p.Name.Contains("Field")).OrderBy(p => p.Name).ToArray();

                for (int i = 0; i < Properties.Length; i += 4)
                {
                    Field F = new Field();
                    F.Id = Properties[i + 2].Name;
                    F.IsEnabled = (bool)Properties[i].GetValue(Model);
                    F.IsRequired = (bool)Properties[i + 1].GetValue(Model);
                    F.IsVisibleOnGrid = (bool)Properties[i + 2].GetValue(Model);
                    F.Name = (string)Properties[i + 3].GetValue(Model);

                    if (F.IsEnabled == true && (F.Name == null || F.Name == ""))
                    {
                        ModelState.AddModelError(F.Id, "El campo " + F.Name + " es obligatorio.");
                    }

                }

                if (!ModelState.IsValid)
                {
                    return View(Model);
                }


                using (EntityDataContext Context = new EntityDataContext())
                {
                    List<Field> Fields = new Utils().VM_FS_ToField(Model);
                    string XmlData = new Tools().SerializeToXml(Fields);

                    Settings Setting = await Task.Run(() => Context.Settings.FirstOrDefault(p => p.Key == "FieldUniqueCodes"));

                    if (Setting == null)
                    {
                        Setting = new Settings();
                        Setting.Key = "FieldUniqueCodes";
                        Setting.Type = Fields.GetType().ToString();
                        Setting.SystemCreationDate = DateTime.Now;
                        Setting.IsEnable = true;
                        Context.Settings.Add(Setting);
                    }
                    else
                    {
                        Setting.LastUpdateDate = DateTime.Now;
                    }

                    // Compress
                    byte[] XmlBytes = Zip(XmlData);
                    string encodedXML = Convert.ToBase64String(XmlBytes);

                    // Decompress
                    byte[] decodedBytes = Convert.FromBase64String(encodedXML);
                    string result = Unzip(decodedBytes);


                    Setting.Data = encodedXML;

                    await Context.SaveChangesAsync();
                }


                return RedirectToAction("Index", "Home");
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }


        public static void CopyTo(Stream src, Stream dest)
        {
            byte[] bytes = new byte[4096];

            int cnt;

            while ((cnt = src.Read(bytes, 0, bytes.Length)) != 0)
            {
                dest.Write(bytes, 0, cnt);
            }
        }

        public static byte[] Zip(string str)
        {
            var bytes = Encoding.UTF8.GetBytes(str);

            using (var msi = new MemoryStream(bytes))
            using (var mso = new MemoryStream())
            {
                using (var gs = new GZipStream(mso, CompressionMode.Compress))
                {
                    //msi.CopyTo(gs);
                    CopyTo(msi, gs);
                }

                return mso.ToArray();
            }
        }

        public static string Unzip(byte[] bytes)
        {
            using (var msi = new MemoryStream(bytes))
            using (var mso = new MemoryStream())
            {
                using (var gs = new GZipStream(msi, CompressionMode.Decompress))
                {
                    //gs.CopyTo(mso);
                    CopyTo(gs, mso);
                }

                return Encoding.UTF8.GetString(mso.ToArray());
            }
        }


    }
}