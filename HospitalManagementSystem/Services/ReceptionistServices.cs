using AutoMapper;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Exceptions;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.Interfaces;
using HospitalManagementSystem.Services.Interfaces;

namespace HospitalManagementSystem.Services
{
    public class ReceptionistServices : IReceptionistServices
    {
        private readonly IReceptionistRepo _repo;
        private readonly IMapper _mapper;
        private readonly IUserServices _userServices;

        public ReceptionistServices(IReceptionistRepo repo, IMapper mapper, IUserServices userServices)
        {
            _repo = repo;
            _mapper = mapper;
            _userServices = userServices;
        }

        public async Task<ReceptionistResponseDTO> CreateReceptionist(ReceptionistRequestDTO requestDTO)
        {
            UserRequestDTO userRequestDTO = new UserRequestDTO
            { 
                Email = requestDTO.Email,
                Password = requestDTO.Password,
                Role= "Receptionist"
            };
            UserResponseDTO userResponseDTO= await  _userServices.CreateUser(userRequestDTO);
            Receptionist receptionist = new Receptionist
            {
                UserId = userResponseDTO.Id
            };
            receptionist=await  _repo.CreateReceptionistAsync(receptionist);
            return _mapper.Map<ReceptionistResponseDTO>(receptionist);
        }

        public async Task DeleteReceptionist(int id)
        {
            var r = await _repo.GetReceptionistByIdAsync(id);
            if (r == null) throw new NotFoundException("Receptionist not found");
            await _repo.DeleteReceptionistAsync(id);
        }

        public async Task<IEnumerable<ReceptionistResponseDTO>> GetReceptionists()
        {
            var list = await _repo.GetReceptionistsAsync();
            return _mapper.Map<IEnumerable<ReceptionistResponseDTO>>(list);
        }

        public async Task<ReceptionistResponseDTO> GetReceptionistById(int id)
        {
            var r = await _repo.GetReceptionistByIdAsync(id);
            if (r == null) throw new NotFoundException("Receptionist not found");
            return _mapper.Map<ReceptionistResponseDTO>(r);
        }
    }
}
