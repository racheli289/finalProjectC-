using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class VolunteerDTO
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
        public List<CallDTO> CallsList { get; set; }//קריאות משויכות למתנדב

    }
}
