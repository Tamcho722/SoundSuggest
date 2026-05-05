using Microsoft.AspNetCore.Mvc;
using MusicRecommender.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MusicRecommender.Controllers
{
    public class RecommendationController : Controller
    {
        private static List<Music> songs = new List<Music>()
        {
            new Music { Id = 1, Title = "Blinding Lights", Artist = "The Weeknd", Genre = "pop", ImageUrl = "" },
            new Music { Id = 2, Title = "Shape of You", Artist = "Ed Sheeran", Genre = "pop", ImageUrl = "" },

            new Music { Id = 3, Title = "Smells Like Teen Spirit", Artist = "Nirvana", Genre = "rock", ImageUrl = "" },
            new Music { Id = 4, Title = "In The End", Artist = "Linkin Park", Genre = "rock", ImageUrl = "" },

            new Music { Id = 5, Title = "Sicko Mode", Artist = "Travis Scott", Genre = "rap", ImageUrl = "" },
            new Music { Id = 6, Title = "God's Plan", Artist = "Drake", Genre = "rap", ImageUrl = "" }
        };

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string genre)
        {
            if (string.IsNullOrEmpty(genre))
            {
                return View();
            }

            var filteredSongs = songs
                .Where(s => s.Genre.ToLower() == genre.ToLower())
                .ToList();

            if (filteredSongs.Count == 0)
            {
                return View();
            }

            var random = new Random();
            var selectedSong = filteredSongs[random.Next(filteredSongs.Count)];

            return View(selectedSong);
        }
    }
}