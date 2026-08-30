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
    public class MedicalRecordServices : IMedicalRecordServices
    {
        private readonly IMedicalRecordRepo _repo;
        private readonly IBookingRepo _bookingRepo;
        private readonly IMapper _mapper;

        public MedicalRecordServices(
            IMedicalRecordRepo repo,
            IBookingRepo bookingRepo,
            IMapper mapper)
        {
            _repo = repo;
            _bookingRepo = bookingRepo;
            _mapper = mapper;
        }

        // CREATE
        public async Task<MedicalRecordResponseDTO> CreateMedicalRecord(
            MedicalRecordRequestDTO requestDTO)
        {
            // Get the booking
            var booking = await _bookingRepo
                .GetBookingByIdAsync(requestDTO.BookingId);
            booking.Status = BookingStatus.Completed;

            if (booking == null)
                throw new NotFoundException("Booking not found.");

            // Check if booking already has a medical record
            var existingRecord = await _repo
                .GetMedicalRecordByBookingIdAsync(
                    requestDTO.BookingId);

            if (existingRecord != null)
                throw new ConflictException(
                    "A medical record already exists for this booking.");

            // Map request DTO -> MedicalRecord
            var record = _mapper.Map<MedicalRecord>(requestDTO);

            // Get DoctorId and PatientId from Booking
            record.BookingId = booking.Id;
            record.DoctorId = booking.DoctorId;
            record.PatientId = booking.PatientId;
            record.CreatedAt = DateTime.Now;
           

            // Save
            var created = await _repo
                .CreateMedicalRecordAsync(record);

            // Get complete record
            var full = await _repo
                .GetMedicalRecordByIDAsync(created.Id);

            if (full == null)
                throw new NotFoundException(
                    "Medical record could not be retrieved.");

            return _mapper.Map<MedicalRecordResponseDTO>(full);
        }

        // GET ALL
        public async Task<IEnumerable<MedicalRecordResponseDTO>>
            GetMedicalRecords()
        {
            var records = await _repo.GetMedicalRecordsAsync();

            return _mapper.Map<IEnumerable<MedicalRecordResponseDTO>>(
                records);
        }

        // GET BY ID
        public async Task<MedicalRecordResponseDTO>
            GetMedicalRecordById(int id)
        {
            var record = await _repo
                .GetMedicalRecordByIDAsync(id);

            if (record == null)
                throw new NotFoundException(
                    "Medical record not found.");

            return _mapper.Map<MedicalRecordResponseDTO>(
                record);
        }

        // UPDATE
        public async Task UpdateMedicalRecord(
            int id,
            MedicalRecordRequestDTO requestDTO)
        {
            var record = await _repo
                .GetMedicalRecordByIDAsync(id);

            if (record == null)
                throw new NotFoundException(
                    "Medical record not found.");

            // Only update editable fields
            record.Diagnosis = requestDTO.Diagnosis;
            record.Symptoms = requestDTO.Symptoms;
            record.Notes = requestDTO.Notes;

            await _repo.UpdateMedicalRecordAsync(record);
        }

        // DELETE
        public async Task DeleteMedicalRecord(int id)
        {
            var record = await _repo
                .GetMedicalRecordByIDAsync(id);

            if (record == null)
                throw new NotFoundException(
                    "Medical record not found.");

            await _repo.DeleteMedicalRecordAsync(id);
        }
    }
}