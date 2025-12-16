using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Person> People { get; set; }
        DbSet<IdentityUser> Users { get; set; } 
        DbSet<Project> Projects { get; set; }
        DbSet<ProjectSliderPicture> ProjectSliderPictures { get; set; }
        DbSet<Domain.Entities.File> Files { get; set; }
        DbSet<AboutUs> AboutUs { get; set; }
        Task<int> SaveChangesAsync();
    }
}
