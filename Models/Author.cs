using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CoWrite.Models
{
    public class Author
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Bio { get; set; }

        public string? ImageUrl { get; set; }

        public int Status { get; set; }  // 1 = aktif, 0 = pasif

        // ✅ 1 Author → M Blog
        public List<Blog> Blogs { get; set; }
    }
}
