using AutoMapper;
using HospitalManagementSystem.DTOS;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Mappers
{
    public class DepartmentMapper:Profile
    {
        public DepartmentMapper() 
        {
            CreateMap<DepartmentRequestDTO, Department>()
                .ForMember(des => des.Id, opt => opt.Ignore())
                .ForMember(des => des.Doctors, opt => opt.Ignore());
            CreateMap<Doctor,DepartmentDoctor>();
            CreateMap<Department, DepartmentResponseDTO>();
        
        }
    }
}
