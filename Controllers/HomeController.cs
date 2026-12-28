using EmployeeRegistration.Models;
using EmployeeRegistration.Services.IServices;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EmployeeRegistration.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IEmployeeResgistraionServicecs _service;       

        public HomeController(ILogger<HomeController> logger, IEmployeeResgistraionServicecs service)
        {
            _logger = logger;
            _service = service;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        [HttpPost]
        public IActionResult SaveEmployeeRegistration(ModelEmployeeRegistration Req)
        {
            try
            {
                var result = _service.SaveEmployeeRegistration(Req);
                return Json(new ModelEmployeeRegistration { isSuccess = result });
            }
            catch { }
            return null;
        }
    }
}
