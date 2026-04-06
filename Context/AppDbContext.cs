using Microsoft.EntityFrameworkCore;
using VideoPlayerApi.Models;

namespace VideoPlayerApi.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Video> Videos { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        { }
    }
}