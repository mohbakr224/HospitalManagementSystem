using AutoMapper;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Exceptions;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.Interfaces;
using HospitalManagementSystem.Services.Interfaces;

namespace HospitalManagementSystem.Services
{
    public class PatientServices : IPatientServices
    {
        private readonly IPatientRepo _repo;
        private readonly IMapper _mapper;
        private readonly IUserServices _userServices;

        public PatientServices(IPatientRepo repo, IMapper mapper,IUserServices userServices)
        {
            _repo = repo;
            _mapper = mapper;
            _userServices = userServices;
        }

        public async Task<PatientResponseDTO> CreatePatient(PatientRequestDTO requestDTO)
        {            
            
            UserRequestDTO userRequestDTO = new()
            {
                Email = requestDTO.Email,
                Password = requestDTO.Password,
                Role = "Patient"
            };

            UserResponseDTO userResponseDTO = await _userServices.CreateUser(userRequestDTO);

            Patient patient = _mapper.Map<Patient>(requestDTO);
            patient.UserId = userResponseDTO.Id;

            Patient createdPatient = await _repo.CreateAsync(patient);

            return _mapper.Map<PatientResponseDTO>(createdPatient);
        }

        public async Task DeletePatient(int id)
        {
            var p = await _repo.GetPatientByIdAsync(id);
            if (p == null) throw new NotFoundException("Patient not found");
            await _repo.DeletePatientAsync(id);
        }

        public async Task<IEnumerable<PatientResponseDTO>> GetPatients()
        {
            var list = await _repo.GetPatientsAsync();
            return _mapper.Map<IEnumerable<PatientResponseDTO>>(list);
        }

        public async Task<PatientResponseDTO> GetPatientById(int id)
        {
            var p = await _repo.GetPatientByIdAsync(id);
            if (p == null) throw new NotFoundException("Patient not found");
            return _mapper.Map<PatientResponseDTO>(p);
        }

        public async Task UpdatePatient(int id, PatientRequestDTO requestDTO)
        {
            var p = await _repo.GetPatientByIdAsync(id);
            if (p == null) throw new NotFoundException("Patient not found");
            _mapper.Map(requestDTO, p);
            await _repo.UpdatePatientAsync(p);
        }
    }
}
