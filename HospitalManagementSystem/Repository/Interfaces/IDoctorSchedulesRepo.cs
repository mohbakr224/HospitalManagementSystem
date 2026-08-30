using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Repository.Interfaces
{
    public interface IDoctorSchedulesRepo
    {
        Task<DoctorSchedules>CreateDoctorSchedules(DoctorSchedules doctorSchedules);
        Task<IEnumerable<DoctorSchedules>> GetDoctorSchedulesAsync();
        Task<DoctorSchedules?> GetDoctorScheduleByIDAsync(int id);
        Task DeleteDoctorScheduleAsync(int id);
        Task UpdateDoctorScheduleAsync(DoctorSchedules doctorSchedules);


    }
}
