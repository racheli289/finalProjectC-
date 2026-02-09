using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace YZ_Entities
{

    public class Volunteer
    {
        public int IdVolunteer { get; set; }
        public string FullName { get; set; }
        public string IdentityNumber { get; set; } //ת.ז
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Adress { get; set; }

        public double Latitude { get; set; }//קו רוחב
        public double Longitude { get; set; }//קו אורך

        public RoleType RoleType { get; set; }//תפקיד
        public double MaximumDistance { get; set; }//מרחק מרבי לקבלת קריאה
        public Distance_type distance_Type { get; set; } = Distance_type.AirDistance;//סוג המרחק, מוגדר כברירת מחדל
        public List<Call> CallsList { get; set; }//קריאות משויכות למתנדב
        

        public Volunteer()
        {
            IdVolunteer = configuration.GetNextVolunteerId();
            CallsList = new List<Call>();
        }
        public override string ToString()
        {
            return "Id: " + IdVolunteer + " name: " + FullName + " address: " + Adress;
        }

    }
}
