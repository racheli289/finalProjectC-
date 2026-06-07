using AutoMapper;
using BL_Interfaces;
using DAL_interfaces;
using Yedidim_3DAL;
using YZ_Entities;
using DTO;

namespace Yedidim_2BL
{
    public class CategoryBL: ICategoryBl
    {
        private readonly ICategoryDal _categoryDal;
        private readonly IMapper _mapper;   
        public CategoryBL(ICategoryDal categoryDal, IMapper mapper)
        {
            _categoryDal = categoryDal;
            _mapper = mapper;
        }
        public List<CategoryDTO> GetAllCategories()
        {
            //DataRepCategory dal = new DataRepCategory();
            var ctDTOs = _mapper.Map<List<CategoryDTO>>(_categoryDal.GetAllCategories());
            return ctDTOs;
           
        }
    }
}
