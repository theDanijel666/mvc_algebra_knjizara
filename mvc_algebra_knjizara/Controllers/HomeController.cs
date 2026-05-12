using Microsoft.AspNetCore.Mvc;
using mvc_algebra_knjizara.Models;
using System.Diagnostics;
using algebra_knjizara_repo;

namespace mvc_algebra_knjizara.Controllers
{
    public class HomeController : Controller
    {
        private readonly IKnjizaraRepo _repo;

        public HomeController(IKnjizaraRepo repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AllBooks()
        {
            return View(_repo.GetAllBook());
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
    }
}
