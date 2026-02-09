using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YZ_Entities;

namespace DAL_interfaces
{
    public interface ICategoryDal
    {
        List<Category> GetAllCategories();
    }
}
