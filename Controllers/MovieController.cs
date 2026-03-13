using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MvcMovieContext _context;

        public MoviesController(MvcMovieContext context)
        {
            _context = context;
        }

        // GET: Movies
        public async Task<IActionResult> Index(string searchString, string yearFilter)
        {
            var movies = from m in _context.Movie
                         select m;

            if (!string.IsNullOrEmpty(searchString))
                movies = movies.Where(m => m.Title.Contains(searchString));

            if (!string.IsNullOrEmpty(yearFilter) && int.TryParse(yearFilter, out int year))
                movies = movies.Where(m => m.ReleaseDate.Year >= year);

            return View(await movies.ToListAsync());
        }
    }
}