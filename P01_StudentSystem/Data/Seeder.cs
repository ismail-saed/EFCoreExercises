using P01_StudentSystem.Models;

namespace P01_StudentSystem.Data;

public static class Seeder
{
    public static void Seed(StudentSystemContext context)
    {
        if (context.Students.Any() || context.Courses.Any())
        {
            return;
        }

        var ahmed = new Student { Name = "Ahmed Ali", PhoneNumber = "0101234567", RegisteredOn = new DateTime(2026, 9, 1), Birthday = new DateTime(2003, 4, 12) };
        var mona = new Student { Name = "Mona Hassan", PhoneNumber = "0119876543", RegisteredOn = new DateTime(2026, 9, 5) };
        var omar = new Student { Name = "Omar Samy", RegisteredOn = new DateTime(2026, 9, 10), Birthday = new DateTime(2002, 11, 3) };

        var csharp = new Course { Name = "C# Fundamentals", Description = "Basics of C#", StartDate = new DateTime(2026, 10, 1), EndDate = new DateTime(2026, 11, 30), Price = 1500m };
        var efCore = new Course { Name = "Entity Framework Core", StartDate = new DateTime(2026, 12, 1), EndDate = new DateTime(2027, 1, 31), Price = 2000m };

        context.Students.AddRange(ahmed, mona, omar);
        context.Courses.AddRange(csharp, efCore);

        context.Resources.AddRange(
            new Resource { Name = "Intro video", Url = "https://example.com/intro.mp4", ResourceType = ResourceType.Video, Course = csharp },
            new Resource { Name = "OOP slides", Url = "https://example.com/oop.pptx", ResourceType = ResourceType.Presentation, Course = csharp },
            new Resource { Name = "Migrations guide", Url = "https://example.com/migrations.pdf", ResourceType = ResourceType.Document, Course = efCore });

        context.StudentCourses.AddRange(
            new StudentCourse { Student = ahmed, Course = csharp },
            new StudentCourse { Student = ahmed, Course = efCore },
            new StudentCourse { Student = mona, Course = csharp },
            new StudentCourse { Student = omar, Course = efCore });

        context.HomeworkSubmissions.AddRange(
            new Homework { Content = "files/ahmed-hw1.zip", ContentType = ContentType.Zip, SubmissionTime = new DateTime(2026, 10, 15, 18, 30, 0), Student = ahmed, Course = csharp },
            new Homework { Content = "files/mona-hw1.pdf", ContentType = ContentType.Pdf, SubmissionTime = new DateTime(2026, 10, 16, 9, 0, 0), Student = mona, Course = csharp });

        context.SaveChanges();
    }
}
