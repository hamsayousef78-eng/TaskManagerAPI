using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Models;
namespace TaskManagerAPI.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>//عشان يعمل جدول المستخدمين
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TaskItem> Tasks { get; set; }
    }
}
