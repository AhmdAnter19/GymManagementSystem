using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.DBContext
{
    public class GymDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Initial Catalog=GymManagement;Integrated Security=True;TrustServerCertificate=true;");
        }
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Plan>(new Configurations.PlanConfiguration());
        }
        public DbSet<Plan> Plans { get; set; }

    }
}
