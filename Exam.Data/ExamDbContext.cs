using Microsoft.EntityFrameworkCore;
using Exam.Entities;

namespace Exam.Data
{
    public class ExamDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public ExamDbContext(DbContextOptions<ExamDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>(o =>
                       {
                           o.HasKey(e => e.Id);
                           o.Property(e => e.FirstName).IsRequired();
                           o.Property(e => e.LastName).IsRequired();
                           o.Property(e => e.GroupId).IsRequired();
                       });


            modelBuilder.Entity<Group>(o =>
                       {
                           o.HasKey(e => e.Id);
                           o.HasMany(e => e.StudentsInGroups).WithOne(e=>e.Group);
                           o.Property(e => e.Name).IsRequired();
                       });


        }
    }
}