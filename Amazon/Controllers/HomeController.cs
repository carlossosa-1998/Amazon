using Microsoft.AspNetCore.Mvc;
using Amazon.Models;
using System.Diagnostics;
using Amazon.Repositories;

namespace Amazon.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITblProductosRepository _productoRepo;

        public HomeController(ITblProductosRepository productoRepo)
        {
            _productoRepo = productoRepo;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Index", "Productos");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}