using Microsoft.EntityFrameworkCore;
using CodeFirstToExistingDatabase.Models;

namespace CodeFirstToExistingDatabase.Data
{
    public class BloggingContext : DbContext
    {
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=CodeFirstToExistingDatabase;Trusted_Connection=true;MultipleActiveResultSets=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cấu hình quan hệ 1-n giữa Blog và Post
            modelBuilder.Entity<Blog>()
                .HasMany(b => b.Posts)
                .WithOne(p => p.Blog)
                .HasForeignKey(p => p.BlogId);

            // Cấu hình dữ liệu mặc định cho Blog
            modelBuilder.Entity<Blog>().HasData(
                new Blog { BlogId = 1, Name = "Văn hóa" },
                new Blog { BlogId = 2, Name = "Xã hội" },
                new Blog { BlogId = 3, Name = "Tự nhiên" },
                new Blog { BlogId = 4, Name = "Kinh tế" }
            );

            // Cấu hình dữ liệu mặc định cho Post
            modelBuilder.Entity<Post>().HasData(
                new Post { PostId = 1, Title = "Bóng đá Việt Nam thay huấn luyện viên", Content = "Ông Nguyễn Hữu Thắng trở thành tân huấn luyện viên tuyển Việt Nam", BlogId = 1 },
                new Post { PostId = 2, Title = "Tiêm phòng vắc xin bệnh dại", Content = "Tiêm phòng ngày 25/02/2012", BlogId = 2 },
                new Post { PostId = 3, Title = "Tin tự nhiên", Content = "Tin tự nhiên", BlogId = 2 },
                new Post { PostId = 4, Title = "ABC", Content = "DEF", BlogId = 4 }
            );
        }
    }
}
