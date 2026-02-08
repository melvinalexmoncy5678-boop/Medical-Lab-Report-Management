using Medical_Lab_Report_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Medical_Lab_Report_Management.Controllers
{
    public class LabTestResultController : Controller
    {
        private readonly IConfiguration _configuration;

        public LabTestResultController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: Add Result
        public IActionResult AddResult(int reportId)
        {
            ViewBag.ReportId = reportId;
            
            ViewBag.Tests = GetLabTests();
            return View();
        }

        // POST: Add Result
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddResult(LabTestResultModel model)
        {
            string conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("sp_InsertLabTestResult", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LabReportId", model.LabReportId);
                cmd.Parameters.AddWithValue("@LabTestId", model.LabTestId);
                cmd.Parameters.AddWithValue("@ResultValue", model.ResultValue);
                cmd.Parameters.AddWithValue("@Remarks", model.Remarks);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            TempData["Success"] = "Test result saved";
            return RedirectToAction("ViewReport", "Report", new { reportId = model.LabReportId });
        }
        private List<SelectListItem> GetLabTests()
        {
            List<SelectListItem> list = new();
            string conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("sp_GetLabTests", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Value = dr["LabTestId"].ToString(),
                        Text = dr["TestName"].ToString()
                    });
                }
            }
            return list;
        }
    }
   
}
