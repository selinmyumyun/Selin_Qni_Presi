using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class FitnessDbContext : DbContext
    {
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<WorkoutProgram> WorkoutPrograms { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
               
                optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=FitnessDb;Trusted_Connection=True;");
            }
        }
    }
}