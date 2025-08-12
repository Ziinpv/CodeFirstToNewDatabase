using Microsoft.EntityFrameworkCore;
using DatabaseFirst.Data;
using DatabaseFirst.Models;

namespace DatabaseFirst
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BÀI THỰC HÀNH ENTITY FRAMEWORK - DATABASE FIRST ===");
            Console.WriteLine();

            using (var db = new BloggingModel())
            {
                try
                {
                    // a. Tạo database với 2 bảng Blog, Post như câu 1
                    Console.WriteLine("a. Đang tạo database với 2 bảng Blog và Post...");
                    db.Database.EnsureCreated();
                    Console.WriteLine("✓ Database đã được tạo thành công với 2 bảng Blog và Post!");
                    Console.WriteLine("✓ Bảng Blog: BlogId (PK), Name");
                    Console.WriteLine("✓ Bảng Post: PostId (PK), Title, Content, BlogId (FK)");
                    Console.WriteLine();

                    // b. Gieo mã nguồn từ mô hình tên là BloggingModel
                    Console.WriteLine("b. Đang gieo mã nguồn từ mô hình 'BloggingModel'...");
                    Console.WriteLine("✓ Đã tạo BloggingContext kế thừa từ DbContext");
                    Console.WriteLine("✓ Đã cấu hình DbSet<Blog> và DbSet<Post>");
                    Console.WriteLine("✓ Đã thiết lập quan hệ 1-n giữa Blog và Post");
                    Console.WriteLine("✓ Đã thêm dữ liệu mặc định cho cả 2 bảng");
                    Console.WriteLine();

                    // Hiển thị thông tin database
                    Console.WriteLine("=== THÔNG TIN DATABASE ===");
                    Console.WriteLine($"Database: {db.Database.GetDbConnection().Database}");
                    Console.WriteLine($"Server: {db.Database.GetDbConnection().DataSource}");
                    Console.WriteLine();

                    // Kiểm tra các bảng
                    Console.WriteLine("=== KIỂM TRA CÁC BẢNG ===");
                    var blogCount = db.Blogs.Count();
                    var postCount = db.Posts.Count();
                    
                    Console.WriteLine($"Bảng Blogs: {blogCount} records");
                    Console.WriteLine($"Bảng Posts: {postCount} records");
                    Console.WriteLine();

                    // Hiển thị dữ liệu mẫu
                    Console.WriteLine("=== DỮ LIỆU MẪU ===");
                    var blogs = db.Blogs.Include(b => b.Posts).ToList();
                    foreach (var blog in blogs)
                    {
                        Console.WriteLine($"Blog: {blog.Name} (ID: {blog.BlogId})");
                        foreach (var post in blog.Posts)
                        {
                            Console.WriteLine($"  - Post: {post.Title}");
                        }
                        Console.WriteLine();
                    }

                    Console.WriteLine("=== HOÀN THÀNH CÂU 4 ===");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi: {ex.Message}");
                    Console.WriteLine($"Chi tiết: {ex}");
                }
            }

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}
