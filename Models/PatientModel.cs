using System.ComponentModel.DataAnnotations;

namespace Medical_Lab_Report_Management.Models
{
    public class PatientModel
    {
        public int PatientId { get; set; }

        [Required]
        public string PatientName { get; set; }

        public int Age { get; set; }

        public string Gender { get; set; }

        public string Phone { get; set; }
    }
}
