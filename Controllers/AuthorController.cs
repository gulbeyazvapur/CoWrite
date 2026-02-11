using BlogV1.Context;
using CoWrite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoWrite.Controllers
{
    public class AuthorController : Controller
    {
        private readonly BlogDbContext _context;

        public AuthorController(BlogDbContext context)
        {
            _context = context;
        }

        //  LIST
        public IActionResult Index()
        {
            var authors = _context.Authors.ToList();
            return View(authors);
        }

        // DETAILS (Author + Blogs)
        public IActionResult Details(int id)
        {
            var author = _context.Authors
                .Include(a => a.Blogs)
                .FirstOrDefault(a => a.Id == id);

            if (author == null)
                return NotFound();

            return View(author);
        }

        // CREATE - GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE - POST
        [HttpPost]
        public IActionResult Create(Author author)
        {
            if (!ModelState.IsValid)
                return View(author);

            author.Status = 1;
            _context.Authors.Add(author);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // UPDATE - GET
        public IActionResult Edit(int id)
        {
            var author = _context.Authors.Find(id);

            if (author == null)
                return NotFound();

            return View(author);
        }

        // UPDATE - POST
        [HttpPost]
        public IActionResult Edit(Author author)
        {
            if (!ModelState.IsValid)
                return View(author);

            _context.Authors.Update(author);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var author = _context.Authors.Find(id);

            if (author == null)
                return NotFound();

            _context.Authors.Remove(author);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
