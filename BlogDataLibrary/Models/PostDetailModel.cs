using System;

namespace BlogDataLibrary.Models
{
    public class PostDetailModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; }
        public string AuthorUsername { get; set; } = string.Empty;
    }
}
