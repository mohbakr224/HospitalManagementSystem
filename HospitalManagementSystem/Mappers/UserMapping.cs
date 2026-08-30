using AutoMapper;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Mappers
{
    public class UserMapping:Profile
    {
        public UserMapping()
        {
            CreateMap<UserRequestDTO, User>()
                 .ForMember(des => des.Id, opt => opt.Ignore())
                 .ForMember(des => des.Patient, opt => opt.Ignore())
                 .ForMember(des => des.Doctor, opt => opt.Ignore())
                 .ForMember(des => des.Receptionist, opt => opt.Ignore())
                 .ForMember(des => des.Admin, opt => opt.Ignore());

            CreateMap<User, UserResponseDTO>();
        }
       
    }
}
