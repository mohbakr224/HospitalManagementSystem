using AutoMapper;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Mappers
{
    public class MedicalRecordMapper : Profile
    {
        public MedicalRecordMapper()
        {
            CreateMap<MedicalRecordRequestDTO, MedicalRecord>()
                .ForMember(d => d.Id, opt => opt.Ignore())
                .ForMember(d => d.PatientId, opt => opt.Ignore())
                .ForMember(d => d.DoctorId, opt => opt.Ignore())
                .ForMember(d => d.Patient, opt => opt.Ignore())
                .ForMember(d => d.Doctor, opt => opt.Ignore())
                .ForMember(d => d.Booking, opt => opt.Ignore());

            CreateMap<MedicalRecord, MedicalRecordResponseDTO>();
        }
    }
}