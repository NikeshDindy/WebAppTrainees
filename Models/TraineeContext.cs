using Microsoft.EntityFrameworkCore;

namespace WebAppTrainees.Models
{
    public class TraineeContext : DbContext
    {
        static string connectionString = "Server=IBM-4DT3SB4\\SQLEXPRESS;Database=TraineeDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;";

        public TraineeContext() { }
        public TraineeContext(DbContextOptions<TraineeContext> options) : base(options) { }

        public DbSet<Trainee> Trainees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionBuilder)
        {
            base.OnConfiguring(optionBuilder);
            //optionBuilder.UseSqlServer(connectionString);
        }

    }
}
