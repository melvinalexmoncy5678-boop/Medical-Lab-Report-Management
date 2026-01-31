namespace Medical_Lab_Report_Management.Models
{
    public class LabReportModel
    {
        public int LabReportId { get; set; }
        public int PatientId { get; set; }
        public DateTime ReportDate { get; set; }
        public string Status { get; set; }
    }
}
