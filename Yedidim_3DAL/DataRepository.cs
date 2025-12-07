using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YZ_Entities;

namespace Yedidim_3DAL
{
    public class DataRepository
    {
        //הוספת קריאה
        public void AddCall(Call call)
        {
            call.IdCall = configuration.NextCallId++;

            YZ_Warehouse.DataLists.Calls.Add(call.IdCall, call);
        }
        //????????????????????????????
        public void AddCategory(Category category) { 
          category.IdCategory=configuration.NextCallId ++;
          //  Categories.Add(category.IdCategory,category);
        }
        //הוספת מתנדב
        public void addVolunteer(Volunteer v) { 
        v.IdVolunteer=configuration.NextCallId ++;
         YZ_Warehouse.DataLists.Volunteers.Add(v.IdVolunteer, v);
        }
    }
}
