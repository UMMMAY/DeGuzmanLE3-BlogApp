using System;

namespace BlogDataLibrary.Models
{
    public class PostListModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string AuthorUsername { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; }
        public string Preview { get; set; } = string.Empty;
    }
}
