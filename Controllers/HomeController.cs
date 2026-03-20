using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ZetaServer.Models;

namespace ZetaServer.Controllers
{
    public class HomeController : Controller
    {
        private IStoreRepository repositorie;

        public HomeController(IStoreRepository repo)
        {
            repositorie = repo;
        }

        public IActionResult Index() => View(repositorie.Products);


    }
}
