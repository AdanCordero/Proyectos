using DAL.SqlServer.DataBase;
using Quartz.Util;
using Shared;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using WebAPI.Models.Synchronizer;

namespace WebAPI.SyncMaestros
{
    public class Synchronizer : IDisposable
    {
        //private int IntervalUpdate;
        //int VariableTesting = 0;


        public Synchronizer()
        {
            //try
            //{

            //}
            //catch (Exception Ex)
            //{
            //    Logger.LogException(System.Reflection.MethodBase.GetCurrentMethod().Name, Ex);
            //}
        }

        public void Dispose()
        {
            //throw new NotImplementedException();
        }

        public async Task Execute()
        {
            try
            {
                Logger.Log("Sincronizador", "Iniciando sincronización");

                string URL = "https://apisantaelena.com:8099/api/execute";
                string param = "?" + "IdAPI=";
                var API_Key_Warehouses = "uQPuLKm1MvqW3S4Ue18KHpbaXgSOCbDAfGx4wXXj";
                var API_Key_Products = "HI5Aw5tdk6wkycPAbBLXCyTD0ZcdhPfRWC3CfyIZ";
                var API_Key_Providers = "AG4VuAZBnTsWcIFG8btaOT23UNPGkxlDK3bPLhyR";

                string param_warehouses = "12";
                string param_products = "9";
                string param_providers = "14";

                HttpClient client_1 = new HttpClient();
                HttpClient client_2 = new HttpClient();
                HttpClient client_3 = new HttpClient();

                client_1.DefaultRequestHeaders.Add("x-api-key", API_Key_Warehouses);
                client_2.DefaultRequestHeaders.Add("x-api-key", API_Key_Products);
                client_3.DefaultRequestHeaders.Add("x-api-key", API_Key_Providers);

                string warehouses_response = await client_1.GetStringAsync(URL + param + param_warehouses);
                string products_response = await client_2.GetStringAsync(URL + param + param_products);
                string providers_response = await client_3.GetStringAsync(URL + param + param_providers);

                DTO_Warehouse warehouses = JsonSerializer.Deserialize<DTO_Warehouse>(warehouses_response);
                DTO_Product products = JsonSerializer.Deserialize<DTO_Product>(products_response);
                DTO_Providers providers = JsonSerializer.Deserialize<DTO_Providers>(providers_response);


                //Implementar codigo de sincronización.
                using (EntityDataContext db = new EntityDataContext())
                {
                    DateTime currentDate = DateTime.Now;


                    // Sincronización de almacenes
                    try
                    {
                        Logger.Log("Sincronizador", "Sincronizando almacenes");
                        foreach (Warehouse warehouse in warehouses.data)
                        {
                            Locations location = db.Locations.Where(w => w.ID == warehouse.InventLocationId).FirstOrDefault();

                            if (location != null)
                            {
                                location.LocationName = warehouse.NAME;
                                location.LastUpdateDate = currentDate;

                                db.SaveChanges();
                            }
                            else
                            {
                                location = new Locations();

                                location.ID = warehouse.InventLocationId;
                                location.LocationName = warehouse.NAME;
                                location.SystemCreationDate = currentDate;

                                db.Locations.Add(location);
                                db.SaveChanges();
                            }
                        }

                        Logger.Log("Sincronizador", "Almacenes sincronizados");
                    }
                    catch (Exception ex)
                    {
                        Logger.LogException("Sincronizador", ex);
                        Logger.Log("Sincronizador", ex.Message);
                    }


                    // Sincronización de productos
                    try
                    {

                        Logger.Log("Sincronizador", "Sincronizando productos");
                        foreach (Product item in products.data)
                        {
                            Products product = db.Products.Where(w => w.ID == item.ITEMID).FirstOrDefault();

                            if (product != null)
                            {
                                product.Name = item.NAME;
                                product.Unit_ID = item.UNITID;
                                product.LastUpdateDate = currentDate;

                                db.SaveChanges();
                            }
                            else
                            {
                                product = new Products();

                                product.ID = item.ITEMID;
                                product.Name = item.NAME;
                                product.Unit_ID = item.UNITID;
                                product.SystemCreationDate = currentDate;
                                product.IsEnable = true;

                                db.Products.Add(product);
                                db.SaveChanges();
                            }
                        }

                        Logger.Log("Sincronizador", "Productos sincronizados");
                    }
                    catch (Exception ex)
                    {
                        Logger.LogException("Sincronizador", ex);
                        Logger.Log("Sincronizador", ex.Message);
                    }


                    // Sincronización de proveedores
                    try
                    {

                        Logger.Log("Sincronizador", "Sincronizando productos");
                        foreach (Provider item in providers.data)
                        {
                            #region Parche momentaneo, borrar después
                            // Parche momentaneo mientras agregan código de cliente a todos los proveedores
                            if (item.OrgNumber != "001")
                            {
                                continue;
                            }
                            #endregion

                            
                            Providers provider = db.Providers.Where(w => w.Code == item.OrgNumber).FirstOrDefault();

                            if (provider != null)
                            {
                                provider.Company = item.Empresa;
                                provider.RUT = item.AccountNum;
                                provider.Name = item.Name;
                                provider.LastUpdateDate = currentDate;

                                db.SaveChanges();
                            }
                            else
                            {
                                provider = new Providers();

                                provider.Code = item.OrgNumber;
                                provider.RUT = item.AccountNum;
                                provider.Name = item.Name;
                                provider.Company = item.Empresa;
                                provider.SystemCreationDate = currentDate;

                                db.Providers.Add(provider);
                                db.SaveChanges();
                            }
                        }

                        Logger.Log("Sincronizador", "Productos sincronizados");
                    }
                    catch (Exception ex)
                    {
                        Logger.LogException("Sincronizador", ex);
                        Logger.Log("Sincronizador", ex.Message);
                    }
                }
            }
            catch (Exception Ex)
            {
                Logger.LogException("Sincronizador", Ex);
                Logger.Log("Sincronizador", Ex.Message);
            }
        }
    }
}