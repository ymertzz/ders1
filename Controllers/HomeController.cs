using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult About()
        {
            TempData["Hakkýmda"] = "Burasý hakkýmda sayfasýdýr.";
            return View();
        }
        public IActionResult Contact()
        {
            //TempData["Prop"] = "Merhaba";
            //ViewData["Contact"] = "Çankaya /ANKARA";
            //ViewData["Phone"] = "0555 555 55 55";
            List<StudentViewModel> StudentViewModel = new List<StudentViewModel>();
            StudentViewModel.Add(new StudentViewModel
            {

                Id = 1,
                Name = "Mert",
                Surname = "Yýlmaz",
                Age = "18",
                Avg = 4.2,
                Number = 3,
                Gender = "Male",
                Active = true,
            });
            StudentViewModel.Add(new StudentViewModel
            {

                Id = 2,
                Name = "Samet",
                Surname = "Kayýr",
                Age = "30",
                Avg = 4.5,
                Gender = "Male",
                Number = 95,
                Active = true,
            });
            StudentViewModel.Add(new StudentViewModel
            {

                Id = 3,
                Name = "Aylin",
                Surname = "Etgü",
                Age = "25",
                Avg = 4.3,
                Gender = "Female",
                Number = 13,
                Active = true,
            });
            StudentViewModel.Add(new StudentViewModel
            {

                Id = 4,
                Name = "Bedirhan",
                Surname = "Daþtan",
                Age = "20",
                Avg = 4.4,
                Gender = "Male",
                Number = 58,
                Active = false,
            });
            return View(StudentViewModel);
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
