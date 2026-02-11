using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CoWrite.Models
{
    public class Blog
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        public string Description { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime PublishDate { get; set; }

        public string? Tags { get; set; }

        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public int ViewCount { get; set; }

        // 1 = aktif, 0 = pasif
        public int Status { get; set; }

        //  Blog -> Author (1-M: Bir blog bir yazara ait)
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir yazar seçiniz.")]
        public int AuthorId { get; set; }
        public Author? Author { get; set; }

        //  Blog -> Category (1-M: Bir blog bir kategoriye ait) - YENİ EKLENDİ
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir kategori seçiniz.")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        //  1 Blog -> M Comment
        public List<Comment> Comments { get; set; } = new List<Comment>();
    }
}
