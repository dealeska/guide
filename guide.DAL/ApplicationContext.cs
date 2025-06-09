using guide.DAL.entities;
using Microsoft.EntityFrameworkCore;
using System;

namespace guide.DAL
{
	public class ApplicationContext : DbContext
	{
		public DbSet<Course> Courses { get; set; }
		public DbSet<Attachment> Attachments { get; set; }
		public DbSet<CourseStep> CourseSteps { get; set; }
		public DbSet<Review> Reviews { get; set; }
		public DbSet<User> Users { get; set; }
		public DbSet<Mark> Marks { get; set; }

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseMySql(@"Server=localhost; Database=GuideDB; Uid=root; Pwd=want./1007;", new MySqlServerVersion(new Version(8, 0, 20)));
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Review>().Property("UserId").IsRequired();
			modelBuilder.Entity<CourseStep>().Property("CourseId").IsRequired();
			modelBuilder.Entity<Attachment>().Property("CourseStepId").IsRequired();
			modelBuilder.Entity<Course>().Property<DateTime>("DateCreation").IsRequired();
			modelBuilder.Entity<Review>().Property<DateTime>("DateCreation").IsRequired();

			modelBuilder.Entity<Mark>().HasKey("UserId", "CourseId");
			
		}
	}
}
