using AutoMapper;
using HospitalManagementSystem.DTOS;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Mappers
{
    public class PatientMapper : Profile
    {
        public PatientMapper()
        {
            CreateMap<PatientRequestDTO, Patient>()
                .ForMember(d => d.Id, opt => opt.Ignore())
                .ForMember(d => d.MedicalRecords, opt => opt.Ignore())
                .ForMember(d => d.Bookings, opt => opt.Ignore())
                .ForMember(d => d.User, opt => opt.Ignore());

            CreateMap<Patient, PatientResponseDTO>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));
            CreateMap<Booking, DepartmentPatientDTO>();
            CreateMap<MedicalRecord,MedicalRecordSummaryDTO>();
            CreateMap<PatientUpdateRequestDTO, Patient>()
               .ForMember(d => d.Id, opt => opt.Ignore())
               .ForMember(d => d.MedicalRecords, opt => opt.Ignore())
               .ForMember(d => d.Bookings, opt => opt.Ignore())
               .ForMember(d => d.User, opt => opt.Ignore());
        }
    }
}
