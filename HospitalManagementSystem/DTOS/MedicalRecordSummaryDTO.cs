namespace HospitalManagementSystem.DTOS
{
    public class MedicalRecordSummaryDTO
    {
            public int Id { get; set; }
            public string Diagnosis { get; set; }
            public string Symptoms { get; set; }
            public string? Notes { get; set; }
    }
}
