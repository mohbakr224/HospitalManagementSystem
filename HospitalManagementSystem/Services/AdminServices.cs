using AutoMapper;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Exceptions;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.Interfaces;
using HospitalManagementSystem.Services.Interfaces;

namespace HospitalManagementSystem.Services
{
    public class AdminServices : IAdminService
    {
        private readonly IAdminRepo _adminRepo;
        private readonly IMapper _mapper;
        private readonly IUserServices _userServices;

        public AdminServices(
            IAdminRepo adminRepo,
            IUserServices userServices,
            IMapper mapper)
        {
            _adminRepo = adminRepo;
            _userServices = userServices;
            _mapper = mapper;
        }

        public async Task<AdminResponseDTO> CreateAdmin(
            AdminRequestDTO requestDTO)
        {
            UserRequestDTO userRequestDTO = new()
            {
                Email = requestDTO.Email,
                Password = requestDTO.Password,
                Role = "Admin"
            };

            UserResponseDTO userResponseDTO =
                await _userServices.CreateUser(userRequestDTO);

            Admin admin = new()
            {
                UserId = userResponseDTO.Id
            };

            Admin createdAdmin =
                await _adminRepo.CreateAdminAsync(admin);

            return _mapper.Map<AdminResponseDTO>(createdAdmin);
        }

        public async Task DeleteAdmin(int id)
        {
            Admin? admin =
                await _adminRepo.GetAdminByIdAsync(id);

            if (admin == null)
            {
                throw new NotFoundException("The admin was not found");
            }

            await _adminRepo.DeleteAdminAsync(id);
        }

        public async Task<IEnumerable<AdminResponseDTO>> GetAdmins()
        {
            IEnumerable<Admin> admins =
                await _adminRepo.GetAdminsAsync();

            return _mapper.Map<IEnumerable<AdminResponseDTO>>(admins);
        }

        public async Task<AdminResponseDTO?> GetAdminsbyId(int adminId)
        {
            Admin? responseDTO = await _adminRepo.GetAdminByIdAsync(adminId);
            return _mapper.Map<AdminResponseDTO>(responseDTO);
        }
    }
}