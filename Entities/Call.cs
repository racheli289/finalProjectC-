using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YZ_Entities
{
    public class Call
    {
        public int IdCall { get; set; }//מספר מזהה לקריאה
        public Category category { get; set; }
        public string Description { get; set; }//תאור מילולי
        public string AdressCall { get; set; }
        public double Latitude { get; set; }//קו רוחב
        public double Longitude { get; set; }//קו אורך
        public DateTime DateCreated { get; set; }//זמן פתיחה
        public DateTime TargeTime { get; set; }//זמן יעד
      //  public ReadingType ReadingType { get; set; }//סוג הקריאה
      public Call() { 
        IdCall=configuration.NextCallId;
        DateCreated = configuration.Clock;
        }
        public override string ToString() {
            return IdCall + " " + Description;
        }

    }
}
