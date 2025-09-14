using AutoMapper;
using PP130189Desafio2.DTOs;
using PP130189Desafio2.Models;

namespace PP130189Desafio2.BLL.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Instructor, InstructorDTO>().ReverseMap();
            CreateMap<Curso, CursoDTO>().ReverseMap();
            CreateMap<Estudiante, EstudianteDTO>().ReverseMap();
            CreateMap<Inscripcion, InscripcionDTO>().ReverseMap();
        }
    }
}