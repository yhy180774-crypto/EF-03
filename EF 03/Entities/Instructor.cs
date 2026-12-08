using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_03.Entities
{
    namespace OnlineLearningPlatform.Entities
    {
        public class Instructor
        {
            public int InstructorId { get; set; }

            public string FullName { get; set; } = null!;

            public string Email { get; set; } = null!;

            public string? Bio { get; set; }

            public DateTime JoinedDate { get; set; }

            public ICollection<Course> Courses { get; set; } = new List<Course>();
        }
    }
}
