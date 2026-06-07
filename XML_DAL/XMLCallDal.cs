using DAL_interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;
using YZ_Entities;

namespace XML_DAL
{
    public class XMLCallDal : IcallDal
    {
        string filePath;
        const string dirPath = "../../../../xmlData";
        public XMLCallDal()
        {
            filePath = $"{dirPath}/Call.xml";
        }
        public void InsertCall(Call c)
        {
            XDocument xDocument;
            XElement xVolList;
            try
            {
                if (File.Exists(filePath))
                {
                    xDocument = XDocument.Load(filePath);
                    xVolList = xDocument.Element("CallList");
                }
                else
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(List<Call>));
                    using (StreamWriter sw = new StreamWriter(filePath))
                    {
                        serializer.Serialize(sw, c);
                    }
                }
                if (!Directory.Exists(dirPath))
                    Directory.CreateDirectory(dirPath);
            }

            catch (Exception)
            {

                throw;
            }
        }
        public List<Call> GetAllCallswithouVolunteer()
        {
            if (!File.Exists("Call.xml"))
                return null;

            XmlSerializer serializer = new XmlSerializer(typeof(List<Call>));
            using (StreamReader sr = new StreamReader(filePath))
            {
                List<Call> calls = (List<Call>)serializer.Deserialize(sr);
                return calls;

            }
        }

        public List<Call> GetCallsByCategory(int idCategory)
        {
            throw new NotImplementedException();
            if (!File.Exists("Call.xml"))
                return null;
        }

        

        public bool UpdateCall(int idVolunteer, int idCall)
        {
            throw new NotImplementedException();
        }
    }
}
