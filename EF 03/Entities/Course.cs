using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EF_03.Entities.Enums.OnlineLearningPlatform.Entities.Enums;
using EF_03.Entities.OnlineLearningPlatform.Entities.Enums;

namespace EF_03.Entities
{
    namespace OnlineLearningPlatform.Entities
    {
        public class Course
        {
            public int CourseId { get; set; }

            public string Title { get; set; } = null!;

            public string? Description { get; set; }

            public decimal Price { get; set; }

            public CourseLevel Level { get; set; }

            public bool IsPublished { get; set; }

            public DateTime? PublishedDate { get; set; }

            public int InstructorId { get; set; }

            public Instructor Instructor { get; set; } = null!;

            public int CategoryId { get; set; }

            public Category Category { get; set; } = null!;

            public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        }
    }   
}
