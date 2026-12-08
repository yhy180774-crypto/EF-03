using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_03.Entities
{
    namespace OnlineLearningPlatform.Entities
    {
        public class Category
        {
            public int CategoryId { get; set; }

            public string Name { get; set; } = null!;

            public string? Description { get; set; }

            public int? ParentCategoryId { get; set; }

            public Category? ParentCategory { get; set; }

            public ICollection<Category> SubCategories { get; set; } = new List<Category>();

            public ICollection<Course> Courses { get; set; } = new List<Course>();
        }
    }
}
