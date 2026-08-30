using AutoMapper;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Enums;
using HospitalManagementSystem.Exceptions;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Repository.Interfaces;
using HospitalManagementSystem.Services.Interfaces;

namespace HospitalManagementSystem.Services
{
    public class BookingServices : IBookingServices
    {
        private readonly IBookingRepo _bookingRepo;
        private readonly IMapper _mapper;

        public BookingServices(
            IBookingRepo bookingRepo,
            IMapper mapper)
        {
            _bookingRepo = bookingRepo;
            _mapper = mapper;
        }

        public async Task<BookingResponseDTO> CreateBooking(BookingRequestDTO bookingRequestDTO, int PatientID)
        {
            Booking booking = _mapper.Map<Booking>(bookingRequestDTO);
            booking.PatientId = PatientID;

            booking.Status = BookingStatus.Confirmed;

            booking.CreatedAt = DateTime.UtcNow;
            Booking createdBooking =
                await _bookingRepo
                    .CreateBookingAsync(booking);

            Booking? bookingWithDetails =
                await _bookingRepo
                    .GetBookingByIdAsync(
                        createdBooking.Id);

            if (bookingWithDetails == null)
            {
                throw new NotFoundException(
                    "Created booking was not found.");
            }

            return _mapper.Map<BookingResponseDTO>(
                bookingWithDetails);
        }

        public async Task DeleteBooking(int id)
        {
            Booking? booking =
                await _bookingRepo
                    .GetBookingByIdAsync(id);

            if (booking == null)
            {
                throw new NotFoundException(
                    "Booking not found.");
            }

            await _bookingRepo
                .DeleteBookingAsync(id);
        }

        public async Task<BookingResponseDTO> GetBookingById(int id)
        {
            Booking? booking =
                await _bookingRepo
                    .GetBookingByIdAsync(id);

            if (booking == null)
            {
                throw new NotFoundException(
                    "Booking not found.");
            }

            return _mapper.Map<BookingResponseDTO>(
                booking);
        }

        public async Task<IEnumerable<BookingResponseDTO>> GetBookings()
        {
            IEnumerable<Booking> bookings =
                await _bookingRepo.GetBookingsAsync();

            if (bookings == null)
            {
                throw new NotFoundException("No bookings were found.");
            }

            return _mapper.Map<IEnumerable<BookingResponseDTO>>(bookings);
        }

        public async Task UpdateBooking(int id, BookingRequestDTO bookingRequestDTO)
        {
            Booking? booking =
                await _bookingRepo
                    .GetBookingByIdAsync(id);

            if (booking == null)
            {
                throw new NotFoundException(
                    "Booking not found.");
            }
            _mapper.Map(
                bookingRequestDTO,
                booking);

            await _bookingRepo
                .UpdateBookingAsync(booking);
        }
    }
}
