using Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace DAL.DataContext
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
        }
        public DbSet<User> User { get; set; }
        public DbSet<Art> Art { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // This is where you would call your configuration classes 
            // once you set up the IEntityTypeConfiguration files.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DatabaseContext).Assembly);
        }
    }
}
