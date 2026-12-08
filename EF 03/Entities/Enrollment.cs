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
        public class Enrollment
        {
            public int StudentId { get; set; }

            public int CourseId { get; set; }

            public DateTime EnrollmentDate { get; set; }

            public decimal Progress { get; set; }

            public EnrollmentStatus Status { get; set; }

            public decimal? FinalGrade { get; set; }

            public Student Student { get; set; } = null!;

            public Course Course { get; set; } = null!;
        }
    }
}
