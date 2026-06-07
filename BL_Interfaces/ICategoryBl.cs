using System;
using DTO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL_Interfaces
{
    public interface ICategoryBl
    {
        
        public List<CategoryDTO> GetAllCategories();
    }
}
