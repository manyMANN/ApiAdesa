using CRUDApi.Models;
using CRUDApi.Models.Dtos;
using AutoMapper;
namespace CRUDApi.CRUDMappers
{
    public class CRUDMapper : Profile
    {
        //Para realizar los mapeos con los DTO´S y los Modelos

        public CRUDMapper() {
            CreateMap<Modulo, ModuloGetDTO>().ReverseMap();
            CreateMap<Modulo, ModuloRegisterDTO>().ReverseMap();
            CreateMap<Submodulo, SubmoduloGetDTO>().ReverseMap();
            CreateMap<Submodulo, SubmoduloRegisterDTO>().ReverseMap();
        }
    }
}
