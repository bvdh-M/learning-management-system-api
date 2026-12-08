using System;
using LMS.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace LMS.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<long>, long>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            :base(options)
    
        {
            
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Comment> Comments { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<CourseEnrollment> CourseEnrollments { get; set; }

        public DbSet<Instructor> Instructors { get; set; }

        public DbSet<InstructorBio> InstructorBios { get; set; }

        public DbSet<Lesson> Lessons { get; set; }

        public DbSet<LessonProgress> LessonProgresses { get; set; }

        public DbSet<Module> Modules { get; set; }

        public DbSet<Rating> Ratings { get; set; }


        protected override void OnModelCreating(ModelBuilder modelbuilder)
        {
            base.OnModelCreating(modelbuilder);

            modelbuilder.Entity<CourseEnrollment>()
                .HasIndex(enrollment => new { enrollment.UserId, enrollment.CourseId })
                .IsUnique();

            modelbuilder.Entity<Rating>()
                .HasIndex(rating => new { rating.CourseId, rating.UserId })
                .IsUnique();

            modelbuilder.Entity<LessonProgress>()
                .HasIndex(lessonProgress => new { lessonProgress.UserId, lessonProgress.LessonId })
                .IsUnique();

            modelbuilder.Entity<Course>()
                .HasOne<Category>()
                .WithMany()
                .HasForeignKey(course => course.CategoryId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelbuilder.Entity<Module>()
                .HasOne<Course>()
                .WithMany()
                .HasForeignKey(module => module.CourseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict); 

            modelbuilder.Entity<Lesson>()
                .HasOne<Module>()
                .WithMany()
                .HasForeignKey(lesson => lesson.ModuleId)
                .IsRequired();

            modelbuilder.Entity<Instructor>()
                .HasOne<Course>()
                .WithMany()
                .HasForeignKey(instructor => instructor.CourseId)
                .IsRequired();

            modelbuilder.Entity<Instructor>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(instructor => instructor.UserId)
                .IsRequired();

            

            modelbuilder.Entity<Instructor>()
                .HasIndex(instructor => new { instructor.UserId, instructor.CourseId })
                .IsUnique();

            modelbuilder.Entity<CourseEnrollment>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(enrollment => enrollment.UserId)
                .IsRequired();

            modelbuilder.Entity<CourseEnrollment>()
                .HasOne<Course>()
                .WithMany()
                .HasForeignKey(enrollment => enrollment.CourseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict); 

            modelbuilder.Entity<Rating>()
                .HasOne<Course>()
                .WithMany()
                .HasForeignKey(rating => rating.CourseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict); 

            modelbuilder.Entity<Rating>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(rating => rating.UserId)
                .IsRequired();

            modelbuilder.Entity<InstructorBio>()
                .HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<InstructorBio>(bio => bio.UserId)
                .IsRequired();


            modelbuilder.Entity<LessonProgress>()
                .HasOne<Lesson>()
                .WithMany()
                .HasForeignKey(progress => progress.LessonId)
                .IsRequired();

            modelbuilder.Entity<LessonProgress>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(progress => progress.UserId)
                .IsRequired();

            modelbuilder.Entity<Comment>()
                .HasOne<Lesson>()
                .WithMany()
                .HasForeignKey(comment => comment.LessonId)
                .IsRequired();

            modelbuilder.Entity<Comment>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(comment => comment.UserId)
                .IsRequired();

            modelbuilder.Entity<Comment>()
               .HasOne<Comment>()
               .WithMany()
               .HasForeignKey(comment => comment.ParentCommentId)
               .OnDelete(DeleteBehavior.Restrict);

            modelbuilder.HasPostgresExtension("citext");

            modelbuilder.Entity<Category>()
                .Property(category => category.Name)
                .HasColumnType("citext");

            modelbuilder.Entity<Category>()
                .HasIndex(category => category.Name)
                .IsUnique();
        }


    }

}

