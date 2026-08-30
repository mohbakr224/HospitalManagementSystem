using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.DTOS.Response;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Pagination;
using HospitalManagementSystem.Services;
using HospitalManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Collections;
using System.Security.Claims;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    [EnableRateLimiting("general")]
    public class BookingController:ControllerBase
    {
        private readonly IBookingServices _services;
        private readonly IPatientServices _patientServices;
        private readonly IDoctorServices _doctorServices;
        public BookingController(IBookingServices bookingServices, IPatientServices patientServices,IDoctorServices doctorServices) 
        {
            _services = bookingServices;
            _patientServices = patientServices;
            _doctorServices= doctorServices;
        }
        [HttpPost]
        [Authorize(Roles = "Receptionist,Patient")]
        public async Task<ActionResult<BookingResponseDTO>> CreateBooking(
      BookingRequestDTO requestDTO , [FromQuery] int? PatientId)
        {
            if (User.IsInRole("Patient"))
            {
                Console.WriteLine("Hellllllllllllllllllo patient");
                // Get UserId from JWT
                int userId = int.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!
                );

                // Find the Patient associated with this User
                var patients = await _patientServices.GetPatients();

                var patient = patients.FirstOrDefault(
                    p => p.UserId == userId
                );

                if (patient == null)
                    return NotFound("Patient profile not found.");

                PatientId = patient.Id;
            }

            var bookingResponse = await _services.CreateBooking(
                requestDTO,
                PatientId.Value
            );

            return CreatedAtAction(
                nameof(GetBookingById),
                new { id = bookingResponse.Id },
                bookingResponse
            );
        }
        [HttpGet]
        [Authorize(Roles = "Receptionist,Patient")]
        public async Task<ActionResult<PageResult<BookingResponseDTO>>> GetBookings(
            [FromQuery] PageParamsPatient pageParams)
        {
            IEnumerable<BookingResponseDTO> bookings =
                await _services.GetBookings();

            if (User.IsInRole("Patient"))
            {
                int userId = int.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                IEnumerable<PatientResponseDTO> patients =
                    await _patientServices.GetPatients();

                PatientResponseDTO? patient =
                    patients.FirstOrDefault(p => p.UserId == userId);

                if (patient == null)
                {
                    return NotFound("Patient not found.");
                }

                bookings = bookings.Where(b =>
                    b.PatientId == patient.Id);
            }

            // Search
            if (!string.IsNullOrWhiteSpace(pageParams.Search))
            {
                bookings = bookings.Where(b =>
                    b.DoctorName.Contains(
                        pageParams.Search,
                        StringComparison.OrdinalIgnoreCase));
            }

            // Sorting
            var allowedSort = new Dictionary<string, Func<BookingResponseDTO, object>>
            {
                ["date"] = b => b.BookingDate,
                ["status"] = b => b.Status,
                ["doctor"] = b => b.DoctorName,
                ["patient"] = b => b.PatientName
            };

            if (allowedSort.TryGetValue(
                pageParams.SortBy.ToLower(),
                out var keySelector))
            {
                bookings = pageParams.IsDescending
                    ? bookings.OrderByDescending(keySelector)
                    : bookings.OrderBy(keySelector);
            }

            // Total items after filtering/search
            var totalItems = bookings.Count();

            // Pagination
            var data = bookings
                .Skip((pageParams.Page - 1) * pageParams.PageSize)
                .Take(pageParams.PageSize)
                .ToList();

            // Response
            var result = new PageResult<BookingResponseDTO>
            {
                Data = data,
                PageNumber = pageParams.Page,
                PageSize = pageParams.PageSize,
                TotalItems = totalItems
            };

            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Receptionist,Patient")]
        public async Task<ActionResult<BookingResponseDTO>> GetBookingById(int id)
        {
            BookingResponseDTO? booking =await  _services.GetBookingById(id);
            if (User.IsInRole("Doctor"))
            {
                int USERID = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                IEnumerable<DoctorResponseDTO> doctors = await _doctorServices.GetAllDoctors();
                DoctorResponseDTO? doctor = doctors.FirstOrDefault(p => p.UserId == USERID);
                if (booking.DoctorId != doctor.Id)
                {
                    return NotFound("no booking found");
                }
                else
                {
                    return Ok(booking);
                }
            }
            if (User.IsInRole("Patient"))
            {
                int USERID = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                IEnumerable<PatientResponseDTO> patients = await _patientServices.GetPatients();
                PatientResponseDTO? patient = patients.FirstOrDefault(p => p.UserId == USERID);
                if (booking.PatientId != patient.Id)
                {
                    return NotFound("no booking found");
                }
                else
                {
                    return Ok(booking);
                }
            }

            else
            {
                return Ok(booking);
            }

        }
        [HttpDelete]
        [Authorize(Roles = "Receptionist,Patient")]
        public async Task<ActionResult> Delete(int id)
        {            
            await _services.DeleteBooking(id);
            return NoContent();

        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Receptionist,Patient")]
        public async Task<ActionResult> UpdateBooking(int id, BookingRequestDTO bookingRequestDTO) 
        {
           await  _services.UpdateBooking(id, bookingRequestDTO);
            return NoContent();
        
        }

    }
}
