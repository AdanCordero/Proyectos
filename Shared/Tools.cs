using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Shared
{
    public class Tools
    {
        public static string MachineName { get { return Environment.MachineName; } }
        public static string UserName { get { return Environment.UserName; } }

        //public List<Log> GetLog<T>(List<T> LogObject, EnumLogSource Source, string AddSysObs, string GroupKey = null) where T : AbstractEntity
        //{
        //    try
        //    {
        //        AddSysObs = AddSysObs == "" || AddSysObs == null ? "" : " | " + AddSysObs;
        //        List<Log> Logs = LogObject.Select(p => new Log
        //        {
        //            //ObjectSourceId = p.Id,
        //            //ObjectSourceType = p.GetType().ToString(),
        //            //LogSource_Id = (int)Source,
        //            SystemObservations = "Machine = " + MachineName + " | OsUser = " + UserName + AddSysObs,
        //            GroupKey = GroupKey
        //        }).ToList();
        //        return Logs;
        //    }
        //    catch (Exception Ex)
        //    {
        //        throw Ex;
        //    }
        //}

        //public List<Log> GetLog<T>(List<T> LogObject, EnumLogSource Source, string GroupKey = null) where T : AbstractEntity
        //{
        //    try
        //    {
        //        return GetLog(LogObject, Source, "", GroupKey);
        //    }
        //    catch (Exception Ex)
        //    {
        //        throw Ex;
        //    }
        //}

        //public Log GetLog<T>(T LogObject, EnumLogSource Source, string AddSysObs, string GroupKey = null) where T : AbstractEntity
        //{
        //    try
        //    {
        //        AddSysObs = AddSysObs == "" || AddSysObs == null ? "" : " | " + AddSysObs;
        //        Log NewLog = new Log
        //        {
        //            //ObjectSourceId = LogObject.Id,
        //            //ObjectSourceType = LogObject.GetType().ToString(),
        //            //LogSource_Id = (int)Source,
        //            SystemObservations = "Machine = " + MachineName + " | OsUser = " + UserName + AddSysObs,
        //            GroupKey = GroupKey
        //        };
        //        return NewLog;
        //    }
        //    catch (Exception Ex)
        //    {
        //        throw Ex;
        //    }
        //}

        //public Log GetLog<T>(T LogObject, EnumLogSource Source, string GroupKey = null) where T : AbstractEntity
        //{
        //    try
        //    {
        //        return GetLog(LogObject, Source, "", GroupKey);
        //    }
        //    catch (Exception Ex)
        //    {
        //        throw Ex;
        //    }
        //}



        public T DeserializeFromStringXml<T>(string StringXML)
        {

            try
            {
                string XmlSerializado = StringXML;

                XmlSerializer XmlSerz = new XmlSerializer(typeof(T));

                using (StringReader XtrReader = new StringReader(XmlSerializado))
                {
                    object Obj = XmlSerz.Deserialize(XtrReader);
                    return (T)Obj;
                }
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }

        public string SerializeToXml(object obj)
        {
            try
            {
                StringWriter strWriter = new StringWriter();
                XmlSerializer serializer = new XmlSerializer(obj.GetType());

                serializer.Serialize(strWriter, obj);
                string resultXml = strWriter.ToString();
                strWriter.Close();

                return resultXml;
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }

        //public static object GetValueByName<T>(this T thisObject, string propertyName)
        //{
        //    PropertyInfo prop = typeof(T).GetProperty(propertyName);
        //    return prop.GetValue(thisObject);

        //}



        //public static Expression<Func<T, object>> GetPropertySelector<T>(string propertyName)
        //{
        //    var arg = Expression.Parameter(typeof(T), "x");
        //    var property = Expression.Property(arg, propertyName);
        //    //return the property as object
        //    var conv = Expression.Convert(property, typeof(object));
        //    var exp = Expression.Lambda<Func<T, object>>(conv, new ParameterExpression[] { arg });
        //    return exp;
        //}



        //public static Func<T, T> DynamicFilter<T>(string Fields = "")
        //{
        //    try
        //    {
        //        string[] EntityFields;
        //        if (Fields == "")
        //            // get Properties of the T
        //            EntityFields = typeof(T).GetProperties().Select(propertyInfo => propertyInfo.Name).ToArray();
        //        else
        //            EntityFields = Fields.Split(',');

        //        // input parameter "o"
        //        var xParameter = Expression.Parameter(typeof(T), "o");

        //        // new statement "new Data()"
        //        var xNew = Expression.New(typeof(T));

        //        // create initializers
        //        var bindings = EntityFields.Select(o => o.Trim())
        //            .Select(o =>
        //            {

        //                // property "Field1"
        //                var mi = typeof(T).GetProperty(o);

        //                // original value "o.Field1"
        //                var xOriginal = Expression.Property(xParameter, mi);

        //                // set value "Field1 = o.Field1"
        //                return Expression.Bind(mi, xOriginal);
        //            }
        //        );

        //        // initialization "new Data { Field1 = o.Field1, Field2 = o.Field2 }"
        //        var xInit = Expression.MemberInit(xNew, bindings);

        //        // expression "o => new Data { Field1 = o.Field1, Field2 = o.Field2 }"
        //        var lambda = Expression.Lambda<Func<T, T>>(xInit, xParameter);

        //        // compile to Func<Data, Data>
        //        return lambda.Compile();
        //    }
        //    catch (Exception Ex)
        //    {
        //        throw Ex;
        //    }
        //}

    }

}
