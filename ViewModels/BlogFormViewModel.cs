using CoWrite.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CoWrite.ViewModels
{
    public class BlogFormViewModel
    {
        // Blog bilgileri
        public Blog Blog { get; set; } = new Blog();
        
        // Yazar dropdown listesi (select-option)
        public SelectList? AuthorList { get; set; }
        
        // Kategori dropdown listesi (select-option) - YENİ EKLENDİ
        public SelectList? CategoryList { get; set; }
        
        // Kolaylık için - Form'dan gelen değerler
        public int Id { get => Blog.Id; set => Blog.Id = value; }
        public string Name { get => Blog.Name; set => Blog.Name = value; }
        public string? Description { get => Blog.Description; set => Blog.Description = value; }
        public string? ImageUrl { get => Blog.ImageUrl; set => Blog.ImageUrl = value; }
        public string? Tags { get => Blog.Tags; set => Blog.Tags = value; }
        public int AuthorId { get => Blog.AuthorId; set => Blog.AuthorId = value; }
        public int CategoryId { get => Blog.CategoryId; set => Blog.CategoryId = value; }  // YENİ
        public int Status { get => Blog.Status; set => Blog.Status = value; }
    }
}
