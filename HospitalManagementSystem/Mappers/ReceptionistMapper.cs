using AutoMapper;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Mappers
{
    public class ReceptionistMapper : Profile
    {
        public ReceptionistMapper()
        {
            CreateMap<ReceptionistRequestDTO, Receptionist>()
                .ForMember(d => d.Id, opt => opt.Ignore())
                .ForMember(d => d.User, opt => opt.Ignore());

            CreateMap<Receptionist, ReceptionistResponseDTO>();
        }
    }
}
