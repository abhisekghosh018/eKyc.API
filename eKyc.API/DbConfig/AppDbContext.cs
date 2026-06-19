using eKyc.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace eKyc.API.DbConfig
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<DlqMessage> DlqMessages { get; set; }
    }
}
