using ClosedXML.Excel;
using DAL.SqlServer.DataBase;
using DocumentFormat.OpenXml.Bibliography;
using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebSite.Helpers;
using WebSite.Models;
using WebSite.Models.Inventory;

namespace WebSite.Controllers
{
    [Authorize]
    public class InventoryController : Controller
    {
        // GET: Inventory
        public async Task<ActionResult> Index()
        {
            try
            {
                EntityDataContext Context = new EntityDataContext();

                return await Task.Run(() => View(GetInventories(Context)));
            }
            catch (Exception ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
                return RedirectToAction("Index", "Error", new { ex.Message });
            }
        }

        private IQueryable<VM_Inventory> GetInventories(EntityDataContext db)
        {
            try
            {
                IQueryable<VM_Inventory> inventories = db.Inventories
                    .Select(s => new VM_Inventory
                    {
                        ID = s.ID,
                        InventoryName = s.InventoryName,
                        LocationName = s.Locations.LocationName,
                        ReadQty = s.InventoryDetails.Count(),
                        SystemCreationDate = s.SystemCreationDate
                    }).OrderByDescending(o => o.ID);

                return inventories;
            }
            catch (Exception ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
                throw ex;
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> EditInventory(int inventoryId)
        {
            try
            {
                VM_InventoryEdit inventory = new VM_InventoryEdit();
                
                using (EntityDataContext db = new EntityDataContext())
                {
                    inventory = await Task.Run(() => db.Inventories
                        .Where(w => w.ID == inventoryId)
                        .Include(i => i.Locations)
                        .Select(s => new VM_InventoryEdit
                        {
                            ID = s.ID,
                            InventoryName = s.InventoryName,
                            LocationID = int.Parse(s.Location_Id)
                        }).FirstOrDefault());

                    inventory.locationList = await Task.Run(() => db.Locations.ToList());
                }

                return View(inventory);
            }
            catch (Exception ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
                return RedirectToAction("Index", "Error", new { ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> EditInventory(VM_InventoryEdit model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                using (EntityDataContext db = new EntityDataContext())
                {
                    Inventories inventory = await Task.Run(() => db.Inventories.Where(w => w.ID == model.ID).FirstOrDefault());

                    inventory.InventoryName = model.InventoryName;
                    inventory.Location_Id = model.LocationID.ToString();

                    await db.SaveChangesAsync();
                }

                return RedirectToAction("index");
            }
            catch (Exception ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
                return RedirectToAction("Index", "Error", new { ex.Message });
            }
        }

        public async Task<ActionResult> InventoryDetail(int inventoryID)
        {
            try
            {
                EntityDataContext Context = new EntityDataContext();

                string StringData = Context.Settings.Where(p => p.Key == "FieldUniqueCodes").FirstOrDefault()?.Data;
                string result = null;

                if (StringData != null)
                {
                    byte[] decodedBytes = Convert.FromBase64String(StringData);
                    result = new SecurityHelper().Unzip(decodedBytes);
                }

                List<Field> Fields = StringData != null ? new Tools().DeserializeFromStringXml<List<Field>>(result) : new List<Field>();
                ViewBag.Fields = Fields.Where(p => p.IsEnabled == true && p.IsVisibleOnGrid == true).Select(p => new VM_Field { Id = p.Id, Name = p.Name, Type = p.Type, IsRequired = p.IsRequired }).ToList();
                ViewBag.InventoryID = inventoryID;
                ViewBag.InventoryName = Context.Inventories.Where(w => w.ID == inventoryID).FirstOrDefault().InventoryName;

                return await Task.Run(() => View(GetInventoryDetail(Context, inventoryID)));
            }
            catch (Exception ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
                return RedirectToAction("Index", "Error", new { ex.Message });
            }
        }

        private IQueryable<VM_InventoryDetail> GetInventoryDetail(EntityDataContext db, int inventoryID)
        {
            try
            {
                IQueryable<VM_InventoryDetail> inventoryDetails = db.InventoryDetails
                    .Include(i => i.UniqueCodes)
                    .Where(w => w.Inventory_Id == inventoryID)
                    .Select(s => new VM_InventoryDetail
                    {
                        ID = s.ID,
                        EPC = s.UniqueCodes.EPC,
                        inventoryLocation = s.Inventories.Locations.LocationName,
                        currentLocation = s.UniqueCodes.CurrentLocation,

                        FieldString01 = s.UniqueCodes.FieldString01,
                        FieldString02 = s.UniqueCodes.FieldString02,
                        FieldString03 = s.UniqueCodes.FieldString03,
                        FieldString04 = s.UniqueCodes.FieldString04,
                        FieldString05 = s.UniqueCodes.FieldString05,
                        FieldString06 = s.UniqueCodes.FieldString06,
                        FieldString07 = s.UniqueCodes.FieldString07,
                        FieldString08 = s.UniqueCodes.FieldString08,
                        FieldString09 = s.UniqueCodes.FieldString09,
                        FieldString10 = s.UniqueCodes.FieldString10,
                        FieldString11 = s.UniqueCodes.FieldString11,
                        FieldString12 = s.UniqueCodes.FieldString12,
                        FieldString13 = s.UniqueCodes.FieldString13,
                        FieldString14 = s.UniqueCodes.FieldString14,
                        FieldString15 = s.UniqueCodes.FieldString15,
                        FieldString16 = s.UniqueCodes.FieldString16,
                        FieldString17 = s.UniqueCodes.FieldString17,
                        FieldString18 = s.UniqueCodes.FieldString18,
                        FieldString19 = s.UniqueCodes.FieldString19,
                        FieldString20 = s.UniqueCodes.FieldString20,

                        FieldInt01 = s.UniqueCodes.FieldInt01,
                        FieldInt02 = s.UniqueCodes.FieldInt02,
                        FieldInt03 = s.UniqueCodes.FieldInt03,
                        FieldInt04 = s.UniqueCodes.FieldInt04,
                        FieldInt05 = s.UniqueCodes.FieldInt05,

                        FieldDecimal01 = s.UniqueCodes.FieldDecimal01,
                        FieldDecimal02 = s.UniqueCodes.FieldDecimal02,
                        FieldDecimal03 = s.UniqueCodes.FieldDecimal03,
                        FieldDecimal04 = s.UniqueCodes.FieldDecimal04,
                        FieldDecimal05 = s.UniqueCodes.FieldDecimal05,

                        FieldDateTime01 = s.UniqueCodes.FieldDateTime01,
                        FieldDateTime02 = s.UniqueCodes.FieldDateTime02,
                        FieldDateTime03 = s.UniqueCodes.FieldDateTime03,
                        FieldDateTime04 = s.UniqueCodes.FieldDateTime04,
                        FieldDateTime05 = s.UniqueCodes.FieldDateTime05,

                        FieldBool01 = s.UniqueCodes.FieldBool01,
                        FieldBool02 = s.UniqueCodes.FieldBool02,
                        FieldBool03 = s.UniqueCodes.FieldBool03,
                        FieldBool04 = s.UniqueCodes.FieldBool04,
                        FieldBool05 = s.UniqueCodes.FieldBool05,

                    }).OrderBy(o => o.ID);

                return inventoryDetails;
            }
            catch (Exception ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
                throw ex;
            }
        }

        public async Task<ActionResult> DownloadInventories()
        {
            try
            {
                List<XLSX_Inventory> inventories = new List<XLSX_Inventory>();

                using (EntityDataContext db = new EntityDataContext())
                {
                    db.Database.CommandTimeout = 60 * 5; // 5 mins time out

                    inventories = await Task.Run(() => db.Inventories
                    .OrderByDescending(o => o.ID)
                    .Select(s => new XLSX_Inventory
                    {
                        ID = s.ID,
                        InventoryName = s.InventoryName,
                        LocationName = s.InventoryName,
                        ReadQty = s.InventoryDetails.Count(),
                        SystemCreationDate = DateTime.Now,
                    }).ToList());
                }


                // Creación de libro de Excel
                var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Inventarios");


                // Headers
                int column = 1;
                int row = 1;

                var type = typeof(XLSX_Inventory);
                var properties = type.GetProperties();

                for (int i = 0; i < properties.Length; i++)
                {
                    worksheet.Cell(row, column).Value = properties[i].GetCustomAttribute<DisplayAttribute>().Name;
                    column++;
                }

                row++;


                // Fill Data
                foreach (XLSX_Inventory inventory in inventories)
                {
                    column = 1; // Reset the column value

                    for (int col = 0; col < properties.Length; col++)
                    {
                        if (properties[col].GetValue(inventory) != null)
                        {
                            worksheet.Cell(row, column).Value = properties[col].GetValue(inventory).ToString();
                        }
                        else
                        {
                            worksheet.Cell(row, column).Value = "";
                        }
                        column++;
                    }

                    row++;
                }


                // Save Excel file in a MemoryStream
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    workbook.SaveAs(memoryStream);

                    //Create FileResult object to download
                    var fileResult = new FileContentResult(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    fileResult.FileDownloadName = "Inventarios " + DateTime.UtcNow.ToShortDateString() + ".xlsx";

                    return fileResult;
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
                return RedirectToAction("Index", "Error", new { ex.Message });

            }
        }

        public async Task<ActionResult> DownloadInventoryDetails(int inventoryID)
        {
            try
            {
                List<InventoryDetails> inventoryDetail = new List<InventoryDetails>();
                List<VM_Field> Fields = new List<VM_Field>();
                string inventoryName = "";
                string inventoryLocation = "";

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


                    inventoryDetail = await Task.Run(() => db.InventoryDetails
                    .Include(i => i.UniqueCodes)
                    .Where(w => w.Inventory_Id == inventoryID)
                    .OrderBy(o => o.ID)
                    .ToList());

                    inventoryName = await Task.Run(() => db.Inventories.Where(w => w.ID == inventoryID).FirstOrDefault().InventoryName);

                    inventoryLocation = await Task.Run(() => db.Inventories.Where(w => w.ID == inventoryID).FirstOrDefault().Locations.LocationName);
                }


                // Creación de libro de Excel
                var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add(inventoryName);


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
                worksheet.Cell(row, column).Value = "Ubicación de inventario";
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
                row++;


                // Fill Data
                foreach (InventoryDetails tag in inventoryDetail)
                {
                    column = 1; // Reset the column value

                    worksheet.Cell(row, column).Value = tag.UniqueCodes.EPC;
                    column++;
                    worksheet.Cell(row, column).Value = inventoryLocation;
                    column++;
                    worksheet.Cell(row, column).Value = tag.UniqueCodes.CurrentLocation;
                    column++;

                    for (int col = 0; col < headers.Count(); col++)
                    {
                        #region FieldString

                        if (headers[col].Id == "FieldString01")
                            if (tag.UniqueCodes.FieldString01 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString01;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString02")
                            if (tag.UniqueCodes.FieldString02 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString02;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString03")
                            if (tag.UniqueCodes.FieldString03 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString03;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString04")
                            if (tag.UniqueCodes.FieldString04 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString04;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString05")
                            if (tag.UniqueCodes.FieldString05 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString05;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString06")
                            if (tag.UniqueCodes.FieldString06 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString06;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString07")
                            if (tag.UniqueCodes.FieldString07 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString07;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString08")
                            if (tag.UniqueCodes.FieldString08 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString08;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString09")
                            if (tag.UniqueCodes.FieldString09 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString09;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString10")
                            if (tag.UniqueCodes.FieldString10 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString10;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString11")
                            if (tag.UniqueCodes.FieldString11 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString11;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString12")
                            if (tag.UniqueCodes.FieldString12 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString12;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString13")
                            if (tag.UniqueCodes.FieldString13 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString13;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString14")
                            if (tag.UniqueCodes.FieldString14 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString14;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString15")
                            if (tag.UniqueCodes.FieldString15 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString15;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString16")
                            if (tag.UniqueCodes.FieldString16 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString16;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString17")
                            if (tag.UniqueCodes.FieldString17 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString17;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString18")
                            if (tag.UniqueCodes.FieldString18 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString18;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString19")
                            if (tag.UniqueCodes.FieldString19 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString19;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldString20")
                            if (tag.UniqueCodes.FieldString20 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldString20;
                            else worksheet.Cell(row, column).Value = "";

                        #endregion

                        #region FieldInt

                        else if (headers[col].Id == "FieldInt01")
                            if (tag.UniqueCodes.FieldInt01 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldInt01;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldInt02")
                            if (tag.UniqueCodes.FieldInt02 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldInt02;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldInt03")
                            if (tag.UniqueCodes.FieldInt03 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldInt03;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldInt04")
                            if (tag.UniqueCodes.FieldInt04 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldInt04;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldInt05")
                            if (tag.UniqueCodes.FieldInt05 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldInt05;
                            else worksheet.Cell(row, column).Value = "";

                        #endregion

                        #region FieldDecimal

                        else if (headers[col].Id == "FieldDecimal01")
                            if (tag.UniqueCodes.FieldDecimal01 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldDecimal01;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDecimal02")
                            if (tag.UniqueCodes.FieldDecimal02 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldDecimal02;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDecimal03")
                            if (tag.UniqueCodes.FieldDecimal03 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldDecimal03;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDecimal04")
                            if (tag.UniqueCodes.FieldDecimal04 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldDecimal04;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDecimal05")
                            if (tag.UniqueCodes.FieldDecimal05 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldDecimal05;
                            else worksheet.Cell(row, column).Value = "";

                        #endregion

                        #region FieldDateTime

                        else if (headers[col].Id == "FieldDateTime01")
                            if (tag.UniqueCodes.FieldDateTime01 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldDateTime01;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDateTime02")
                            if (tag.UniqueCodes.FieldDateTime02 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldDateTime02;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDateTime03")
                            if (tag.UniqueCodes.FieldDateTime03 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldDateTime03;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDateTime04")
                            if (tag.UniqueCodes.FieldDateTime04 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldDateTime04;
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldDateTime05")
                            if (tag.UniqueCodes.FieldDateTime05 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldDateTime05;
                            else worksheet.Cell(row, column).Value = "";

                        #endregion

                        #region FieldBool

                        else if (headers[col].Id == "FieldBool01")
                            if (tag.UniqueCodes.FieldBool01 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldBool01.ToString();
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldBool02")
                            if (tag.UniqueCodes.FieldBool02 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldBool02.ToString();
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldBool03")
                            if (tag.UniqueCodes.FieldBool03 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldBool03.ToString();
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldBool04")
                            if (tag.UniqueCodes.FieldBool04 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldBool04.ToString();
                            else worksheet.Cell(row, column).Value = "";

                        else if (headers[col].Id == "FieldBool05")
                            if (tag.UniqueCodes.FieldBool05 != null) worksheet.Cell(row, column).Value = tag.UniqueCodes.FieldBool05.ToString();
                            else worksheet.Cell(row, column).Value = "";

                        #endregion

                        column++;
                    }

                    worksheet.Cell(row, column).Value = tag.UniqueCodes.SystemCreationDate;
                    row++;
                }


                // Save Excel file in a MemoryStream
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    workbook.SaveAs(memoryStream);

                    //Create FileResult object to download
                    var fileResult = new FileContentResult(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    fileResult.FileDownloadName = "Inventario "+ inventoryName +".xlsx";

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