using AutoMapper;
using hospitalwebapi.DTOs;
using hospitalwebapi.Entidades;

namespace hospitalwebapi.Utilidades
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles() {
            ConfigurarMappeoPacientes();
        }
        public void ConfigurarMappeoPacientes()
        {
            CreateMap<CrearPacientedto,Paciente>();
            CreateMap<Paciente,Pacientedto>();
        }



    }
}
