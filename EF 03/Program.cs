using EF_03.Data.OnlineLearningPlatform.Data;
using OnlineLearningPlatform.Operations;

namespace EF_03
{
namespace OnlineLearningPlatform
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                using var db = new AppDbContext();

                var operations = new PlatformOperations(db);

                Console.WriteLine("========== CREATE ==========");

                // 1. Add Instructor
                int instructorId = operations.AddInstructor();

                // 2. Add Course
                // Category ID 3 exists in Seed Data.
                int newCourseId = operations.AddCourse(instructorId, 3);

                // 3. Add Students
                var studentIds = operations.AddStudents();

                // 4. Enroll Students
                // Course ID 1 is already published in Seed Data.
                operations.EnrollStudent(studentIds[0], 1);
                operations.EnrollStudent(studentIds[1], 1);

                Console.WriteLine("\n========== READ ==========");

                // 5. Find Course
                operations.FindCourse(1, "C# Basics");

                // 6. Filter Courses
                operations.FilterCourses(100, 1000);

                // 7. Print Categories
                operations.PrintCategories(1);

                // 8. Print Course Roster
                operations.PrintCourseRoster(1);

                Console.WriteLine("\n========== UPDATE ==========");

                // 9. Change Course Price
                operations.ChangePrice(1, 600);

                // 10. Update Progress
                operations.UpdateProgress(studentIds[0], 1, 100);

                // 11. Publish Course
                if (newCourseId != 0)
                {
                    operations.PublishCourse(newCourseId);
                }

                Console.WriteLine("\n========== DELETE ==========");

                // 12. Unenroll Student
                operations.UnenrollStudent(studentIds[1], 1);

                // 13. Try to delete a category that has sub-categories.
                operations.TryDeleteCategory(1);

                // 14. Safe category deletion
                operations.SafeDeleteCategory(3);

                // 15. Delete Course
                // Course 1 still has one enrollment.
                operations.DeleteCourse(1);

                Console.WriteLine("\nAll operations finished.");
            }
        }
    }



}
