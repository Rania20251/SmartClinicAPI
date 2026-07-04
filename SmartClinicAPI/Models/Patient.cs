namespace SmartClinicAPI.Models
{
    public class Patient
    {
        public int PatientId { get; set; }

        public string FullName { get; set; } = "";

        public string Phone { get; set; } = "";
    }
}