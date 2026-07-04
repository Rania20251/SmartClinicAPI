using System.ComponentModel.DataAnnotations;

namespace SmartClinicAPI.Models
{
    public class MedicalRecord
    {
        [Key]
        public int RecordId { get; set; }

        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public string RecordDate { get; set; } = "";

        public string Status { get; set; } = "";

        public string FileUrl { get; set; } = "";
    }
}