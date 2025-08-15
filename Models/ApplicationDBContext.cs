using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Models
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Article> Articles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Article>().HasOne(x => x.Category).WithMany(x => x.Articles).HasForeignKey(x => x.CategoryId);

            modelBuilder.Entity<Article>().Property(a => a.CreatedAt).HasDefaultValueSql("now()");
            modelBuilder.Entity<Article>().Property(a => a.status).HasDefaultValue(true);
        }

    }
}
