
using api_microservices_manager.Models;
using AutoMapper;

namespace api_microservices_manager.Mapping
{
    public class MappingData : Profile
    {
        public MappingData()
        {
            CreateMap<Manager, ManagerDTO>().ReverseMap();

        }
    }
}
