using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;
using Medical_Lab_Report_Management.Models;

namespace Medical_Lab_Report_Management.Controllers
{
    public class LabTestController : Controller
    {
        private readonly IConfiguration _configuration;

        public LabTestController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: LabTest/Create
        public IActionResult Add_New_LabTest()
        {
            return View();
        }

        // POST: LabTest/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Click_Action(LabTestModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_InsertLabTest", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@TestName", model.TestName);
                    cmd.Parameters.AddWithValue("@Unit", model.Unit);
                    cmd.Parameters.AddWithValue("@NormalRange", model.NormalRange);

                    con.Open();
                    int newTestId = Convert.ToInt32(cmd.ExecuteScalar());
                    con.Close();

                    TempData["Success"] = "Lab Test added successfully (ID: " + newTestId + ")";
                }
            }

            return RedirectToAction("Add_New_LabTest");
        }
    }
}
