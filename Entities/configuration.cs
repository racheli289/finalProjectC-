using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YZ_Entities
{
    public class configuration
    {
        public static int NextCallId = 1;//מספר מזהה קריאה
        public static int NextVolunteerId = 1;//מספר מזהה למתנדב החדש הבא
        public static int NextCategoryId = 1; // מספר מזהים לקטגוריות
        // public static DateTime clock {  get; set; }=DateTime.Now;
        //public static int GetNextCallId()
        //{
        //    return NextCallId++;
        //}
        public static int GetNextVolunteerId()
        {
            return NextVolunteerId++;
        }
        public static int GetNextCallId()
        {
            return NextCallId++;
        }
        public static int GetNextCategoryId()
        {
            return NextCategoryId++; // כל קריאה תחזיר ID חדש לקטגוריה
        }


        private static DateTime _clock = DateTime.Now;//שעון המערכת


        // מחזיר את הזמן הנוכחי של המערכת
        public static DateTime Clock
        {
            get { return _clock; }
        }
        // מאתחל את שעון המערכת לזמן חדש (למשל בתחילת סימולציה)
        public static void SetClock(DateTime newTime)
        {
            _clock = newTime;
        }

        // מקדם את השעון (למשל ב- X דקות / שעות)
        public static void AdvanceClock(TimeSpan ts)
        {
            _clock = _clock.Add(ts);
        }


    }
}
