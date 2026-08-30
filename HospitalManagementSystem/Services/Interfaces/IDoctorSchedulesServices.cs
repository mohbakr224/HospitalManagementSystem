using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;

namespace HospitalManagementSystem.Services.Interfaces
{
    public interface IDoctorSchedulesServices
    {
        Task<DoctorSchedulesResponseDTO> CreateSchedule(DoctorSchedulesRequestDTO requestDTO);
        Task<IEnumerable<DoctorSchedulesResponseDTO>> GetSchedules();
        Task<DoctorSchedulesResponseDTO> GetScheduleById(int id);
        Task UpdateSchedule(int id, DoctorSchedulesRequestDTO requestDTO);
        Task DeleteSchedule(int id);
    }
}
