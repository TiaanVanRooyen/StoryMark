using Microsoft.EntityFrameworkCore;
using StoryMark.Platform.Models;

namespace StoryMark.Platform.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
        
    }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Story> Stories { get; set; }

    public DbSet<Chapter> Chapters { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Story>()
            .HasOne(s => s.Author)
            .WithMany(a => a.Stories)
            .HasForeignKey(s => s.AuthorId);
        
        modelBuilder.Entity<Chapter>()
            .HasOne(c => c.Story)
            .WithMany(s => s.Chapters)
            .HasForeignKey(c => c.StoryId)
            .OnDelete(DeleteBehavior.Cascade); //Cascade delete for all chapters of a deleted story
    }
}