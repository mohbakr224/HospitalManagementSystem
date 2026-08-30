using AutoMapper;
using HospitalManagementSystem.DTOS;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Mappers
{
    public class BookingMapper : Profile
    {
        public BookingMapper()
        {
            CreateMap<BookingRequestDTO, Booking>()
                .ForMember(des => des.Id, opt => opt.Ignore())
                .ForMember(des => des.Doctor, opt => opt.Ignore())
                .ForMember(des => des.Patient, opt => opt.Ignore())
                .ForMember(des => des.PatientId, opt => opt.Ignore())
                .ForMember(des => des.CreatedAt, opt => opt.Ignore())
                .ForMember(des => des.MedicalRecord, opt => opt.Ignore())
                .ForMember(des => des.Status, opt => opt.Ignore());

            CreateMap<ReceptionistBookingRequestDTO, Booking>()
                .ForMember(des => des.Id, opt => opt.Ignore())
                .ForMember(des => des.Doctor, opt => opt.Ignore())
                .ForMember(des => des.Patient, opt => opt.Ignore())
                .ForMember(des => des.CreatedAt, opt => opt.Ignore())
                .ForMember(des => des.MedicalRecord, opt => opt.Ignore())
                .ForMember(des => des.Status, opt => opt.Ignore());

            CreateMap<Booking, BookingResponseDTO>()
                .ForMember(des => des.DoctorName, opt => opt.MapFrom(src => src.Doctor.name))
                .ForMember(des => des.PatientName, opt => opt.MapFrom(src => src.Patient.Name));
        }
    }
}
