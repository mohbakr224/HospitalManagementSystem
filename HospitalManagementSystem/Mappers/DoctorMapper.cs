using AutoMapper;
using HospitalManagementSystem.DTOS;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Mappers
{
    public class DoctorMapper : Profile
    {
        public DoctorMapper()
        {
            CreateMap<DoctorRequestDTO, Doctor>()
                .ForMember(d => d.id, opt => opt.Ignore())
                .ForMember(d => d.department, opt => opt.Ignore())
                .ForMember(d => d.Bookings, opt => opt.Ignore())
                .ForMember(d => d.Schedules, opt => opt.Ignore())
                .ForMember(d => d.MedicalRecords, opt => opt.Ignore());
            CreateMap<Booking, BookingDoctorDTO>()
                .ForMember(des => des.PatientName, opt => opt.MapFrom(sor => sor.Patient.Name));
            CreateMap<MedicalRecord, MedicalRecordSummaryDTO>();

            CreateMap<Doctor, DoctorResponseDTO>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.name))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.department != null ? src.department.Name : string.Empty));
        }
    }
}
