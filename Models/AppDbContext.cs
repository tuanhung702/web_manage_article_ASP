using Microsoft.EntityFrameworkCore;
using QLBaiViet.Models;

namespace QLBaiViet.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        { }

        public DbSet<User> Users { get; set; }
        public DbSet<Article> Articles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .ToTable("Users", "QUANLYBAOCAO");

            modelBuilder.Entity<Article>()
       .ToTable("Articles", "QUANLYBAOCAO");
        }
    }
}