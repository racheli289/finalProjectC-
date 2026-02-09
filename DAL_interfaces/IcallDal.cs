using System.Collections.Generic;
using YZ_Entities;

namespace DAL_interfaces
{
    public interface IcallDal
    {
        //הפונקציות שמוגדרות לי ב callsDAL
        public List<Call> GetAllCallswithouVolunteer();
        public List<Call> GetCallsByCategory(int idCategory);
        public void InsertCall(Call c);
        public bool UpdateCall(int idVolunteer, int idCall);

    }
}
