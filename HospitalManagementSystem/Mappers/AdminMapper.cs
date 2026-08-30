using AutoMapper;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Mappers
{
    public class AdminMapper:Profile
    {
        public AdminMapper() 
        {
            CreateMap<Admin, AdminResponseDTO>();
        }

    }
}
