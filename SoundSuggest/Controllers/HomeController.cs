using Microsoft.AspNetCore.Mvc;
using MusicRecommender.Models;
using SoundSuggest.Models;
using System.Diagnostics;

namespace MusicWorld.Controllers
{
    public class HomeController : Controller
    {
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

        List<Music> songs = new List<Music>();
    }
}
