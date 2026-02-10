using DAL.SqlServer.DataBase;
using WebSite.Models;
using WebSite.Models.File;
using Shared;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.WebPages;
using ClosedXML.Excel;
using Microsoft.AspNet.Identity;
using System.ComponentModel.DataAnnotations;

namespace WebSite.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SyncController : Controller
    {
        private const string V = "";

        //Statics for Enrollment
        private static List<VM_EnrollmentBadResults> globalResultEnrollment;
        private static int globalEnrollmentQty = 0;

        //Satics for Inventory
        private static List<VM_InventoryBadResults> globalResultInventory;
        private static int globalInventoryQty = 0;

        //Static for Override
        private static List<VM_OverrideEPC> globalAvoidedEPCs;


        // GET: Sync
        public ActionResult Index()
        {
            return View();
        }


        public Dictionary<int, string> getHeader(string[] values)
        {
            List<ModelFile> ModelList = new List<ModelFile>();
            ModelFile modelFile = new ModelFile();
            Dictionary<int, string> header = new Dictionary<int, string>();

            int count = 0;
                foreach (var Attri2 in values)
                {
                    header.Add(count, Attri2);

                    count++;
                }
            return header;
        }




        #region Modelo Enrolado
        // Modelo para la importación de Enrolado
        public List<ModelFile> GetModelFiles(HttpPostedFileBase files)
        {
            Dictionary<int, string> header;
            List<ModelFile> modelFiles = new List<ModelFile>();
            using (StreamReader csvreader = new StreamReader(files.InputStream,Encoding.Default,true))
            {
                bool headerExtracted = false;
                while (!csvreader.EndOfStream)
                {
                    var line = csvreader.ReadLine();
                    var values = line.Split(';');
                    int contadordecolumnas = values.Length;
                    if (!headerExtracted)
                    {
                        header = getHeader(values);
                        headerExtracted = true;
                    }
                    else
                    {
                        ModelFile mf = new ModelFile();

                        mf.PartNumber = values[0];
                        mf.Supplier_ID = Int32.Parse(values[1]);
                        mf.ProductCategory_ID = Int32.Parse(values[2]);
                        mf.Material = values[3];
                        mf.Description = values[4];
                        mf.Model = values[5];

                        modelFiles.Add(mf);
                    }
                }
            }
            return modelFiles;
        }
        #endregion


        #region Modelo Inventario
        // Modelo para la importación de Inventario
        public List<InventoryFile> GetModelFilesInventory(HttpPostedFileBase files)
        {
            Dictionary<int, string> header;
            List<InventoryFile> InventoryFiles = new List<InventoryFile>();
            using (StreamReader csvreader = new StreamReader(files.InputStream, Encoding.Default, true))
            {
                bool fl = true;
                while (!csvreader.EndOfStream)
                {
                    var line = csvreader.ReadLine();
                    var values = line.Split(';');
                    int contadordecolumnas = values.Length;
                    if (fl)
                    {
                        fl = false;
                        header = getHeader(values);
                        string StringData;
                        using (EntityDataContext Context = new EntityDataContext())
                        {
                            StringData = Context.Settings.FirstOrDefault(p => p.Key == "FieldUniqueCodes")?.Data;
                        }
                        int conta = 0;
                        List<Field> Fields = StringData != null ? new Tools().DeserializeFromStringXml<List<Field>>(StringData) : new List<Field>();
                        foreach (Field field in Fields)
                        {
                            if (field.Id.Contains("FieldString"))
                            {
                                if (conta == 1 || conta == 3 || conta == 4)
                                {

                                }
                                else
                                {
                                    field.Name = header[conta];
                                }
                            }

                        }
                    }
                    else
                    {
                        InventoryFile Ifile = new InventoryFile();

                        Ifile.TagID = values[0];
                        Ifile.ReadTime = values[1].AsDateTime();
                        Ifile.InventoryName = values[2];
                        Ifile.Location = values[3];
                        Ifile.PrendaID = values[4];
                        Ifile.State = values[5];

                        InventoryFiles.Add(Ifile);

                    }
                }
            }
            return InventoryFiles;
        }
        #endregion


        #region Subir Inventario
        // Importación de Inventario
        [HttpPost]
        public ActionResult Subir(HttpPostedFileBase files)
        {
            try
            {
                List<VM_InventoryBadResults> Results = new List<VM_InventoryBadResults>();
                int IdInventario = 0;
                int cantInventariados = 0;

                List<InventoryFile> inventoryFiles = GetModelFilesInventory(files);
                using (EntityDataContext e = new EntityDataContext())
                {
                    using (var transact = e.Database.BeginTransaction())
                    {
                        try
                        {
                            foreach (InventoryFile inventory in inventoryFiles)
                            {
                                UniqueCodes uq = e.UniqueCodes.Where(p => p.EPC == inventory.TagID).FirstOrDefault();
                                IdInventario += 1;

                                if (uq == null || uq.EPC.Count() == 0)
                                {
                                    // CONTEO DE TAGS NO INGRESADOS
                                    Results.Add(new VM_InventoryBadResults()
                                    {
                                        ID = IdInventario,
                                        EPC = inventory.TagID
                                    });
                                }
                                else
                                {
                                    // EL INVENTARIO CAE AQUÍ

                                    if (inventory.State.ToUpper().Equals("TRUE"))
                                    {
                                        Logs log = new Logs();

                                        log.EPC = inventory.TagID;
                                        log.ReaderName = "PDA";
                                        log.ReaderAntenna = "0";
                                        log.InventoryName = inventory.InventoryName;
                                        //log.SystemCreationDate = inventory.ReadTime;
                                        log.Location = inventory.Location;

                                        e.Logs.Add(log);

                                        cantInventariados += 1;
                                    }
                                    else
                                    {
                                        Results.Add(new VM_InventoryBadResults()
                                        {
                                            ID = IdInventario,
                                            EPC = inventory.TagID
                                        });
                                    }
                                }
                            }

                            e.SaveChanges();
                            transact.Commit();

                        }
                        catch (Exception Ex)
                        {
                            transact.Rollback();
                            Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                            return RedirectToAction("Index", "Error", new { Ex.Message });
                        }
                    }
                }
                globalResultInventory = Results;
                globalInventoryQty = cantInventariados;
                return RedirectToAction("InventoryResult", "Sync");
                //return RedirectToAction("Index");
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }
        #endregion


        #region Subir Enrolado
        //[HttpPost]
        //public ActionResult SubirEnrolado(HttpPostedFileBase files)
        //{
        //    try
        //    {
        //        List<ModelFile> modelFiles = GetModelFiles(files);
        //        List<VM_EnrollmentBadResults> noEnrolados = new List<VM_EnrollmentBadResults>();
        //        DateTime datetimeNow = DateTime.Now;
        //        int IdEnrolado = 0;
        //        int CantEnrolados = 0;

        //        using (EntityDataContext e = new EntityDataContext())
        //        {
        //            using (var transact = e.Database.BeginTransaction())
        //            {
        //                try
        //                {
        //                    foreach (ModelFile model in modelFiles)
        //                    {
        //                        //Product
        //                        Products product = e.Products.Where(p => p.PartNumber == model.PartNumber).FirstOrDefault();

        //                        IdEnrolado += 1;
                                
        //                        if (product == null)
        //                        {
        //                            Products newProduct = new Products();

        //                            newProduct.PartNumber = model.PartNumber;
        //                            newProduct.Supplier_ID = model.Supplier_ID;
        //                            newProduct.ProductCategories_ID = model.ProductCategory_ID;
        //                            newProduct.Material = model.Material;
        //                            newProduct.Description = model.Description;
        //                            newProduct.Model = model.Model;
        //                            newProduct.SystemCreationDate = datetimeNow;
        //                            newProduct.IsEnable = true;

        //                            e.Products.Add(newProduct);

        //                            CantEnrolados++;
        //                        }
        //                        else
        //                        {
        //                            //EL EPC YA EXISTE
        //                            noEnrolados.Add(new VM_EnrollmentBadResults
        //                            {
        //                                ID = IdEnrolado,
        //                                PartNumber = model.PartNumber,
        //                                Description = model.Description
        //                            });
        //                        }
        //                    }
        //                    e.SaveChanges();
        //                    transact.Commit();
        //                }
        //                catch (Exception Ex)
        //                {
        //                    transact.Rollback();
        //                    //Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
        //                    return RedirectToAction("Index", "Error", new { Ex.Message });
        //                }
        //            }
        //        }

        //        globalResultEnrollment = noEnrolados;
        //        globalEnrollmentQty = CantEnrolados;

        //        return RedirectToAction("EnrollmentResult", "Sync");
        //    }
        //    catch (Exception Ex)
        //    {
        //        Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
        //        return RedirectToAction("Index", "Error", new { Ex.Message });
        //    }
        //}
        #endregion


        #region Resultados de Enrolamiento
        [HttpGet]
        public ActionResult EnrollmentResult()
        {
            try
            {
                List<VM_EnrollmentBadResults> Results = globalResultEnrollment;

                if (Results == null || Results.Count() == 0)
                {
                    Results = new List<VM_EnrollmentBadResults>();
                }

                ViewBag.Results = Results;
                ViewBag.cantEnrolados = globalEnrollmentQty;

                return View();
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }
        #endregion


        #region Resultados de Inventario
        [HttpGet]
        public ActionResult InventoryResult()
        {
            try
            {
                List<VM_InventoryBadResults> Results = globalResultInventory;

                if (Results == null || Results.Count() == 0)
                {
                    Results = new List<VM_InventoryBadResults>();
                }

                ViewBag.Results = Results;
                ViewBag.cantInventario = globalInventoryQty;
                return View();
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }
        #endregion


        #region Descarga de Inventario
        public ActionResult InventoryToCSV()
        {
            try
            {
                string header = "ID;" + "EPC";

                var builder = new StringBuilder();
                builder.AppendLine(header);

                foreach (var result in globalResultInventory)
                {
                    builder.AppendLine($"{result.ID};" + $"{result.EPC}");
                }

                string dt = DateTime.Now.ToString("dd/MM/yyyy").Replace('-', '/');

                return File(Encoding.Default.GetBytes(builder.ToString()), "Text/csv", "Tags no inventariados " + dt + ".csv");
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }
        #endregion


        #region Descarga de Enrolamiento
        public ActionResult EnrollmentToCSV()
        {
            try
            {
                string header = "ID;" + "PartNumber;" + "Descripción";

                var builder = new StringBuilder();
                builder.AppendLine(header);

                foreach (var result in globalResultEnrollment)
                {
                    builder.AppendLine($"{result.ID};" + $"{result.PartNumber};" + $"{result.Description}");
                }

                string dt = DateTime.Now.ToString("dd/MM/yyyy").Replace('-', '/');

                return File(Encoding.Default.GetBytes(builder.ToString()), "Text/csv", "Productos no ingresados " + dt + ".csv");
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }
        #endregion


        #region Sobreescribir EPC
        //public  async Task<ActionResult> OverrideEPC(HttpPostedFileBase files)
        //{
        //    try
        //    {
        //        List<VM_OverrideEPC> NewEPCList = GetOverrideEPCModel(files);
        //        List<VM_UpdatedEPCs> updatedEPCsList = new List<VM_UpdatedEPCs>();
        //        List<VM_OverrideEPC> avoidedEPCsList = new List<VM_OverrideEPC>();

        //        int updatedEPCs = 0;
        //        int avoidedEPCs = 0;

        //        using (EntityDataContext db = new EntityDataContext())
        //        {
        //            foreach (VM_OverrideEPC row in NewEPCList)
        //            {
        //                UniqueCodes UC = await Task.Run(() => db.UniqueCodes.Where(p => p.EPC == row.EPC && p.IsEnable == true).FirstOrDefault());
        //                Products product = await Task.Run(() => db.Products.Where(w => w.PartNumber == row.ProductID).FirstOrDefault());

        //                if (UC != null)
        //                {
        //                    if (UC.PartNumber != row.ProductID)
        //                    {
        //                        if (product != null)
        //                        {
        //                            UC.PartNumber = row.ProductID;
        //                            updatedEPCs++;
        //                        }
        //                        else
        //                        {
        //                            avoidedEPCs++;
        //                            avoidedEPCsList.Add(row);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        avoidedEPCs++;
        //                        avoidedEPCsList.Add(row);
        //                    }
        //                }
        //                else
        //                {
        //                    avoidedEPCs++;
        //                    avoidedEPCsList.Add(row);
        //                }

        //            }
                    
        //            await db.SaveChangesAsync();
        //        }

        //        ViewBag.UpdatedEPCs = updatedEPCs;
        //        ViewBag.AvoidedEPCs = avoidedEPCs;
        //        ViewBag.AvoidedEPCsList = avoidedEPCsList;

        //        globalAvoidedEPCs = avoidedEPCsList;

        //        return View();
        //    }
        //    catch (Exception Ex)
        //    {
        //        Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
        //        return RedirectToAction("Index", "Error", new { Ex.Message });
        //    }
        //}
        #endregion


        public List<VM_OverrideEPC> GetOverrideEPCModel(HttpPostedFileBase files)
        {
            List<VM_OverrideEPC> results = new List<VM_OverrideEPC>();

            try
            {
                Dictionary<int, string> headers;
                using (StreamReader csvreader = new StreamReader(files.InputStream, Encoding.Default, true))
                {
                    bool headerExtracted = false;

                    while (!csvreader.EndOfStream)
                    {
                        var line = csvreader.ReadLine();
                        var values = line.Split(';');
                        int columnCount = values.Length;

                        if (!headerExtracted)
                        {
                            headers = getHeader(values);
                            headerExtracted = true;
                        }
                        else
                        {
                            if (!values[0].Equals("") && !values[1].Equals(""))
                            {
                                VM_OverrideEPC model = new VM_OverrideEPC();

                                model.EPC = values[0];
                                model.ProductID = values[1];

                                results.Add(model);
                            }
                        }
                    }
                }
                return results;
            }
            catch (Exception ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
                return results;
            }
        }


        public ActionResult DownloadAvoidedEPCs()
        {
            try
            {
                string header = "EPC;" + "Product_ID";

                var builder = new StringBuilder();
                builder.AppendLine(header);

                foreach (var result in globalAvoidedEPCs)
                {
                    builder.AppendLine($"{result.EPC};" + $"{result.ProductID}");
                }

                string dt = DateTime.Now.ToString("dd/MM/yyyy").Replace('-', '/');

                return File(Encoding.Default.GetBytes(builder.ToString()), "Text/csv", "Tags no modificados " + dt + ".csv");
            }
            catch (Exception Ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
                return RedirectToAction("Index", "Error", new { Ex.Message });
            }
        }


        #region Descarga de archivos
        //public ActionResult downloadFile()
        //{
        //    try
        //    {
        //        List<VM_Container> vm;
        //        using (EntityDataContext Context = new EntityDataContext())
        //        {
        //            vm = Context.UniqueCodes.Join(Context.Products, Uq => Uq.PartNumber, P => P.PartNumber, (Uq, P) => new { Uq, P })
        //                .Select(x => new VM_Container() 
        //                { 
        //                    tagID = x.Uq.EPC, 
        //                    Product_ID = x.P.PartNumber, 
        //                    Description = x.P.Description,

        //                }).ToList();
        //        }
        //        var csv = new StringBuilder();
        //        string header = "EPC;Code;Description";
        //        csv.AppendLine(header);
        //        vm.ForEach(line =>
        //        {
        //            String res = "";
        //            res =
        //            line.tagID + ";" +
        //            line.Product_ID + ";" +
        //            line.Description;

        //            csv.AppendLine(res);
        //        });

        //        byte[] buffer = Encoding.UTF8.GetBytes(csv.ToString());

        //        return File(buffer, System.Net.Mime.MediaTypeNames.Application.Octet, "Maestro PDA.csv");

        //    }

        //    catch (Exception Ex)
        //    {
        //        Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
        //        throw Ex;
        //    }
        //}
        #endregion


        public ActionResult TemplateEnrollment()
        {
            try
            {
                List<XLSX_ProductTemplate> template = new List<XLSX_ProductTemplate>();

                // Creación de libro de Excel
                var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Productos");

                // Headers
                var type = typeof(XLSX_ProductTemplate);
                var properties = type.GetProperties();

                for (int i = 0; i < properties.Length; i++)
                {
                    worksheet.Cell(1, i + 1).Value = properties[i].GetCustomAttribute<DisplayAttribute>().Name;
                }

                // Fill Data
                for (int row = 0; row < template.Count; row++)
                {
                    for (int col = 0; col < properties.Length; col++)
                    {
                        if (properties[col].GetValue(template[row]) != null)
                        {
                            worksheet.Cell(row + 2, col + 1).Value = properties[col].GetValue(template[row]).ToString();
                        }
                        else
                        {
                            worksheet.Cell(row + 2, col + 1).Value = "";
                        }
                        //worksheet.Cell(row + 2, col + 1).Value = properties[col].GetValue(template[row]).ToString();
                    }
                }

                // Save Excel file in a MemoryStream
                using (var memoryStream = new System.IO.MemoryStream())
                {
                    workbook.SaveAs(memoryStream);

                    //Create FileResult object to download
                    var fileResult = new FileContentResult(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    fileResult.FileDownloadName = "Plantilla de productos.xlsx";

                    return fileResult;
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, ex);
                return RedirectToAction("Index", "Error", new { ex.Message });
            }
        }


        #region Sincronizar Inventario (OLD)
        //[HttpPost]
        //public ActionResult Subir(HttpPostedFileBase files)
        //{
        //    List<Log> MasterTagsList = new List<Log>();
        //    Log log = new Log();
        //    using (StreamReader csvreader = new StreamReader(files.InputStream))
        //    {

        //        while (!csvreader.EndOfStream)
        //        {
        //            log = new Log();
        //            var line = csvreader.ReadLine();

        //            var values = line.Split(';');
        //            log.EPC = values[0];
        //            log.ReaderHost = "Internal";
        //            MasterTagsList.Add(log);
        //        }

        //    }
        //    using (EntityDataContext e = new EntityDataContext())
        //    {
        //        e.Logs.AddRange(MasterTagsList);
        //        e.SaveChanges();
        //    }



        //    return RedirectToAction("Index");
        //}
        #endregion
    }
}