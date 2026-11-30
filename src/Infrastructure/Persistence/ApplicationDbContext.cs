using System.Reflection;
using Domain.Games;
using Domain.Genres;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Game> Games { get; init; }
    public DbSet<Genre> Genres { get; init; }
    public DbSet<GameGenre> GameGenres { get; init; }
    public DbSet<GameImage> GameImages { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}