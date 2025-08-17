using CategoryAssignment.jwt;
using CategoryAssignment.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CategoryAssignment.db;

public class ApplicationDatabase : IdentityDbContext<JwtIdentity>
{
    public ApplicationDatabase(DbContextOptions<ApplicationDatabase> options) : base(options){}

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }
    
    public DbSet<Category> Categories { get; set; }
}