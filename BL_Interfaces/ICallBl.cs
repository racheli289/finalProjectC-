using System;
using DTO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BL_Interfaces
{
    public interface ICallBl
    {
        public void AddCall(CallDTO call);

        public List<CallDTO> GetAllCals();

        public List<string> GetCallsByCategory(CategoryDTO c);


        public bool UpdateCall(int idVolunteer, int idcall);
    }
}
