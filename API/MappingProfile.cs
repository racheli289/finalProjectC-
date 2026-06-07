using AutoMapper;

using DTO;
using YZ_Entities;

namespace API
   
{
    public class MappingProfile:Profile
    {
        public MappingProfile() {
            CreateMap<Volunteer, VolunteerDTO>();
            CreateMap<VolunteerDTO, Volunteer>();

            CreateMap<Call, CallDTO>()
                .ForMember(d => d.Category, o => o.MapFrom(s => s.category));
            CreateMap<CallDTO, Call>()
                .ForMember(d => d.category, o => o.MapFrom(s => s.Category));

            CreateMap<Category, CategoryDTO>();
            CreateMap<CategoryDTO, Category>();
        }
    }
}
