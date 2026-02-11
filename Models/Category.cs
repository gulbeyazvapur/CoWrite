using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CoWrite.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [Display(Name = "Kategori Adı")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        // 1 = aktif, 0 = pasif
        public int Status { get; set; } = 1;

        //  1 Category → M Blog (Navigation Property)
        public List<Blog> Blogs { get; set; } = new List<Blog>();
    }
}
