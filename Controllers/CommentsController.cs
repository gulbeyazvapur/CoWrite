using BlogV1.Context;
using CoWrite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CoWrite.Controllers
{
    public class CommentsController : Controller
    {
        private readonly BlogDbContext _context;

        public CommentsController(BlogDbContext context)
        {
            _context = context;
        }

        //  READ (opsiyonel: admin gibi liste)
        public IActionResult Index()
        {
            var comments = _context.Comments
                .Include(c => c.Blog)
                .OrderByDescending(c => c.PublishDate)
                .ToList();

            return View(comments);
        }

        // UPDATE - GET
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var comment = _context.Comments.FirstOrDefault(c => c.Id == id);
            if (comment == null) return NotFound();

            return View(comment);
        }

        //  UPDATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Comment model)
        {
            var comment = _context.Comments.FirstOrDefault(c => c.Id == model.Id);
            Console.WriteLine(comment);
            if (comment == null) return NotFound();
            Console.WriteLine(comment);
            

          
            comment.Name = model.Name;
            comment.Email = model.Email;
            comment.Message = model.Message;

            _context.SaveChanges();
            return RedirectToAction("Details", "Blogs", new { id = comment.BlogId });
        }

        //  DELETE - GET (onay)
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var comment = _context.Comments
                .Include(c => c.Blog)
                .FirstOrDefault(c => c.Id == id);

            if (comment == null) return NotFound();
            return View(comment);
        }

        //  DELETE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var comment = _context.Comments.FirstOrDefault(c => c.Id == id);
            if (comment == null) return NotFound();

            int blogId = comment.BlogId;

            
            var blog = _context.Blogs.FirstOrDefault(b => b.Id == blogId);
            if (blog != null && blog.CommentCount > 0)
                blog.CommentCount -= 1;

            _context.Comments.Remove(comment);
            _context.SaveChanges();

            return RedirectToAction("Details", "Blogs", new { id = blogId });
        }
    }
}
