using BlogV1.Context;
using CoWrite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoWrite.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly BlogDbContext _context;

        public CategoriesController(BlogDbContext context)
        {
            _context = context;
        }

        //  READ - Kategori listesi
        public IActionResult Index()
        {
            var categories = _context.Categories
                .Include(c => c.Blogs)
                .OrderBy(c => c.Name)
                .ToList();

            return View(categories);
        }

        //  CREATE - GET
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //  CREATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.Status = 1;
            _context.Categories.Add(model);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        //  UPDATE - GET
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        //  UPDATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var category = _context.Categories.FirstOrDefault(c => c.Id == model.Id);
            if (category == null)
                return NotFound();

            category.Name = model.Name;
            category.Description = model.Description;
            category.Status = model.Status;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        //  DELETE - GET (Onay)
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var category = _context.Categories
                .Include(c => c.Blogs)
                .FirstOrDefault(c => c.Id == id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        //  DELETE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = _context.Categories
                .Include(c => c.Blogs)
                .FirstOrDefault(c => c.Id == id);

            if (category == null)
                return NotFound();

            // Kategoriye bağlı blog varsa silme
            if (category.Blogs != null && category.Blogs.Count > 0)
            {
                ModelState.AddModelError("", "Bu kategoriye ait bloglar var. Önce blogları silin veya başka kategoriye taşıyın.");
                return View("Delete", category);
            }

            _context.Categories.Remove(category);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
