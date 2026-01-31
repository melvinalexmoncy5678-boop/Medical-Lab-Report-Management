using System.ComponentModel.DataAnnotations;

namespace Medical_Lab_Report_Management.Models
{
    public class LabTestModel
    {
        public int LabTestId { get; set; }

        [Required]
        public string TestName { get; set; }

        public string Unit { get; set; }

        public string NormalRange { get; set; }
    }
}
