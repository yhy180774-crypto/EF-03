using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_03.Configurations
{
    using EF_03.Entities.OnlineLearningPlatform.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using OnlineLearningPlatform.Entities;

    namespace OnlineLearningPlatform.Configurations
    {
        public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
        {
            public void Configure(EntityTypeBuilder<Instructor> builder)
            {
                builder.HasKey(i => i.InstructorId);

                builder.Property(i => i.FullName)
                    .IsRequired()
                    .HasMaxLength(150);

                builder.Property(i => i.Email)
                    .IsRequired()
                    .HasMaxLength(200);

                builder.Property(i => i.Bio)
                    .HasMaxLength(500);

                builder.Property(i => i.JoinedDate)
                    .IsRequired();
            }
        }
    }
}
