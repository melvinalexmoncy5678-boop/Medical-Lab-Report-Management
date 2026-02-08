namespace Medical_Lab_Report_Management.Models
{
    public class LabReportDetailModel
    {
        public int LabReportId { get; set; }
        public string PatientName { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }

        public string TestName { get; set; }
        public string Unit { get; set; }
        public string NormalRange { get; set; }
        public string ResultValue { get; set; }
        public string Remarks { get; set; }

        public DateTime ReportDate { get; set; }
    }
}
