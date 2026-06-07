using DAL_interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace API
{
    public static class Cash
    {
        public static YZ_Entities.Volunteer? CurrentVolunteer { get; set; }

        public static IcallDal GetCallByConfig( IConfiguration _config)
        {
            string dalName = _config["DalSettings:VolunteerDal"];
            string assemblyName = _config["DalSettings:DalAssemblyName"];

            //קריאה מהקובץ הקונפיגורציה כדי לקבל את שם המחלקה הרצויה
            //שם המחלקה כולל גם את  שם מרחב-השמות ==namespace+class 
          //  string dalName = System.Configuration.ConfigurationManager.AppSettings["CallDal"] ?? throw new Exception("dal not found in config file");
          //  string assemblyName = System.Configuration.ConfigurationManager.AppSettings["DalAssemblyName"] ?? throw new Exception("assembly not found in config file");

            dalName += $", {assemblyName}";
            string assemblyFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"{assemblyName}.dll");
            //האופרטור ?? מאפשר להציב ערך אחר אם הערך שלפני ?? הוא ריק
            //string dalName = ConfigurationManager.AppSettings["dal"] ?? "";   
            //if (dalName == string.Empty) return;
            Assembly a = Assembly.LoadFrom(assemblyFullPath);
            Type type = Type.GetType(dalName) ?? throw new Exception("No suitable data type found.");
            //יוצרת אוביקט לפי משתנה טיפוס שקיבלנו
            IcallDal dalOb = (IcallDal)Activator.CreateInstance(type);
            //אפשר גם לעשות את זה באמצעות המחרוזת, בלי המשתנה type  
            //    IDAL ob = (IDAL)Activator.CreateInstance(Assembly.GetCallingAssembly().FullName, dalName);

            return dalOb;
            //הולכת לקונפיגורציה ומחזירה את האוביקט המתאים
        }
            public static IVolunteerDal GetVolunteerByConfig(IConfiguration _config)
            {
            string dalName = _config["DalSettings:VolunteerDal"];
            string assemblyName = _config["DalSettings:DalAssemblyName"];

            
                dalName += $", {assemblyName}";
                string assemblyFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"{assemblyName}.dll");

                Assembly a = Assembly.LoadFrom(assemblyFullPath);
                Type type = Type.GetType(dalName) ?? throw new Exception("No suitable data type found.");
                IVolunteerDal dalOb = (IVolunteerDal)Activator.CreateInstance(type);

                return dalOb;
            }
       
        public static ICategoryDal GetCategoryByConfig( IConfiguration  _config )
        {
            string dalName = _config["DalSettings:VolunteerDal"];
            string assemblyName = _config["DalSettings:DalAssemblyName"];

          //  string dalName = System.Configuration.ConfigurationManager.AppSettings["CategoryDal"] ?? throw new Exception("dal not found in config file");
          //  string assemblyName = System.Configuration.ConfigurationManager.AppSettings["DalAssemblyName"] ?? throw new Exception("assembly not found in config file");

            dalName += $", {assemblyName}";
            string assemblyFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"{assemblyName}.dll");
            Assembly a = Assembly.LoadFrom(assemblyFullPath);
            Type type = Type.GetType(dalName) ?? throw new Exception("No suitable data type found.");
            ICategoryDal dalOb = (ICategoryDal)Activator.CreateInstance(type);

            return dalOb;
            //הולכת לקונפיגורציה ומחזירה את האוביקט המתאים
        }
    }
}
