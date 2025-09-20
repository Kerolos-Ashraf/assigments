using assigment_EFCORE02.Data.Configrations;
using assigment_EFCORE02.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment_EFCORE02.Data
{
    public class ITI_DBContext : DbContext
    {
        public ITI_DBContext() : base() { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server = LAPTOP-AVPKEO30; Database = ITI_1; Trusted_Connection = True; TrustServerCertificate=True; ");

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>(entity =>
            {
                entity.ToTable("Course");
                entity.HasKey(c => c.ID);

                entity.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(c => c.Description)
                      .HasMaxLength(500)
                      .HasColumnType("nvarchar(500)");

                entity.Property(c => c.Duration)
                      .HasColumnName("Duration");

                entity.Property(c => c.Top_ID)
                      .HasColumnName("Top_ID");
            });

            modelBuilder.ApplyConfiguration(new InstructorConfiguration());

            modelBuilder.Entity<Stud_Course>(entity =>
            {
                entity.ToTable("Stud_Course");
                entity.HasKey(sc => new { sc.Stud_ID, sc.Course_ID }); // composite PK
                entity.Property(sc => sc.Grade).HasMaxLength(10);
            });

            // mapping for Course_Inst with composite key
            modelBuilder.Entity<Course_Inst>(entity =>
            {
                entity.ToTable("Course_Inst");
                entity.HasKey(ci => new { ci.Inst_ID, ci.Course_ID }); // composite PK

                entity.Property(ci => ci.Inst_ID).HasColumnName("Inst_ID");
                entity.Property(ci => ci.Course_ID).HasColumnName("Course_ID");
                entity.Property(ci => ci.evaluate).HasMaxLength(250).HasColumnName("evaluate");
            });


        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Stud_Course> Stud_Courses { get; set; }
        public DbSet<Course_Inst> Course_Instructors { get; set; }




    }
}
