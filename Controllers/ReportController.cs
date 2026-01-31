using Medical_Lab_Report_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Rotativa.AspNetCore;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Rotativa.AspNetCore;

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
        public IActionResult ViewReport(int id)
        {
            var data = GetReportData(id);
            return View(data);
        }

        // ✅ Download PDF
        public IActionResult DownloadPdf(int id)
        {
            var data = GetReportData(id);
            return new ViewAsPdf("ReportPdf", data)
            {
                FileName = "LabReport.pdf"
            };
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
                cmd.Parameters.AddWithValue("@ReportId", reportId);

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
