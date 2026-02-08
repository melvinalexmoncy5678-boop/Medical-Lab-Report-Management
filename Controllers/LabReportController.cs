using Medical_Lab_Report_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Medical_Lab_Report_Management.Controllers
{
    public class LabReportController : Controller
    {
        private readonly IConfiguration _configuration;

        public LabReportController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: LabReport/Create
        public IActionResult Create_Lab_Report()
        {
            ViewBag.Patients = GetPatients();
            return View();
           
            
        }

        // POST: LabReport/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Click_Action(LabReportModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("sp_InsertLabReport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatientId", model.PatientId);
                cmd.Parameters.AddWithValue("@Status", model.Status);

                con.Open();
                int reportId = Convert.ToInt32(cmd.ExecuteScalar());
                con.Close();

                return RedirectToAction("AddResult", "LabTestResult", new { reportId });
            }
        }
        private List<SelectListItem> GetPatients()
        {
            List<SelectListItem> Patients = new();
            string conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand("sp_GetPatients", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Patients.Add(new SelectListItem
                    {
                        Value = dr["PatientId"].ToString(),
                        Text = dr["PatientName"].ToString()
                    });
                }
            }
           return Patients;
        }

        public IActionResult App_Home()
        {
            return View();
        }
    }
}
