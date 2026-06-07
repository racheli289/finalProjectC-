using DAL_interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using YZ_Entities;

namespace XML_DAL
{
    public class XMLVolunteerDal : IVolunteerDal
    {
        string filePath;
        const string dirPath = "../../../../xmlData";

        public XMLVolunteerDal()
        {
            filePath = $"{dirPath}/Volunteers.xml";
        }
        public bool AddVolunteer(Volunteer v)
        {
            try
            {
                XDocument xDocument;
                XElement xVolList;

                // אם הקובץ קיים – טוענים אותו
                if (File.Exists(filePath))
                {
                    xDocument = XDocument.Load(filePath);
                    xVolList = xDocument.Root;
                }
                else
                {
                    // יצירת קובץ חדש
                    xVolList = new XElement("VolunteersList");
                    xDocument = new XDocument(xVolList);
                }

                // יצירת אלמנט מתנדב חדש
                XElement newVolunteer = new XElement("Volunteer",
                    new XElement("IdVolunteer", v.IdVolunteer),
                    new XElement("FullName", v.FullName),
                    new XElement("IdentityNumber", v.IdentityNumber),
                    new XElement("PhoneNumber", v.PhoneNumber),
                    new XElement("Email", v.Email),
                    new XElement("Password", v.Password),
                    new XElement("Adress", v.Adress),
                    new XElement("Latitude", v.Latitude),
                    new XElement("Longitude", v.Longitude),
                    new XElement("RoleType", v.RoleType),
                    new XElement("MaximumDistance", v.MaximumDistance),
                    new XElement("distance_Type", v.distance_Type)
                );

                // הוספת המתנדב לרשימה
                xVolList.Add(newVolunteer);

                // יצירת תיקייה אם לא קיימת
                if (!Directory.Exists(dirPath))
                    Directory.CreateDirectory(dirPath);

                // שמירת הקובץ
                xDocument.Save(filePath);

                return true;
            }
            catch
            {
                throw;
            }
        }

        public bool DeleteVolanteer(Volunteer v)
        {
            throw new NotImplementedException();

        }

        public Volunteer GetVolunteerByID(int volunteerID)
        {
            if (!File.Exists(filePath))
                return null;

            XDocument xDocument = XDocument.Load(filePath);

            XElement element = xDocument.Root
                .Elements("Volunteer")
                .FirstOrDefault(v => (int)v.Element("IdVolunteer") == volunteerID);

            if (element == null)
                return null;

            Volunteer vol = new Volunteer();

            vol.IdVolunteer = int.Parse(element.Element("IdVolunteer").Value);
            vol.FullName = element.Element("FullName").Value;
            vol.IdentityNumber = element.Element("IdentityNumber").Value;
            vol.PhoneNumber = element.Element("PhoneNumber").Value;
            vol.Email = element.Element("Email").Value;
            vol.Password = element.Element("Password").Value;
            vol.Adress = element.Element("Adress").Value;
            vol.Latitude = double.Parse(element.Element("Latitude").Value);
            vol.Longitude = double.Parse(element.Element("Longitude").Value);
            vol.RoleType = (RoleType)Enum.Parse(typeof(RoleType), element.Element("RoleType").Value);
            vol.MaximumDistance = int.Parse(element.Element("MaximumDistance").Value);
            vol.distance_Type = (Distance_type)Enum.Parse(typeof(Distance_type), element.Element("distance_Type").Value);

            return vol;
        }

        public Volunteer Authenticate(Volunteer v)
        {
            if (!File.Exists("Volunteers.xml"))
                return null;
         XDocument xDocument = XDocument.Load(filePath);
         XElement volE = xDocument.Root.Element("Volunteer");
            
            Volunteer vol= new Volunteer();
            vol.IdVolunteer = int.Parse(volE.Element("IdVolunteer").Value);
            vol.FullName = volE.Element("FullName").Value;
            vol.IdentityNumber= volE.Element("IdentityNumber").Value;
            vol.PhoneNumber= volE.Element("PhoneNumber").Value;
            vol.Email= volE.Element("Email").Value;
            vol.Password= volE.Element("Password").Value;
            vol.Adress= volE.Element("Password").Value;
            vol.Latitude= double.Parse(volE.Element("IdVolunteer").Value);
            vol.Longitude = double.Parse(volE.Element("Longitude").Value);
            vol.RoleType = (RoleType)Enum.Parse(typeof(RoleType), volE.Element("RoleType").Value);
            vol.MaximumDistance=int.Parse(volE.Element("MaximumDistance").Value);
            vol.distance_Type = (Distance_type)Enum.Parse(typeof(Distance_type), volE.Element("distance_Type").Value);
            
         return vol;

        }
    }
}
