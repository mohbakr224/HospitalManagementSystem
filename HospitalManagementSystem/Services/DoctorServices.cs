using AutoMapper;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Exceptions;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.Interfaces;
using HospitalManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace HospitalManagementSystem.Services
{
    public class DoctorServices : IDoctorServices
    {
        private readonly IDoctorRepository _repo;
        private readonly IMapper _mapper;
        private readonly IUserServices _userServices;
        private readonly IUserRepo _userRepo;

        public DoctorServices(IDoctorRepository repo, IMapper mapper, IUserServices userServices, IUserRepo userRepo)
        {
            _repo = repo;
            _mapper = mapper;
            _userServices = userServices;
            _userRepo = userRepo;
        }
     public async Task<DoctorResponseDTO> CreateDoctor(
      DoctorRequestDTO requestDTO)
        {
            var userRequestDTO = new UserRequestDTO
            {
                Email = requestDTO.Email,
                Password = requestDTO.Password,
                Role = "doctor"
            };

            UserResponseDTO userResponseDTO =
                await _userServices.CreateUser(userRequestDTO);

            Doctor doctor1 = _mapper.Map<Doctor>(requestDTO);

            doctor1.UserId = userResponseDTO.Id;

            Doctor doctor =
                await _repo.CreateDoctorAsync(doctor1);

            return _mapper.Map<DoctorResponseDTO>(doctor);
        }

        public async Task DeleteDoctor(int id)
        {
            var doc = await _repo.GetDoctorByIdAsync(id);
            if (doc == null) throw new NotFoundException("Doctor not found");
            await _repo.DeleteDoctorByIdAsync(id);
        }

        public async Task<IEnumerable<DoctorResponseDTO>> GetAllDoctors()
        {
            var docs = await _repo.GetAllDoctorsAsync();
            return _mapper.Map<IEnumerable<DoctorResponseDTO>>(docs);
        }

        public async Task<DoctorResponseDTO> GetDoctorById(int id)
        {
            var doc = await _repo.GetDoctorByIdAsync(id);
            if (doc == null) throw new NotFoundException("Doctor not found");
            return _mapper.Map<DoctorResponseDTO>(doc);
        }

        public async Task UpdateDoctor(int id, DoctorRequestDTO requestDTO)
        {
            var doc = await _repo.GetDoctorByIdAsync(id);
            if (doc == null) throw new NotFoundException("Doctor not found");
            _mapper.Map(requestDTO, doc);
            await _repo.UpdateDoctorAsync(doc);
        }
    }
}
