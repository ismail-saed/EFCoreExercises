using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using P01_StudentSystem.Data;
using P01_StudentSystem.Models;

// علشان الأسماء العربي تتقري صح في كونسول ويندوز
if (OperatingSystem.IsWindows())
{
    Console.InputEncoding = Encoding.Unicode;
    Console.OutputEncoding = Encoding.Unicode;
}

using var context = new StudentSystemContext();
context.Database.Migrate();
Seeder.Seed(context);

while (true)
{
    Console.WriteLine("\n1) Add student  2) Add course  3) List all  0) Exit");
    Console.Write("Choice: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1": AddStudent(); break;
        case "2": AddCourse(); break;
        case "3": ListAll(); break;
        case "0": return;
        default: Console.WriteLine("Invalid choice."); break;
    }
}

void AddStudent()
{
    var student = new Student
    {
        Name = ReadRequired("Name", 100),
        PhoneNumber = ReadPhone(),
        Birthday = ReadOptionalDate("Birthday (yyyy-MM-dd, empty to skip)"),
        RegisteredOn = DateTime.Now
    };

    context.Students.Add(student);
    context.SaveChanges();
    Console.WriteLine($"Saved student #{student.StudentId}");
}

void AddCourse()
{
    var name = ReadRequired("Name", 80);

    Console.Write("Description (empty to skip): ");
    var description = Console.ReadLine()?.Trim();

    var start = ReadDate("Start date (yyyy-MM-dd)");
    var end = ReadDate("End date (yyyy-MM-dd)");
    while (end < start)
    {
        Console.WriteLine("End date cannot be before start date.");
        end = ReadDate("End date (yyyy-MM-dd)");
    }

    var course = new Course
    {
        Name = name,
        Description = string.IsNullOrEmpty(description) ? null : description,
        StartDate = start,
        EndDate = end,
        Price = ReadPrice()
    };

    context.Courses.Add(course);
    context.SaveChanges();
    Console.WriteLine($"Saved course #{course.CourseId}");
}

void ListAll()
{
    Console.WriteLine("\nStudents:");
    foreach (var s in context.Students.ToList())
    {
        Console.WriteLine($"  {s.StudentId}. {s.Name} - {s.PhoneNumber ?? "no phone"}");
    }

    Console.WriteLine("Courses:");
    foreach (var c in context.Courses.ToList())
    {
        Console.WriteLine($"  {c.CourseId}. {c.Name} - {c.Price:F2}");
    }
}

string ReadRequired(string label, int maxLength)
{
    while (true)
    {
        Console.Write($"{label}: ");
        var value = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(value) && value.Length <= maxLength)
        {
            return value;
        }

        Console.WriteLine($"Required, up to {maxLength} characters.");
    }
}

string? ReadPhone()
{
    while (true)
    {
        Console.Write("Phone (10 digits, empty to skip): ");
        var value = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        if (value.Length == 10 && value.All(char.IsAsciiDigit))
        {
            return value;
        }

        Console.WriteLine("Phone must be exactly 10 digits.");
    }
}

bool TryDate(string? text, out DateTime date) =>
    DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

DateTime ReadDate(string label)
{
    while (true)
    {
        Console.Write($"{label}: ");
        if (TryDate(Console.ReadLine()?.Trim(), out var date))
        {
            return date;
        }

        Console.WriteLine("Invalid date.");
    }
}

DateTime? ReadOptionalDate(string label)
{
    while (true)
    {
        Console.Write($"{label}: ");
        var value = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        if (TryDate(value, out var date))
        {
            return date;
        }

        Console.WriteLine("Invalid date.");
    }
}

decimal ReadPrice()
{
    while (true)
    {
        Console.Write("Price: ");
        if (decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out var price) && price >= 0)
        {
            return price;
        }

        Console.WriteLine("Invalid price.");
    }
}
