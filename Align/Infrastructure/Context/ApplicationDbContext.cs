using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Context
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Project>()
                .HasMany(x => x.ProjectSliderPictures)
                .WithOne().OnDelete(DeleteBehavior.Cascade);

        }
       
        public DbSet<Person> People { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectSliderPicture> ProjectSliderPictures { get; set; }
        public DbSet<Domain.Entities.File> Files { get; set; }
        public DbSet<AboutUs> AboutUs { get; set; }
        public DbSet<IdentityUser> Users { get; set; }

        public async Task<int> SaveChangesAsync() => await base.SaveChangesAsync();

    }
}
