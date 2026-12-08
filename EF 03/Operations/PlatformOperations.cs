using EF_03.Data.OnlineLearningPlatform.Data;
using EF_03.Entities.Enums.OnlineLearningPlatform.Entities.Enums;
using EF_03.Entities.OnlineLearningPlatform.Entities;
using Microsoft.EntityFrameworkCore;

namespace OnlineLearningPlatform.Operations
    {
        public class PlatformOperations
        {
            private readonly AppDbContext db;

            public PlatformOperations(AppDbContext context)
            {
                db = context;
            }

            // ==================== CREATE ====================

           
            public int AddInstructor()
            {
                var instructor = new Instructor
                {
                    FullName = "Mohamed Ali",
                    Email = "mohamed@example.com",
                    Bio = "Backend Developer",
                    JoinedDate = DateTime.Now
                };

                db.Instructors.Add(instructor);
                db.SaveChanges();

                Console.WriteLine($"Instructor added. ID = {instructor.InstructorId}");

                return instructor.InstructorId;
            }

           
            public int AddCourse(int instructorId, int categoryId)
            {
                var instructor = db.Instructors.Find(instructorId);
                var category = db.Categories.Find(categoryId);

                if (instructor == null)
                {
                    Console.WriteLine("Instructor not found. Course was not added.");
                    return 0;
                }

                if (category == null)
                {
                    Console.WriteLine("Category not found. Course was not added.");
                    return 0;
                }

                var course = new Course
                {
                    Title = "ASP.NET Core",
                    Description = "Learn ASP.NET Core",
                    Price = 750,
                    Level = CourseLevel.Intermediate,
                    IsPublished = false,
                    PublishedDate = null,
                    InstructorId = instructorId,
                    CategoryId = categoryId
                };

                db.Courses.Add(course);
                db.SaveChanges();

                Console.WriteLine($"Course added. ID = {course.CourseId}");

                return course.CourseId;
            }

            public List<int> AddStudents()
            {
                var students = new List<Student>
            {
                new Student
                {
                    FullName = "Ali Hassan",
                    Email = "ali@example.com",
                    DateOfBirth = new DateTime(2002, 5, 10)
                },
                new Student
                {
                    FullName = "Sara Ahmed",
                    Email = "sara@example.com",
                    DateOfBirth = new DateTime(2003, 3, 15)
                },
                new Student
                {
                    FullName = "Omar Khaled",
                    Email = "omar@example.com",
                    DateOfBirth = new DateTime(2001, 8, 20)
                }
            };

                db.Students.AddRange(students);
                db.SaveChanges();

                foreach (var student in students)
                {
                    Console.WriteLine(
                        $"Student: {student.FullName}, ID = {student.StudentId}");
                }

                return students.Select(s => s.StudentId).ToList();
            }

            public void EnrollStudent(int studentId, int courseId)
            {
                var student = db.Students.Find(studentId);
                var course = db.Courses.Find(courseId);

                if (student == null)
                {
                    Console.WriteLine("Enrollment refused: Student not found.");
                    return;
                }

                if (course == null)
                {
                    Console.WriteLine("Enrollment refused: Course not found.");
                    return;
                }

                if (!course.IsPublished)
                {
                    Console.WriteLine("Enrollment refused: Course is not published.");
                    return;
                }

                var alreadyEnrolled = db.Enrollments.Any(e =>
                    e.StudentId == studentId && e.CourseId == courseId);

                if (alreadyEnrolled)
                {
                    Console.WriteLine("Enrollment refused: Student is already enrolled.");
                    return;
                }

                var enrollment = new Enrollment
                {
                    StudentId = studentId,
                    CourseId = courseId,
                    EnrollmentDate = DateTime.Now,
                    Progress = 0,
                    Status = EnrollmentStatus.Active,
                    FinalGrade = null
                };

                db.Enrollments.Add(enrollment);
                db.SaveChanges();

                Console.WriteLine("Student enrolled successfully.");
            }

            // ==================== READ ====================

            public void FindCourse(int courseId, string title)
            {
                var courseById = db.Courses.Find(courseId);

                if (courseById == null)
                    Console.WriteLine("Course ID not found.");
                else
                    Console.WriteLine($"Found by ID: {courseById.Title}");

                var courseByTitle = db.Courses.FirstOrDefault(
                    c => c.Title == title);

                if (courseByTitle == null)
                    Console.WriteLine("Course title not found.");
                else
                    Console.WriteLine($"Found by title: {courseByTitle.Title}");
            }

          
            public void FilterCourses(decimal minPrice, decimal maxPrice)
            {
                var courses = db.Courses
                    .Where(c => c.Price >= minPrice && c.Price <= maxPrice)
                    .OrderByDescending(c => c.Price)
                    .Select(c => new
                    {
                        c.Title,
                        c.Level,
                        c.Price
                    })
                    .ToList();

                foreach (var course in courses)
                {
                    Console.WriteLine(
                        $"{course.Title} | {course.Level} | {course.Price}");
                }
            }

            
            public void PrintCategories(int categoryId)
            {
                Console.WriteLine("Direct Sub-categories:");

                var subCategories = db.Categories
                    .Where(c => c.ParentCategoryId == categoryId)
                    .ToList();

                foreach (var category in subCategories)
                {
                    Console.WriteLine(category.Name);
                }

                Console.WriteLine("Top-level Categories:");

                var topCategories = db.Categories
                    .Where(c => c.ParentCategoryId == null)
                    .ToList();

                foreach (var category in topCategories)
                {
                    Console.WriteLine(category.Name);
                }
            }

         
            public void PrintCourseRoster(int courseId)
            {
                var studentIds = db.Enrollments
                    .Where(e => e.CourseId == courseId)
                    .Select(e => e.StudentId)
                    .ToList();

                var students = db.Students
                    .Where(s => studentIds.Contains(s.StudentId))
                    .ToList();

                Console.WriteLine($"Number of enrolled students: {studentIds.Count}");

                foreach (var student in students)
                {
                    Console.WriteLine(student.FullName);
                }
            }

            // ==================== UPDATE ====================

            public void ChangePrice(int courseId, decimal newPrice)
            {
                var course = db.Courses.Find(courseId);

                if (course == null)
                {
                    Console.WriteLine("Course not found.");
                    return;
                }

                if (newPrice < 0)
                {
                    Console.WriteLine("Invalid price.");
                    return;
                }

                course.Price = newPrice;
                db.SaveChanges();

                Console.WriteLine("Course price updated successfully.");
            }

            public void UpdateProgress(int studentId, int courseId, decimal newProgress)
            {
                if (newProgress < 0 || newProgress > 100)
                {
                    Console.WriteLine("Progress must be between 0 and 100.");
                    return;
                }

                var enrollment = db.Enrollments.Find(studentId, courseId);

                if (enrollment == null)
                {
                    Console.WriteLine("Enrollment not found.");
                    return;
                }

                enrollment.Progress = newProgress;

                if (newProgress == 100)
                {
                    enrollment.Status = EnrollmentStatus.Completed;
                }
                else if (enrollment.Status == EnrollmentStatus.Completed)
                {
                    enrollment.Status = EnrollmentStatus.Active;
                    enrollment.FinalGrade = null;
                }

                db.SaveChanges();

                Console.WriteLine("Progress updated successfully.");
            }

            public void PublishCourse(int courseId)
            {
                var course = db.Courses.Find(courseId);

                if (course == null)
                {
                    Console.WriteLine("Course not found.");
                    return;
                }

                course.IsPublished = true;
                course.PublishedDate = DateTime.Now;

                db.SaveChanges();

                Console.WriteLine("Course published successfully.");
            }

            // ==================== DELETE ====================

            public void UnenrollStudent(int studentId, int courseId)
            {
                var enrollment = db.Enrollments.Find(studentId, courseId);

                if (enrollment == null)
                {
                    Console.WriteLine("Enrollment not found.");
                    return;
                }

                db.Enrollments.Remove(enrollment);
                db.SaveChanges();

                Console.WriteLine("Student unenrolled successfully.");
            }

            public void TryDeleteCategory(int categoryId)
            {
                var category = db.Categories.Find(categoryId);

                if (category == null)
                {
                    Console.WriteLine("Category not found.");
                    return;
                }

                db.Categories.Remove(category);

                try
                {
                    db.SaveChanges();
                    Console.WriteLine("Category deleted.");
                }
                catch (DbUpdateException ex)
                {
                    Console.WriteLine("Cannot delete this category.");
                    Console.WriteLine(ex.InnerException?.Message ?? ex.Message);

                    db.Entry(category).State = EntityState.Detached;
                }
            }

            public void SafeDeleteCategory(int categoryId)
            {
                var category = db.Categories.Find(categoryId);

                if (category == null)
                {
                    Console.WriteLine("Category not found.");
                    return;
                }

                bool hasSubCategories = db.Categories
                    .Any(c => c.ParentCategoryId == categoryId);

                if (hasSubCategories)
                {
                    Console.WriteLine(
                        "Cannot delete category because it has sub-categories.");
                    return;
                }

                bool hasCourses = db.Courses
                    .Any(c => c.CategoryId == categoryId);

                if (hasCourses)
                {
                    Console.WriteLine(
                        "Cannot delete category because it contains courses.");
                    return;
                }

                db.Categories.Remove(category);
                db.SaveChanges();

                Console.WriteLine("Category deleted successfully.");
            }

            public void DeleteCourse(int courseId)
            {
                var course = db.Courses.Find(courseId);

                if (course == null)
                {
                    Console.WriteLine("Course not found.");
                    return;
                }

                int beforeCount = db.Enrollments
                    .Count(e => e.CourseId == courseId);

                Console.WriteLine($"Enrollments before delete: {beforeCount}");

                db.Courses.Remove(course);
                db.SaveChanges();

                int afterCount = db.Enrollments
                    .Count(e => e.CourseId == courseId);

                Console.WriteLine($"Enrollments after delete: {afterCount}");
            }
        }
    }


