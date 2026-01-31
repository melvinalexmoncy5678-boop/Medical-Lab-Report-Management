using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;
using Medical_Lab_Report_Management.Models;

namespace Medical_Lab_Report_Management.Controllers
{
    public class PatientController : Controller
    {
        private readonly IConfiguration _configuration;

        public PatientController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: Patient/Create
        public IActionResult Add_Patient_PageLoad()
        {
            return View();
        }

        // POST: Patient/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Click_Action(PatientModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_InsertPatient", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PatientName", model.PatientName);
                    cmd.Parameters.AddWithValue("@Age", model.Age);
                    cmd.Parameters.AddWithValue("@Gender", model.Gender);
                    cmd.Parameters.AddWithValue("@Phone", model.Phone);

                    con.Open();
                    int newPatientId = Convert.ToInt32(cmd.ExecuteScalar());
                    con.Close();

                    TempData["Success"] = "Patient added successfully (ID: " + newPatientId + ")";
                }
            }

            return RedirectToAction("Add_Patient_PageLoad",model);
        }
    }
}
