using WebSite.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;

namespace WebSite
{
    public class Utils
    {
        public List<Field> VM_FS_ToField(VM_FieldSettings VMF)
        {
            try
            {
                List<Field> Fields = new List<Field>();
                PropertyInfo[] Properties = typeof(VM_FieldSettings).GetProperties().Where(p=>p.Name.Contains("Field")).OrderBy(p=>p.Name).ToArray();

                for (int i = 0; i < Properties.Length; i += 4)
                {
                    Field F = new Field();
                    F.Id = Properties[i].Name.Split('_')[0];
                    F.IsEnabled = (bool)Properties[i].GetValue(VMF);
                    F.IsRequired = (bool)Properties[i + 1].GetValue(VMF);
                    F.IsVisibleOnGrid = (bool)Properties[i + 2].GetValue(VMF);
                    F.Name = (string)Properties[i + 3].GetValue(VMF);

                    if (Properties[i].Name.Contains("FieldString"))
                    {
                        F.Type = typeof(string).ToString();
                    }
                    else if (Properties[i].Name.Contains("FieldInt"))
                    {
                        F.Type = typeof(int?).ToString();
                    }
                    else if (Properties[i].Name.Contains("FieldDecimal"))
                    {
                        F.Type = typeof(decimal?).ToString();
                    }
                    else if (Properties[i].Name.Contains("FieldDateTime"))
                    {
                        F.Type = typeof(DateTime?).ToString();
                    }
                    else if (Properties[i].Name.Contains("FieldBool"))
                    {
                        F.Type = typeof(bool?).ToString();
                    }
                    else
                    {
                        throw new Exception("Propiedades inválidas");
                    }

                    Fields.Add(F);

                }

                return Fields;
            }
            catch (Exception Ex)
            {
                throw Ex;
            }

        }

        public VM_FieldSettings  FieldsToVM_FS(List<Field> Fields)
        {
            try
            {
                PropertyInfo[] Properties = typeof(VM_FieldSettings).GetProperties().Where(p => p.Name.Contains("Field")).OrderBy(p => p.Name).ToArray();

                VM_FieldSettings FS = new VM_FieldSettings();

                for (int i = 0; i < Properties.Length; i += 4)
                {
                    string Id = Properties[i].Name.Split('_')[0];
                    Field Fld = Fields.FirstOrDefault(p => p.Id == Id);
                    if (Fld == null) continue;

                    Properties[i].SetValue(FS, Convert.ChangeType(Fld.IsEnabled, Properties[i].PropertyType), null);
                    Properties[i+1].SetValue(FS, Convert.ChangeType(Fld.IsRequired, Properties[i+1].PropertyType), null);
                    Properties[i+2].SetValue(FS, Convert.ChangeType(Fld.IsVisibleOnGrid, Properties[i+2].PropertyType), null);
                    Properties[i+3].SetValue(FS, Convert.ChangeType(Fld.Name, Properties[i+3].PropertyType), null);
                }


                return FS;
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }







    }
}