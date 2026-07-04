namespace SmartClinicAPI.Models
{
    namespace SmartClinicAPI.Models
    {
        public class UploadMedicalRecordRequest
        {
            public int PatientId { get; set; }
            public int DoctorId { get; set; }
            public string Title { get; set; } = "";
            public string Description { get; set; } = "";
            public string Status { get; set; } = "";
            public IFormFile? File { get; set; }
        }
    }
}
