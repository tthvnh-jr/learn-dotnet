

using FirstConsoleApp;

public class Program
{
    public static void Main(string[] args)
    {
        // This is a simple console application that prints "Hello, World!" to the console.
        System.Console.WriteLine("Hello, World!");

        Console.Write("Enter name: ");
        string name = Console.ReadLine();

        Console.Write("Enter age: ");
        int age = Int32.Parse(Console.ReadLine());

        Console.Write("Enter gpa: ");
        double gpa = double.Parse(Console.ReadLine());

        // Dat LT - age 22 - gpa 3.5
        Console.WriteLine(name + " - age " + age + " - gpa " + gpa);

        // string interpolation 
        Console.WriteLine($@"Ten {name} 
- age {age} 
- gpa {gpa}");


        Console.WriteLine("Test Student Object");
        Student student = new Student();

        Console.Write("Enter name: ");
        student.Name = Console.ReadLine();
        Console.Write("Enter age: ");
        student.Age = Int32.Parse(Console.ReadLine());
        Console.Write("Enter gpa: ");
        student.Gpa = double.Parse(Console.ReadLine());


        Console.WriteLine(student.Name);


        Console.WriteLine($"Ten {student.Name} - age {student.Age} - gpa {student.Gpa}");

        // Object Initialize
        Student student2 = new Student()
        {
            Name = "Dat LT",
            Age = 30,
            Gpa = 3.9
        };

        Console.WriteLine($"Student 2 - Ten {student2.Name} - age {student2.Age} - gpa {student2.Gpa}");

        Console.WriteLine("====== Test Student Array ======");
        Student[] students = new Student[10]
        {
            new Student { Name = "Nguyen Van A", Age = 18, Gpa = 3.5 },
            new Student { Name = "Tran Thi B", Age = 19, Gpa = 3.8 },
            new Student { Name = "Le Van C", Age = 20, Gpa = 2.9 },
            new Student { Name = "Pham Thi D", Age = 21, Gpa = 3.2 },
            new Student { Name = "Hoang Van E", Age = 22, Gpa = 3.0 },
            new Student { Name = "Dang Thi F", Age = 18, Gpa = 2.5 },
            new Student { Name = "Vu Van G", Age = 19, Gpa = 3.9 },
            new Student { Name = "Ngo Thi H", Age = 20, Gpa = 3.4 },
            new Student { Name = "Do Van I", Age = 21, Gpa = 2.7 },
            new Student { Name = "Bui Thi J", Age = 22, Gpa = 3.6 }
        };

        for (int i = 0; i < students.Length; i++)
        {
            var currentStudent = students[i];
            Console.WriteLine($"Student 2 - Ten {currentStudent.Name} - age {currentStudent.Age} - gpa {currentStudent.Gpa}");
        }

        // dem so luong sv gpa tu 3 tro len
        int count = 0;
        foreach (var stu in students)
        {
            if (stu.Gpa >= 3)
            {
                count++;
            }
        }
        Console.WriteLine($"Num of good student {count}");

        // in ra danh sach sv gioi (gpa tu 3 tro len)
        List<Student> goodStudents = new List<Student>();

        foreach (var stu in students)
        {
            if (stu.Gpa >= 3)
            {
                goodStudents.Add(stu);
                //goodStudents.Add(1);
            }
        }

        foreach (var stu in goodStudents)
        {
            Console.WriteLine(stu);
        }

        // tim sv nho tuoi nhat
        // int minAge = students[0].Age;
        // Student youngestStudent = students[0];
        foreach (var stu in students)
        {

        }
        // tinh trung binh gpa trong lop
        double totalGPA = 0;

        var notGoodStudents = from stu in students
                              where stu.Gpa < 3
                              select stu;

        Console.WriteLine("Test LINQ");
        foreach (var stu in notGoodStudents)
        {
            Console.WriteLine($"{stu.Name} - {stu.Age} - {stu.Gpa}");
        }
        Console.WriteLine("Test LINQ - Arrow function");

        var goodStudents2 = students
            .OrderBy(x => x.Name)
            .OrderBy(x => x.Age)
            .Where(x => x.Gpa >= 3);
        foreach (var stu in goodStudents2)
        {
            Console.WriteLine($"{stu.Name} - {stu.Age} - {stu.Gpa}");
        }

        var firstGoodStudent = students.FirstOrDefault(x => x.Gpa >= 3);
        Console.WriteLine("First good student "
            + $"{firstGoodStudent.Name} - {firstGoodStudent.Age} - {firstGoodStudent.Gpa}");

        var isAllStudentGood = students.All(x => x.Gpa >= 2);
        Console.WriteLine("isAllStudentGood " + isAllStudentGood);

        totalGPA = students
            .Where(x => x.Gpa >= 3)
            .Sum(x => x.Gpa);
        Console.WriteLine("totalGPA of good student: " + totalGPA);

    }

}
