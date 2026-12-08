using EF_03.Entities.OnlineLearningPlatform.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_03.Configurations
{
    namespace OnlineLearningPlatform.Configurations
    {
        public class CourseConfiguration : IEntityTypeConfiguration<Course>
        {
            public void Configure(EntityTypeBuilder<Course> builder)
            {
                builder.HasKey(c => c.CourseId);

                builder.Property(c => c.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                builder.Property(c => c.Description)
                    .HasMaxLength(1000);

                builder.Property(c => c.Price)
                    .HasPrecision(10, 2);

                builder.Property(c => c.Level)
                    .IsRequired();

                builder.Property(c => c.IsPublished)
                    .IsRequired();

                builder.Property(c => c.PublishedDate)
                    .IsRequired(false);

                builder.HasOne(c => c.Instructor)
                    .WithMany(i => i.Courses)
                    .HasForeignKey(c => c.InstructorId)
                    .OnDelete(DeleteBehavior.Restrict);

                builder.HasOne(c => c.Category)
                    .WithMany(c => c.Courses)
                    .HasForeignKey(c => c.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            }
        }
    }
}
