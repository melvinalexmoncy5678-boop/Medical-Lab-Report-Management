using Medical_Lab_Report_Management.Models;
using Microsoft.AspNetCore.Mvc;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace Medical_Lab_Report_Management.Controllers
{
    public class ReportController : Controller
    {
        private readonly IConfiguration _configuration;

        public ReportController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // ✅ View Report Page
        public IActionResult ViewReport(int reportId)
        {
            ViewBag.ReportId = reportId;
            var data = GetReportData(reportId);
            return View(data);
        }

        // ✅ Download PDF
        public IActionResult DownloadPdf(int reportId)
        {
            var data = GetReportData(reportId);

            using (var stream = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(stream);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf);

                document.Add(new Paragraph("Medical Lab Report")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(16)
                    .SetBold());

                document.Add(new Paragraph("\n"));

                Table table = new Table(7);
                table.SetWidth(UnitValue.CreatePercentValue(100));

                string[] headers = { "Patient", "Age", "Gender", "Test", "Result", "Unit", "Normal Range" };
                foreach (var h in headers)
                    table.AddHeaderCell(new Cell().Add(new Paragraph(h).SetBold()));

                foreach (var item in data)
                {
                    table.AddCell(item.PatientName);
                    table.AddCell(item.Age.ToString());
                    table.AddCell(item.Gender);
                    table.AddCell(item.TestName);
                    table.AddCell(item.ResultValue);
                    table.AddCell(item.Unit);
                    table.AddCell(item.NormalRange);
                }

                document.Add(table);
                document.Close();

                return File(stream.ToArray(), "application/pdf", "LabReport.pdf");
            }
        }



        // ✅ METHOD TO GET REPORT DATA FROM DB
        private List<LabReportDetailModel> GetReportData(int reportId)
        {
            List<LabReportDetailModel> list = new List<LabReportDetailModel>();

            string conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("sp_GetLabReportDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LabReportId", reportId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new LabReportDetailModel
                    {
                        PatientName = dr["PatientName"].ToString(),
                        Age = Convert.ToInt32(dr["Age"]),
                        Gender = dr["Gender"].ToString(),
                        TestName = dr["TestName"].ToString(),
                        Unit = dr["Unit"].ToString(),
                        NormalRange = dr["NormalRange"].ToString(),
                        ResultValue = dr["ResultValue"].ToString(),
                        Remarks = dr["Remarks"].ToString(),
                        ReportDate = Convert.ToDateTime(dr["ReportDate"])
                    });
                }
            }

            return list;
        }
    }
}
