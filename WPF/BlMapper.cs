using AutoMapper;
using DTO;
using YZ_Entities;

namespace WPF;

internal static class BlMapper
{
    public static IMapper Instance { get; } = new MapperConfiguration(cfg =>
    {
        cfg.CreateMap<Volunteer, VolunteerDTO>().ReverseMap();
        cfg.CreateMap<Call, CallDTO>()
            .ForMember(d => d.Category, o => o.MapFrom(s => s.category));
        cfg.CreateMap<CallDTO, Call>()
            .ForMember(d => d.category, o => o.MapFrom(s => s.Category));
        cfg.CreateMap<Category, CategoryDTO>().ReverseMap();
    }).CreateMapper();
}
