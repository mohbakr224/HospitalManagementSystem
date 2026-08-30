using AutoMapper;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Exceptions;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.Interfaces;
using HospitalManagementSystem.Services.Interfaces;

namespace HospitalManagementSystem.Services
{
    public class DoctorSchedulesServices : IDoctorSchedulesServices
    {
        private readonly IDoctorSchedulesRepo _repo;
        private readonly IMapper _mapper;

        public DoctorSchedulesServices(IDoctorSchedulesRepo repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<DoctorSchedulesResponseDTO> CreateSchedule (DoctorSchedulesRequestDTO requestDTO)
        {
            var s = _mapper.Map<DoctorSchedules>(requestDTO);
            var created = await _repo.CreateDoctorSchedules(s);
            var full = await _repo.GetDoctorScheduleByIDAsync(created.Id);
            return _mapper.Map<DoctorSchedulesResponseDTO>(full);
        }

        public async Task DeleteSchedule(int id)
        {
            var s = await _repo.GetDoctorScheduleByIDAsync(id);
            if (s == null) throw new NotFoundException("Schedule not found");
            await _repo.DeleteDoctorScheduleAsync(id);
        }

        public async Task<IEnumerable<DoctorSchedulesResponseDTO>> GetSchedules()
        {
            var list = await _repo.GetDoctorSchedulesAsync();
            return _mapper.Map<IEnumerable<DoctorSchedulesResponseDTO>>(list);
        }

        public async Task<DoctorSchedulesResponseDTO> GetScheduleById(int id)
        {
            var s = await _repo.GetDoctorScheduleByIDAsync(id);
            if (s == null) throw new NotFoundException("Schedule not found");
            return _mapper.Map<DoctorSchedulesResponseDTO>(s);
        }

        public async Task UpdateSchedule(int id, DoctorSchedulesRequestDTO requestDTO)
        {
            var s = await _repo.GetDoctorScheduleByIDAsync(id);
            if (s == null) throw new NotFoundException("Schedule not found");
            _mapper.Map(requestDTO, s);
            await _repo.UpdateDoctorScheduleAsync(s);
        }
    }
}
