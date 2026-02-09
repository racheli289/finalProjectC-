using DAL_interfaces;
using Yedidim_3DAL;
using YZ_Entities;

namespace Yedidim_2BL
{
    public class CategoryBL
    {
        private readonly ICategoryDal _categoryDal;
        public CategoryBL(ICategoryDal categoryDal)
        {
            _categoryDal = categoryDal;
        }
        public List<Category> GetAllCategories()
        {
            //DataRepCategory dal = new DataRepCategory();
            return _categoryDal.GetAllCategories();
        }
    }
}
