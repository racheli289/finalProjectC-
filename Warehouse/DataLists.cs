using YZ_Entities;

namespace YZ_Warehouse
{
    public class DataLists
    {
        //מחסן של מתנדבים
        // public static Dictionary<string, Tuple<string, string, string>> VolunteersDic;
        public static Dictionary<int, Volunteer> Volunteers { get; private set; } = new Dictionary<int, Volunteer>();
        public static Dictionary<int, Call> Calls { get; private set; }= new Dictionary<int, Call>();
        public static Dictionary<int, Category> Categories { get; private set; } = new Dictionary<int, Category>();

        //מחסן של קריאות
        //public Dictionary<int, Call> CallDic;

        public DataLists()
        {
            init();
        }
        public void init()
        {
         // VolunteersDic.Add  
        }
    }
}
