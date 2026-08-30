using AutoMapper;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Mappers
{
    public class DoctorSchedulesMapper : Profile
    {
        public DoctorSchedulesMapper()
        {
            CreateMap<DoctorSchedulesRequestDTO, DoctorSchedules>()
                .ForMember(d => d.Id, opt => opt.Ignore())
                .ForMember(d => d.doctor, opt => opt.Ignore());

            CreateMap<DoctorSchedules, DoctorSchedulesResponseDTO>()
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.doctor != null ? src.doctor.name : string.Empty));
        }
    }
}
