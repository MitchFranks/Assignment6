using Assignment6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Assignment6.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieCollectionContext _context;

        public MoviesController(MovieCollectionContext context)
        {
            _context = context;
        }

        // Helper: build category dropdown items
        private void LoadCategories()
        {
            ViewBag.Categories = _context.Categories
                .OrderBy(c => c.CategoryName)
                .Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.CategoryName
                })
                .ToList();
        }

        // ✅ List all movies
        public IActionResult List()
        {
            var movies = _context.Movies
                .Include(m => m.Category)
                .OrderBy(m => m.Title)
                .ToList();

            return View(movies);
        }

        // ✅ Show add form
        [HttpGet]
        public IActionResult Add()
        {
            LoadCategories();
            return View();
        }

        // ✅ Save new movie
        [HttpPost]
        public IActionResult Add(Movie movie)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(movie);
            }

            _context.Movies.Add(movie);
            _context.SaveChanges();

            return RedirectToAction("Confirmation");
        }

        public IActionResult Confirmation()
        {
            return View();
        }

        // ✅ Show edit form
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.MovieId == id);
            if (movie == null) return NotFound();

            LoadCategories();
            return View(movie);
        }

        // ✅ Save edits
        [HttpPost]
        public IActionResult Edit(Movie movie)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(movie);
            }

            _context.Movies.Update(movie);
            _context.SaveChanges();

            return RedirectToAction("List");
        }

        // ✅ Confirm delete page
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies
                .Include(m => m.Category)
                .FirstOrDefault(m => m.MovieId == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        // ✅ Actually delete
        [HttpPost]
        public IActionResult DeleteConfirmed(int movieId)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.MovieId == movieId);
            if (movie == null) return NotFound();

            _context.Movies.Remove(movie);
            _context.SaveChanges();

            return RedirectToAction("List");
        }
    }
}
