using BlogV1.Context;
using CoWrite.Models;
using CoWrite.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CoWrite.Controllers
{
    public class BlogsController : Controller
    {
        private readonly BlogDbContext _context;

        public BlogsController(BlogDbContext context)
        {
            _context = context;
        }

        //  Ortak: Author dropdown listesi
        private SelectList GetAuthorList(int? selectedAuthorId = null)
        {
            var authors = _context.Authors
                .Where(a => a.Status == 1)
                .Select(a => new { a.Id, a.Name })
                .ToList();

            return new SelectList(authors, "Id", "Name", selectedAuthorId);
        }

        //  Ortak: Category dropdown listesi - YENİ EKLENDİ
        private SelectList GetCategoryList(int? selectedCategoryId = null)
        {
            var categories = _context.Categories
                .Where(c => c.Status == 1)
                .Select(c => new { c.Id, c.Name })
                .ToList();

            return new SelectList(categories, "Id", "Name", selectedCategoryId);
        }

        //  READ - Blog listesi
        public IActionResult Index()
        {
            var blogs = _context.Blogs
                .Where(b => b.Status == 1)
                .Include(b => b.Author)
                .Include(b => b.Category)  // YENİ EKLENDİ
                .OrderByDescending(b => b.PublishDate)
                .ToList();

            return View(blogs);
        }

        //  READ - Blog detay + yorumlar (ViewModel kullanımı #1)
        public IActionResult Details(int id)
        {
            var blog = _context.Blogs
                .Include(b => b.Author)
                .Include(b => b.Category)  // YENİ EKLENDİ
                .FirstOrDefault(b => b.Id == id);

            if (blog == null)
                return NotFound();

            blog.ViewCount += 1;
            _context.SaveChanges();

            var comments = _context.Comments
                .Where(c => c.BlogId == id)
                .OrderByDescending(c => c.PublishDate)
                .ToList();

            //  ViewModel kullanımı
            var viewModel = new BlogDetailsViewModel
            {
                Blog = blog,
                Comments = comments,
                NewComment = new Comment { BlogId = id }
            };

            return View(viewModel);
        }

        //  CREATE - GET (ViewModel kullanımı #2)
        [HttpGet]
        public IActionResult Create()
        {
            var viewModel = new BlogFormViewModel
            {
                Blog = new Blog(),
                AuthorList = GetAuthorList(),
                CategoryList = GetCategoryList()  // YENİ EKLENDİ
            };

            return View(viewModel);
        }

        //  CREATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BlogFormViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.AuthorList = GetAuthorList(viewModel.AuthorId);
                viewModel.CategoryList = GetCategoryList(viewModel.CategoryId);  // YENİ EKLENDİ
                return View(viewModel);
            }

            viewModel.Blog.PublishDate = DateTime.Now;
            viewModel.Blog.ViewCount = 0;
            viewModel.Blog.CommentCount = 0;
            viewModel.Blog.Status = 1;

            _context.Blogs.Add(viewModel.Blog);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        //  UPDATE - GET (ViewModel kullanımı #2 devamı)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var blog = _context.Blogs.FirstOrDefault(b => b.Id == id);
            if (blog == null)
                return NotFound();

            var viewModel = new BlogFormViewModel
            {
                Blog = blog,
                AuthorList = GetAuthorList(blog.AuthorId),
                CategoryList = GetCategoryList(blog.CategoryId)  // YENİ EKLENDİ
            };

            return View(viewModel);
        }

        //  UPDATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(BlogFormViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.AuthorList = GetAuthorList(viewModel.AuthorId);
                viewModel.CategoryList = GetCategoryList(viewModel.CategoryId);  // YENİ EKLENDİ
                return View(viewModel);
            }

            var blog = _context.Blogs.FirstOrDefault(b => b.Id == viewModel.Id);
            if (blog == null)
                return NotFound();

            blog.Name = viewModel.Name;
            blog.Description = viewModel.Description;
            blog.ImageUrl = viewModel.ImageUrl;
            blog.Tags = viewModel.Tags;
            blog.AuthorId = viewModel.AuthorId;
            blog.CategoryId = viewModel.CategoryId;  
            blog.Status = viewModel.Status;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        //  DELETE - GET (Onay sayfası)
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var blog = _context.Blogs
                .Include(b => b.Author)
                .Include(b => b.Category)  // YENİ EKLENDİ
                .FirstOrDefault(b => b.Id == id);

            if (blog == null)
                return NotFound();

            return View(blog);
        }

        //  DELETE - POST (Sil)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, string? dummy = null)
        {
            var blog = _context.Blogs.FirstOrDefault(b => b.Id == id);
            if (blog == null)
                return NotFound();

            _context.Blogs.Remove(blog);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        //  Yorum ekleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateComment(Comment model)
        {
            if (!ModelState.IsValid)
                return RedirectToAction("Details", new { id = model.BlogId });

            model.PublishDate = DateTime.Now;
            _context.Comments.Add(model);

            var blog = _context.Blogs.FirstOrDefault(b => b.Id == model.BlogId);
            if (blog != null)
                blog.CommentCount += 1;

            _context.SaveChanges();
            return RedirectToAction("Details", new { id = model.BlogId });
        }

        //  Kategoriye göre blogları listele 
        public IActionResult ByCategory(int categoryId)
        {
            var blogs = _context.Blogs
                .Where(b => b.Status == 1 && b.CategoryId == categoryId)
                .Include(b => b.Author)
                .Include(b => b.Category)
                .OrderByDescending(b => b.PublishDate)
                .ToList();

            var category = _context.Categories.FirstOrDefault(c => c.Id == categoryId);
            ViewBag.CategoryName = category?.Name ?? "Bilinmeyen Kategori";

            return View(blogs);
        }

        //  Yazara tıklayınca: o yazara ait bloglar
        public IActionResult ByAuthor(int authorId)
        {
            var blogs = _context.Blogs
                .Where(b => b.Status == 1 && b.AuthorId == authorId)
                .Include(b => b.Author)
                .Include(b => b.Category)  
                .OrderByDescending(b => b.PublishDate)
                .ToList();

            var author = _context.Authors.FirstOrDefault(a => a.Id == authorId);
            ViewBag.AuthorName = author?.Name ?? "Bilinmeyen Yazar";

            return View(blogs);
        }

        // Hakkımızda
        public IActionResult About()
        {
            return View();
        }

        //  İletişim sayfası (GET)
        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        //  İletişim formu (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateContact(Contact model)
        {
            if (!ModelState.IsValid)
                return View("Contact", model);

            model.CreatedAt = DateTime.Now;
            _context.Contacts.Add(model);
            _context.SaveChanges();

            return RedirectToAction("Contact");
        }

        //  READ - Contact mesajlarını listele
        public IActionResult ContactList()
        {
            var contacts = _context.Contacts
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            return View(contacts);
        }

        //  UPDATE - GET
        [HttpGet]
        public IActionResult EditContact(int id)
        {
            var contact = _context.Contacts.FirstOrDefault(x => x.Id == id);
            if (contact == null)
                return NotFound();

            return View(contact);
        }

        //  UPDATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditContact(Contact model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var contact = _context.Contacts.FirstOrDefault(x => x.Id == model.Id);
            if (contact == null)
                return NotFound();

            contact.Name = model.Name;
            contact.Email = model.Email;
            contact.Message = model.Message;

            _context.SaveChanges();
            return RedirectToAction("ContactList");
        }

        //  DELETE - GET (Onay)
        [HttpGet]
        public IActionResult DeleteContact(int id)
        {
            var contact = _context.Contacts.FirstOrDefault(x => x.Id == id);
            if (contact == null)
                return NotFound();

            return View(contact);
        }

        //  DELETE - POST (Sil)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteContactConfirmed(int id)
        {
            var contact = _context.Contacts.FirstOrDefault(x => x.Id == id);
            if (contact == null)
                return NotFound();

            _context.Contacts.Remove(contact);
            _context.SaveChanges();

            return RedirectToAction("ContactList");
        }

        //  Support
        public IActionResult Support()
        {
            return View();
        }
    }
}
