namespace CodeFirstToExistingDatabase.Models
{
    public class Post
    {
        public int PostId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int BlogId { get; set; }
        public virtual Blog Blog { get; set; } = null!;
    }
}
