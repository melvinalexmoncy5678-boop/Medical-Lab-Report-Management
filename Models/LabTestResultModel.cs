namespace Medical_Lab_Report_Management.Models
{
    public class LabTestResultModel
    {
        public int LabReportId { get; set; }
        public int LabTestId { get; set; }
        public string ResultValue { get; set; }
        public string Remarks { get; set; }

    }
}
