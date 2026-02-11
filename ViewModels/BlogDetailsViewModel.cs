using CoWrite.Models;

namespace CoWrite.ViewModels
{
    public class BlogDetailsViewModel
    {
        // Blog bilgileri
        public Blog Blog { get; set; } = null!;
        
        // Yorumlar listesi
        public List<Comment> Comments { get; set; } = new List<Comment>();
        
        // Yorum sayısı
        public int CommentCount => Comments.Count;
        
        // Yeni yorum eklemek için boş model
        public Comment NewComment { get; set; } = new Comment();
    }
}
