using Microsoft.EntityFrameworkCore;
using GroupService.Domain.Entities;

namespace GroupService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Group> Groups { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Goal> Goals { get; set; }
        public DbSet<Progress> Progress { get; set; }
        public DbSet<Message> Messages { get; set; }
    }
}