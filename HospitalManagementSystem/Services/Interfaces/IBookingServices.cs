using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;

namespace HospitalManagementSystem.Services.Interfaces
{
    public interface IBookingServices
    {
        Task<BookingResponseDTO> CreateBooking(BookingRequestDTO bookingRequestDTO, int PatientID);
        Task UpdateBooking(int id, BookingRequestDTO bookingRequestDTO);
        Task DeleteBooking(int id);
        Task<BookingResponseDTO?> GetBookingById(int id);
        Task<IEnumerable<BookingResponseDTO>> GetBookings();
    }
}
