using Microsoft.EntityFrameworkCore;
using ModelFirst.Data;
using ModelFirst.Models;

namespace ModelFirst
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BÀI THỰC HÀNH ENTITY FRAMEWORK - MODEL FIRST ===");
            Console.WriteLine();

            using (var db = new BloggingModel())
            {
                try
                {
                    // a. Tạo một mô hình tên là BloggingModel
                    Console.WriteLine("a. Đã tạo mô hình tên là 'BloggingModel'");
                    Console.WriteLine("✓ Mô hình bao gồm BloggingContext kế thừa từ DbContext");
                    Console.WriteLine("✓ Đã cấu hình DbSet<Blog> và DbSet<Post>");
                    Console.WriteLine();

                    // b. Thiết kế gồm 2 bảng Blog và Post, với quan hệ 1 Blog có nhiều Post
                    Console.WriteLine("b. Thiết kế mô hình với 2 bảng:");
                    Console.WriteLine("✓ Bảng Blog: BlogId (PK), Name");
                    Console.WriteLine("✓ Bảng Post: PostId (PK), Title, Content, BlogId (FK)");
                    Console.WriteLine("✓ Quan hệ: 1 Blog có nhiều Post (1-n)");
                    Console.WriteLine("✓ Đã cấu hình Foreign Key và Navigation Properties");
                    Console.WriteLine();

                    // c. Sau đó gieo mã nguồn và database cho dự án
                    Console.WriteLine("c. Đang gieo mã nguồn và database cho dự án...");
                    db.Database.EnsureCreated();
                    Console.WriteLine("✓ Database đã được tạo thành công!");
                    Console.WriteLine("✓ Mã nguồn đã được gieo với các model classes");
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

                    Console.WriteLine("=== HOÀN THÀNH CÂU 3 ===");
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
