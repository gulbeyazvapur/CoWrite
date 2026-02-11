namespace CoWrite.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int BlogId { get; set; }
        public DateTime PublishDate { get; set; }

        // Nullable string'ler veya required attribute kullanın
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        // Navigation property nullable olmalı (form'dan gelmez)
        public Blog? Blog { get; set; }
    }
}