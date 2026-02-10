using WebSite.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using Newtonsoft.Json;
using System.Reflection;
using System.Text;
using DAL.SqlServer.DataBase;
using Microsoft.AspNet.Identity;
using WebSite.Helpers;
using ClosedXML.Excel;
using System.ComponentModel.DataAnnotations;
using WebSite.Models.UniqueCode;

namespace WebSite.Controllers
{
    [Authorize]
    public class UniqueCodeController : Controller
    {
        // GET: UniqueCode
        public async Task<ActionResult> Index()
        {
            try
            {
                EntityDataContext Context = new EntityDataContext();

                IQueryable<VM_UniqueCodeIndex> Result = await Task.Run(() => Context.UniqueCodes.Select(p => new VM_UniqueCodeIndex()
                {
                    Id = (int) p.ID,
                    EPC = p.EPC,
                    CurrentLocation = p.CurrentLocation,
                    FieldString01 = p.FieldString01,
                    FieldString02 = p.FieldString02,
                    FieldString03 = p.FieldString03,
                    FieldString04 = p.FieldString04,
                    FieldString05 = p.FieldString05,
                    FieldString06 = p.FieldString06,
                    FieldString07 = p.FieldString07,
                    FieldString08 = p.FieldString08,
                    FieldString09 = p.FieldString09,
                    FieldString10 = p.FieldString10,
                    FieldString11 = p.FieldString11,
                    FieldString12 = p.FieldString12,
                    FieldString13 = p.FieldString13,
                    FieldString14 = p.FieldString14,
                    FieldString15 = p.FieldString15,
                    FieldString16 = p.FieldString16,
                    FieldString17 = p.FieldString17,
                    FieldString18 = p.FieldString18,
                    FieldString19 = p.FieldString19,
                    FieldString20 = p.FieldString20,
                    FieldInt01 = (int) p.FieldInt01,
                    FieldInt02 = (int) p.FieldInt02,
                    FieldInt03 = (int) p.FieldInt03,
                    FieldInt04 = (int) p.FieldInt04,
                    FieldInt05 = (int) p.FieldInt05,
                    FieldDecimal01 = p.FieldDecimal01,
                    FieldDecimal02 = p.FieldDecimal02,
                    FieldDecimal03 = p.FieldDecimal03,
                    FieldDecimal04 = p.FieldDecimal04,
                    FieldDecimal05 = p.FieldDecimal05,
                    FieldDateTime01 = p.FieldDateTime01,
                    FieldDateTime02 = p.FieldDateTime02,
                    FieldDateTime03 = p.FieldDateTime03,
                    FieldDateTime04 = p.FieldDateTime04,
                    FieldDateTime05 = p.FieldDateTime05,
                    FieldBool01 = p.FieldBool01,
                    FieldBool02 = p.FieldBool02,
                    FieldBool03 = p.FieldBool03,
                    FieldBool04 = p.FieldBool04,
                    FieldBool05 = p.FieldBool05,
                    
                    SystemCreationDate = p.SystemCreationDate,
                    IsEnable = p.IsEnable

                }).OrderByDescending(p => p.Id));

                string StringData = Context.Settings.Where(p => p.Key == "FieldUniqueCodes").FirstOrDefault()?.Data;
                string result = null;

                if (StringData != null)
                {
                    byte[] decodedBytes = Convert.FromBase64String(StringData);
                    result = new SecurityHelper().Unzip(decodedBytes);
                }

                List<Field> Fields = StringData != null ? new Tools().DeserializeFromStringXml<List<Field>>(result) : new List<Field>();
                ViewBag.Fields = Fields.Where(p => p.IsEnabled == true && p.IsVisibleOnGrid == true).Select(p => new VM_Field { Id = p.Id, Name = p.Name, Type = p.Type, IsRequired = p.IsRequired }).ToList();

                return View(Result);
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }


        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Create()
        {
            try
            {
                string StringData;
                using (EntityDataContext Context = new EntityDataContext())
                {
                    StringData = await Task.Run(() => Context.Settings.Where(p => p.Key == "FieldUniqueCodes").FirstOrDefault()?.Data);
                }
                List<Field> Fields = StringData != null ? new Tools().DeserializeFromStringXml<List<Field>>(StringData) : new List<Field>();
                ViewBag.Fields = Fields.Where(p => p.IsEnabled == true).Select(p => new VM_Field { Id = p.Id, Name = p.Name, Type = p.Type, IsRequired = p.IsRequired }).ToList();

                return View();
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }

        }


        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateMultiple()
        {
            try
            {
                string StringData;
                using (EntityDataContext Context = new EntityDataContext())
                {
                    StringData = await Task.Run(() => Context.Settings.Where(p => p.Key == "FieldUniqueCodes").FirstOrDefault()?.Data);
                }
                List<Field> Fields = StringData != null ? new Tools().DeserializeFromStringXml<List<Field>>(StringData) : new List<Field>();
                ViewBag.Fields = Fields.Where(p => p.IsEnabled == true).Select(p => new VM_Field { Id = p.Id, Name = p.Name, Type = p.Type, IsRequired = p.IsRequired }).ToList();

                ViewBag.Action = "CreateMultiple";

                return View(new VM_UniqueCode { FillZero = 24, NewEPCs = 1 });
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateMultiple(VM_UniqueCode Model)
        {
            try
            {
                using (EntityDataContext Context = new EntityDataContext())
                {

                    string StringData = await Task.Run(() => Context.Settings.Where(p => p.Key == "FieldUniqueCodes").FirstOrDefault()?.Data);
                    List<Field> Fields = StringData != null ? new Tools().DeserializeFromStringXml<List<Field>>(StringData) : new List<Field>();
                    ViewBag.Fields = Fields.Where(p => p.IsEnabled == true).Select(p => new VM_Field { Id = p.Id, Name = p.Name, Type = p.Type, IsRequired = p.IsRequired }).ToList();
                    ViewBag.Action = "CreateMultiple";

                    if (Model.NewEPCs < 1)
                    {
                        ModelState.AddModelError("NewEPCs", "Se requiere un valor mayor que 1.");
                        return View(Model);
                    }

                    if (Model.FillZero < 1)
                    {
                        ModelState.AddModelError("FillZero", "Se requiere un valor mayor que 1.");
                        return View(Model);
                    }

                    if (Fields.Count > 0)
                    {

                        List<PropertyInfo> Properties = typeof(VM_UniqueCode).GetProperties().Where(p => p.Name.Contains("Field")).OrderBy(p => p.Name).ToList();

                        foreach (PropertyInfo PI in Properties)
                        {

                            Field F = Fields.Where(p => p.Id == PI.Name).First();
                            if (PI.GetValue(Model) == null && F.IsRequired == true && F.IsEnabled == true)
                            {
                                ModelState.AddModelError(F.Id, "El campo " + F.Name + " es obligatorio.");
                            }

                        }
                    }

                    if (!ModelState.IsValid)
                    {
                        return View(Model);
                    }

                    if (Model.DecimalIncrement)
                    {
                        bool Result = int.TryParse(Model.EPC, out int Test);
                        if (Result == false)
                        {
                            ModelState.AddModelError(string.Empty, "EPC " + Model.EPC + " no tiene formato decimal.");
                            return View(Model);
                        }
                    }


                    int Tmp;
                    for (int i = 0; i < Model.NewEPCs; i++)
                    {

                        if (i != 0)
                        {
                            if (Model.DecimalIncrement)
                            {
                                Tmp = Convert.ToInt32(Model.EPC);
                                Model.EPC = (Tmp + 1).ToString().PadLeft(Model.FillZero, '0');
                            }
                            else
                            {
                                Tmp = int.Parse(Model.EPC, System.Globalization.NumberStyles.HexNumber);
                                Model.EPC = (Tmp + 1).ToString("X").PadLeft(Model.FillZero, '0');
                            }
                        }
                        else
                        {
                            Model.EPC = Model.EPC.ToUpper().PadLeft(Model.FillZero, '0');
                        }


                        //Chequea largo 
                        if (Model.FillZero < Model.EPC.Length)
                        {
                            ModelState.AddModelError(string.Empty, "EPC " + Model.EPC + " es más extenso que el relleno de ceros permitido.");
                            return View(Model);
                        }

                        int Qty = await Task.Run(() => Context.UniqueCodes.Where(p => p.EPC == Model.EPC).Count());

                        if (Qty > 0)
                        {
                            if (Model.NewEPCs == 1)
                            {
                                ModelState.AddModelError("EPC", "Este EPC ya se encuentra ingresado.");
                            }
                            else
                            {
                                ModelState.AddModelError(string.Empty, "EPC " + Model.EPC + " contenido en la secuencia de generación ya se encuentra ingresado.");
                            }
                            return View(Model);
                        }

                        UniqueCodes UC = new UniqueCodes
                        {
                            EPC = Model.EPC,
                            FieldString01 = Model.FieldString01,
                            FieldString02 = Model.FieldString02,
                            FieldString03 = Model.FieldString03,
                            FieldString04 = Model.FieldString04,
                            FieldString05 = Model.FieldString05,
                            FieldString06 = Model.FieldString06,
                            FieldString07 = Model.FieldString07,
                            FieldString08 = Model.FieldString08,
                            FieldString09 = Model.FieldString09,
                            FieldString10 = Model.FieldString10,
                            FieldString11 = Model.FieldString11,
                            FieldString12 = Model.FieldString12,
                            FieldString13 = Model.FieldString13,
                            FieldString14 = Model.FieldString14,
                            FieldString15 = Model.FieldString15,
                            FieldString16 = Model.FieldString16,
                            FieldString17 = Model.FieldString17,
                            FieldString18 = Model.FieldString18,
                            FieldString19 = Model.FieldString19,
                            FieldString20 = Model.FieldString20,
                            FieldInt01 = Model.FieldInt01,
                            FieldInt02 = Model.FieldInt02,
                            FieldInt03 = Model.FieldInt03,
                            FieldInt04 = Model.FieldInt04,
                            FieldInt05 = Model.FieldInt05,
                            FieldDecimal01 = Model.FieldDecimal01,
                            FieldDecimal02 = Model.FieldDecimal02,
                            FieldDecimal03 = Model.FieldDecimal03,
                            FieldDecimal04 = Model.FieldDecimal04,
                            FieldDecimal05 = Model.FieldDecimal05,
                            FieldDateTime01 = Model.FieldDateTime01,
                            FieldDateTime02 = Model.FieldDateTime02,
                            FieldDateTime03 = Model.FieldDateTime03,
                            FieldDateTime04 = Model.FieldDateTime04,
                            FieldDateTime05 = Model.FieldDateTime05,
                            FieldBool01 = Model.FieldBool01,
                            FieldBool02 = Model.FieldBool02,
                            FieldBool03 = Model.FieldBool03,
                            FieldBool04 = Model.FieldBool04,
                            FieldBool05 = Model.FieldBool05
                        };

                        Context.UniqueCodes.Add(UC);
                    }

                    await Context.SaveChangesAsync();

                }

                return RedirectToAction("Index");
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }









        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Edit(int Id)
        {
            try
            {
                string StringData;
                VM_UniqueCode VM_UC = new VM_UniqueCode();
                using (EntityDataContext Context = new EntityDataContext())
                {
                    StringData = await Task.Run(() => Context.Settings.Where(p => p.Key == "FieldUniqueCodes").FirstOrDefault()?.Data);

                    VM_UC = await Task.Run(() => Context.UniqueCodes
                    .Where(p => p.ID == Id)
                    .Select(p => new VM_UniqueCode
                    {
                        Id = p.ID,
                        EPC = p.EPC,
                        FieldString01 = p.FieldString01,
                        FieldString02 = p.FieldString02,
                        FieldString03 = p.FieldString03,
                        FieldString04 = p.FieldString04,
                        FieldString05 = p.FieldString05,
                        FieldString06 = p.FieldString06,
                        FieldString07 = p.FieldString07,
                        FieldString08 = p.FieldString08,
                        FieldString09 = p.FieldString09,
                        FieldString10 = p.FieldString10,
                        FieldString11 = p.FieldString11,
                        FieldString12 = p.FieldString12,
                        FieldString13 = p.FieldString13,
                        FieldString14 = p.FieldString14,
                        FieldString15 = p.FieldString15,
                        FieldString16 = p.FieldString16,
                        FieldString17 = p.FieldString17,
                        FieldString18 = p.FieldString18,
                        FieldString19 = p.FieldString19,
                        FieldString20 = p.FieldString20,
                        FieldInt01 = p.FieldInt01,
                        FieldInt02 = p.FieldInt02,
                        FieldInt03 = p.FieldInt03,
                        FieldInt04 = p.FieldInt04,
                        FieldInt05 = p.FieldInt05,
                        FieldDecimal01 = p.FieldDecimal01,
                        FieldDecimal02 = p.FieldDecimal02,
                        FieldDecimal03 = p.FieldDecimal03,
                        FieldDecimal04 = p.FieldDecimal04,
                        FieldDecimal05 = p.FieldDecimal05,
                        FieldDateTime01 = p.FieldDateTime01,
                        FieldDateTime02 = p.FieldDateTime02,
                        FieldDateTime03 = p.FieldDateTime03,
                        FieldDateTime04 = p.FieldDateTime04,
                        FieldDateTime05 = p.FieldDateTime05,
                        FieldBool01 = p.FieldBool01,
                        FieldBool02 = p.FieldBool02,
                        FieldBool03 = p.FieldBool03,
                        FieldBool04 = p.FieldBool04,
                        FieldBool05 = p.FieldBool05,
                        CurrentLocation = p.CurrentLocation,
                        isEnabled = p.IsEnable
                    }).First());
                }

                string result = null;

                if (StringData != null)
                {
                    byte[] decodedBytes = Convert.FromBase64String(StringData);
                    result = new SecurityHelper().Unzip(decodedBytes);
                }

                List<Field> Fields = StringData != null ? new Tools().DeserializeFromStringXml<List<Field>>(result) : new List<Field>();
                ViewBag.Fields = Fields.Where(p => p.IsEnabled == true).Select(p => new VM_Field { Id = p.Id, Name = p.Name, Type = p.Type, IsRequired = p.IsRequired }).ToList();
                ViewBag.Action = "Edit";
                return View(VM_UC);
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Edit(VM_UniqueCode Model)
        {
            try
            {
                using (EntityDataContext Context = new EntityDataContext())
                {
                    string StringData = await Task.Run(() => Context.Settings.Where(p => p.Key == "FieldUniqueCodes").FirstOrDefault()?.Data);
                    string result = null;

                    if (StringData != null)
                    {
                        byte[] decodedBytes = Convert.FromBase64String(StringData);
                        result = new SecurityHelper().Unzip(decodedBytes);
                    }


                    List<Field> Fields = StringData != null ? new Tools().DeserializeFromStringXml<List<Field>>(result) : new List<Field>();
                    ViewBag.Fields = Fields.Where(p => p.IsEnabled == true).Select(p => new VM_Field { Id = p.Id, Name = p.Name, Type = p.Type, IsRequired = p.IsRequired }).ToList();
                    ViewBag.Action = "Edit";


                    List<PropertyInfo> Properties = typeof(VM_UniqueCode).GetProperties().Where(p => p.Name.Contains("Field")).OrderBy(p => p.Name).ToList();

                    foreach (PropertyInfo PI in Properties)
                    {
                        Field F = Fields.Where(p => p.Id == PI.Name).FirstOrDefault();
                        if (F != null && PI.GetValue(Model) == null && F.IsRequired == true && F.IsEnabled == true)
                        {
                            ModelState.AddModelError(F.Id, "El campo " + F.Name + " es obligatorio.");
                        }
                    }

                    if (!ModelState.IsValid)
                    {
                        return View(Model);
                    }

                    UniqueCodes UC = await Task.Run(() => Context.UniqueCodes.Where(p => p.ID == Model.Id).First());

                    UC.EPC = Model.EPC;
                    UC.CurrentLocation = Model.CurrentLocation;
                    UC.FieldString01 = Model.FieldString01;
                    UC.FieldString02 = Model.FieldString02;
                    UC.FieldString03 = Model.FieldString03;
                    UC.FieldString04 = Model.FieldString04;
                    UC.FieldString05 = Model.FieldString05;
                    UC.FieldString06 = Model.FieldString06;
                    UC.FieldString07 = Model.FieldString07;
                    UC.FieldString08 = Model.FieldString08;
                    UC.FieldString09 = Model.FieldString09;
                    UC.FieldString10 = Model.FieldString10;
                    UC.FieldString11 = Model.FieldString11;
                    UC.FieldString12 = Model.FieldString12;
                    UC.FieldString13 = Model.FieldString13;
                    UC.FieldString14 = Model.FieldString14;
                    UC.FieldString15 = Model.FieldString15;
                    UC.FieldString16 = Model.FieldString16;
                    UC.FieldString17 = Model.FieldString17;
                    UC.FieldString18 = Model.FieldString18;
                    UC.FieldString19 = Model.FieldString19;
                    UC.FieldString20 = Model.FieldString20;
                    UC.FieldInt01 = Model.FieldInt01;
                    UC.FieldInt02 = Model.FieldInt02;
                    UC.FieldInt03 = Model.FieldInt03;
                    UC.FieldInt04 = Model.FieldInt04;
                    UC.FieldInt05 = Model.FieldInt05;
                    UC.FieldDecimal01 = Model.FieldDecimal01;
                    UC.FieldDecimal02 = Model.FieldDecimal02;
                    UC.FieldDecimal03 = Model.FieldDecimal03;
                    UC.FieldDecimal04 = Model.FieldDecimal04;
                    UC.FieldDecimal05 = Model.FieldDecimal05;
                    UC.FieldDateTime01 = Model.FieldDateTime01;
                    UC.FieldDateTime02 = Model.FieldDateTime02;
                    UC.FieldDateTime03 = Model.FieldDateTime03;
                    UC.FieldDateTime04 = Model.FieldDateTime04;
                    UC.FieldDateTime05 = Model.FieldDateTime05;
                    UC.FieldBool01 = Model.FieldBool01;
                    UC.FieldBool02 = Model.FieldBool02;
                    UC.FieldBool03 = Model.FieldBool03;
                    UC.FieldBool04 = Model.FieldBool04;
                    UC.FieldBool05 = Model.FieldBool05;
                    UC.IsEnable = Model.isEnabled;

                    int Qty = await Task.Run(() => Context.UniqueCodes.Where(p => p.EPC == UC.EPC && p.ID != Model.Id).Count());

                    if (Qty > 0)
                    {
                        ModelState.AddModelError("EPC", "Este EPC ya se encuentra ingresado.");
                        return View(Model);
                    }

                    //Context.UniqueCodes.Add(UC);
                    await Context.SaveChangesAsync();
                }


                return RedirectToAction("Index");
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }

        }


        [Authorize(Roles = "Admin")]
        public JsonResult Delete(int Id)
        {
            try
            {
                using (EntityDataContext db = new EntityDataContext())
                {
                    UniqueCodes uc = db.UniqueCodes.First(p => p.ID == Id);

                    db.UniqueCodes.Remove(uc);

                    db.SaveChanges();
                }

                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
                Console.WriteLine(ex.Message);
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }


        public async Task<ActionResult> DownloadXlsx()
        {
            try
            {
                List<UniqueCodes> uniqueCodes = new List<UniqueCodes>();
                List<VM_Field> Fields = new List<VM_Field>();

                using (EntityDataContext db = new EntityDataContext())
                {
                    db.Database.CommandTimeout = 60 * 5; // 5 mins time out

                    string stringData = db.Settings.Where(p => p.Key == "FieldUniqueCodes").FirstOrDefault()?.Data;
                    string result = null;

                    if (stringData != null)
                    {
                        byte[] decodedBytes = Convert.FromBase64String(stringData);
                        result = new SecurityHelper().Unzip(decodedBytes);
                    }

                    List<Field> FieldsData = stringData != null ? new Tools().DeserializeFromStringXml<List<Field>>(result) : new List<Field>();
                    
                    Fields = FieldsData
                        .Where(w => w.IsEnabled == true && w.IsVisibleOnGrid == true)
                        .Select(s => new VM_Field
                        {
                            Id = s.Id,
                            Name = s.Name,
                            Type = s.Type,
                            IsRequired = s.IsRequired
                        }).ToList();


                    uniqueCodes = await Task.Run(() => db.UniqueCodes
                    .OrderBy(o => o.ID)
                    .ToList());
                }


                // Creación de libro de Excel
                var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Códigos RFID");


                // Headers
                int column = 1;
                int row = 1;

                List<VM_Field> headers = new List<VM_Field>();

                headers.AddRange(Fields.Where(w => w.Id.Contains("String")));
                headers.AddRange(Fields.Where(w => w.Id.Contains("Int")));
                headers.AddRange(Fields.Where(w => w.Id.Contains("Decimal")));
                headers.AddRange(Fields.Where(w => w.Id.Contains("DateTime")));
                headers.AddRange(Fields.Where(w => w.Id.Contains("Bool")));

                worksheet.Cell(row, column).Value = "EPC";
                column++;
                worksheet.Cell(row, column).Value = "Ubicación actual";
                column++;

                foreach (VM_Field F in headers)
                {
                    if (F.Name != null)
                    {
                        worksheet.Cell(row, column).Value = F.Name;
                    }
                    else
                    {
                        worksheet.Cell(row, column).Value = "";
                    }
                        column++;
                }

                
                worksheet.Cell(row, column).Value = "Fecha de creación";
                column++;
                worksheet.Cell(row, column).Value = "EPC Habilitado";
                row++;


                #region OLD Version
                //foreach (VM_Field F in FieldString)
                //{
                //    if (F.Id.Equals("FieldString01")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString02")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString03")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString04")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString05")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString06")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString07")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString08")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString09")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString10")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString11")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString12")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString13")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString14")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString15")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString16")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString17")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString18")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString19")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldString20")) worksheet.Cell(row, column).Value = F.Name;

                //    column++;
                //}

                //foreach (VM_Field F in FieldInt)
                //{
                //    if (F.Id.Equals("FieldInt01")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldInt02")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldInt03")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldInt04")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldInt05")) worksheet.Cell(row, column).Value = F.Name;

                //    column++;
                //}

                //foreach (VM_Field F in FieldDecimal)
                //{
                //    if (F.Id.Equals("FieldDecimal01")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldDecimal02")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldDecimal03")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldDecimal04")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldDecimal05")) worksheet.Cell(row, column).Value = F.Name;

                //    column++;
                //}

                //foreach (VM_Field F in FieldDateTime)
                //{
                //    if (F.Id.Equals("FieldDateTime01")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldDateTime02")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldDateTime03")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldDateTime04")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldDateTime05")) worksheet.Cell(row, column).Value = F.Name;

                //    column++;
                //}

                //foreach (VM_Field F in FieldBool)
                //{
                //    if (F.Id.Equals("FieldBool01")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldBool02")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldBool03")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldBool04")) worksheet.Cell(row, column).Value = F.Name;
                //    else if (F.Id.Equals("FieldBool05")) worksheet.Cell(row, column).Value = F.Name;

                //    column++;
                //}
                #endregion


                // Fill Data
                foreach (UniqueCodes uc in uniqueCodes)
                {
                    column = 1; // Reset the column value

                    worksheet.Cell(row, column).Value = uc.EPC;
                    column++;
                    worksheet.Cell(row, column).Value = uc.CurrentLocation;
                    column++;

                    for (int col = 0; col < headers.Count(); col++)
                    {
                        #region FieldString

                        if (headers[col].Id == "FieldString01")
                            if (uc.FieldString01 != null) worksheet.Cell(row, column).Value = uc.FieldString01;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString02")
                            if (uc.FieldString02 != null) worksheet.Cell(row, column).Value = uc.FieldString02;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString03")
                            if (uc.FieldString03 != null) worksheet.Cell(row, column).Value = uc.FieldString03;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString04")
                            if (uc.FieldString04 != null) worksheet.Cell(row, column).Value = uc.FieldString04;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString05")
                            if (uc.FieldString05 != null) worksheet.Cell(row, column).Value = uc.FieldString05;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString06")
                            if (uc.FieldString06 != null) worksheet.Cell(row, column).Value = uc.FieldString06;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString07")
                            if (uc.FieldString07 != null) worksheet.Cell(row, column).Value = uc.FieldString07;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString08")
                            if (uc.FieldString08 != null) worksheet.Cell(row, column).Value = uc.FieldString08;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString09")
                            if (uc.FieldString09 != null) worksheet.Cell(row, column).Value = uc.FieldString09;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString10")
                            if (uc.FieldString10 != null) worksheet.Cell(row, column).Value = uc.FieldString10;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString11")
                            if (uc.FieldString11 != null) worksheet.Cell(row, column).Value = uc.FieldString11;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString12")
                            if (uc.FieldString12 != null) worksheet.Cell(row, column).Value = uc.FieldString12;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString13")
                            if (uc.FieldString13 != null) worksheet.Cell(row, column).Value = uc.FieldString13;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString14")
                            if (uc.FieldString14 != null) worksheet.Cell(row, column).Value = uc.FieldString14;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString15")
                            if (uc.FieldString15 != null) worksheet.Cell(row, column).Value = uc.FieldString15;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString16")
                            if (uc.FieldString16 != null) worksheet.Cell(row, column).Value = uc.FieldString16;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString17")
                            if (uc.FieldString17 != null) worksheet.Cell(row, column).Value = uc.FieldString17;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString18")
                            if (uc.FieldString18 != null) worksheet.Cell(row, column).Value = uc.FieldString18;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString19")
                            if (uc.FieldString19 != null) worksheet.Cell(row, column).Value = uc.FieldString19;
                            else worksheet.Cell(row, column).Value = "";
                        
                        else if (headers[col].Id == "FieldString20")
                            if (uc.FieldString20 != null) worksheet.Cell(row, column).Value = uc.FieldString20;
                            else worksheet.Cell(row, column).Value = "";

                        #endregion

                        #region FieldInt

                        else if (headers[col].Id == "FieldInt01")
                            if (uc.FieldInt01 != null) worksheet.Cell(row, column).Value = uc.FieldInt01;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldInt02")
                            if (uc.FieldInt02 != null) worksheet.Cell(row, column).Value = uc.FieldInt02;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldInt03")
                            if (uc.FieldInt03 != null) worksheet.Cell(row, column).Value = uc.FieldInt03;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldInt04")
                            if (uc.FieldInt04 != null) worksheet.Cell(row, column).Value = uc.FieldInt04;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldInt05")
                            if (uc.FieldInt05 != null) worksheet.Cell(row, column).Value = uc.FieldInt05;
                            else worksheet.Cell(row, column).Value = "";

                        #endregion

                        #region FieldDecimal

                        else if (headers[col].Id == "FieldDecimal01")
                            if (uc.FieldDecimal01 != null) worksheet.Cell(row, column).Value = uc.FieldDecimal01;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDecimal02")
                            if (uc.FieldDecimal02 != null) worksheet.Cell(row, column).Value = uc.FieldDecimal02;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDecimal03")
                            if (uc.FieldDecimal03 != null) worksheet.Cell(row, column).Value = uc.FieldDecimal03;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDecimal04")
                            if (uc.FieldDecimal04 != null) worksheet.Cell(row, column).Value = uc.FieldDecimal04;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDecimal05")
                            if (uc.FieldDecimal05 != null) worksheet.Cell(row, column).Value = uc.FieldDecimal05;
                            else worksheet.Cell(row, column).Value = "";

                        #endregion

                        #region FieldDateTime

                        else if (headers[col].Id == "FieldDateTime01")
                            if (uc.FieldDateTime01 != null) worksheet.Cell(row, column).Value = uc.FieldDateTime01;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDateTime02")
                            if (uc.FieldDateTime02 != null) worksheet.Cell(row, column).Value = uc.FieldDateTime02;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDateTime03")
                            if (uc.FieldDateTime03 != null) worksheet.Cell(row, column).Value = uc.FieldDateTime03;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDateTime04")
                            if (uc.FieldDateTime04 != null) worksheet.Cell(row, column).Value = uc.FieldDateTime04;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDateTime05")
                            if (uc.FieldDateTime05 != null) worksheet.Cell(row, column).Value = uc.FieldDateTime05;
                            else worksheet.Cell(row, column).Value = "";

                        #endregion

                        #region FieldBool

                        else if (headers[col].Id == "FieldBool01")
                            if (uc.FieldBool01 != null) worksheet.Cell(row, column).Value = uc.FieldBool01.ToString();
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldBool02")
                            if (uc.FieldBool02 != null) worksheet.Cell(row, column).Value = uc.FieldBool02.ToString();
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldBool03")
                            if (uc.FieldBool03 != null) worksheet.Cell(row, column).Value = uc.FieldBool03.ToString();
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldBool04")
                            if (uc.FieldBool04 != null) worksheet.Cell(row, column).Value = uc.FieldBool04.ToString();
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldBool05")
                            if (uc.FieldBool05 != null) worksheet.Cell(row, column).Value = uc.FieldBool05.ToString();
                            else worksheet.Cell(row, column).Value = "";

                        #endregion

                        column++;
                    }

                    
                    worksheet.Cell(row, column).Value = uc.SystemCreationDate;
                    column++;
                    worksheet.Cell(row, column).Value = uc.IsEnable.ToString();
                    row++;
                }


                // Save Excel file in a MemoryStream
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    workbook.SaveAs(memoryStream);

                    //Create FileResult object to download
                    var fileResult = new FileContentResult(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    fileResult.FileDownloadName = "Códigos RFID.xlsx";

                    return fileResult;
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
                return RedirectToAction("Index", "Error", new { ex.Message });
            }
        }
    }
}