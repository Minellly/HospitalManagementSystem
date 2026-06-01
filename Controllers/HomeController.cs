using HospitalManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace HospitalManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Veritabanýndaki güncel sayýlarý alýp ViewBag ile arayüze taþýyoruz
            ViewBag.DoctorCount = _context.Doctors.Count();
            ViewBag.PatientCount = _context.Patients.Count();
            ViewBag.DepartmentCount = _context.Departments.Count();
            ViewBag.AppointmentCount = _context.Appointments.Count();

            return View();
        }

        // Eðer hata sayfasý gerekiyorsa, en basit haliyle bu þekilde býrakabiliriz:
        public IActionResult Privacy()
        {
            return View();
        }
    }
}