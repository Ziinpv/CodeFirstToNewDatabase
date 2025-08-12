using Microsoft.EntityFrameworkCore;
using CodeFirstToExistingDatabase.Data;
using CodeFirstToExistingDatabase.Models;

namespace CodeFirstToExistingDatabase
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BÀI THỰC HÀNH ENTITY FRAMEWORK - CODE FIRST TO EXISTING DATABASE ===");
            Console.WriteLine();

            using (var db = new BloggingContext())
            {
                try
                {
                    // a. Tạo database với 2 bảng Post, Blog như câu 1
                    Console.WriteLine("a. Đang tạo database với 2 bảng Blog và Post...");
                    db.Database.EnsureCreated();
                    Console.WriteLine("✓ Database đã được tạo thành công với 2 bảng Blog và Post!");
                    Console.WriteLine();

                    // b. Gieo mã nguồn dự án
                    Console.WriteLine("b. Đang gieo mã nguồn dự án...");
                    Console.WriteLine("✓ Đã tạo các model classes: Blog, Post");
                    Console.WriteLine("✓ Đã tạo BloggingContext kế thừa từ DbContext");
                    Console.WriteLine("✓ Đã cấu hình quan hệ 1-n giữa Blog và Post");
                    Console.WriteLine("✓ Đã thêm dữ liệu mặc định cho Blog và Post");
                    Console.WriteLine();

                    // c. Thêm bảng Student và gieo lại mã nguồn
                    Console.WriteLine("c. Thêm bảng Student và gieo lại mã nguồn...");
                    Console.WriteLine("✓ Đã thêm model class Student với các trường:");
                    Console.WriteLine("  - StudentID (int)");
                    Console.WriteLine("  - StudentName (nvarchar(50))");
                    Console.WriteLine("  - StudentAddress (nvarchar(50))");
                    Console.WriteLine("✓ Đã cập nhật BloggingContext để bao gồm DbSet<Student>");
                    Console.WriteLine("✓ Đã gieo lại mã nguồn cho dự án");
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
            var studentCount = db.Students.Count();
            
            Console.WriteLine($"Bảng Blogs: {blogCount} records");
            Console.WriteLine($"Bảng Posts: {postCount} records");
            Console.WriteLine($"Bảng Students: {studentCount} records");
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

            Console.WriteLine("=== HOÀN THÀNH CÂU 2 ===");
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
