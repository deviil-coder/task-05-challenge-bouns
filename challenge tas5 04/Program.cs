using System.Reflection;

namespace bonus4
{
    class Instructor
    {
        public int InstructorId { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }


        public void PrintDetails()
        {
            Console.WriteLine($"ID: {InstructorId}, Name: {Name}, Specialization: {Specialization}");
        }
    }
    class Course
    {

        public void PrintDetails()
        {
            Console.WriteLine($"ID: {CourseId}, Title: {Title}, Instructor: {Instructor.Name}");
        }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public Instructor Instructor { get; set; }

    }
    class Student
    {
        public Student(int studentId, string name, int age)
        {
            StudentId = studentId;
            Name = name;
            Age = age;
            Courses = new List<Course>();
        }

        public void PrintDetails()
        {
            Console.WriteLine($"ID: {StudentId}, Name: {Name}, Courses: {Courses.Count}");
        }
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public List<Course> Courses { get; set; }
        public bool Enroll(Course course)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == course.CourseId)
                {
                    return false;
                }
            }
            Courses.Add(course);
            return true;
        }
    }
    class school
    {

        public List<Student> Students { get; set; }
        public List<Instructor> Instructors { get; set; }
        public List<Course> Courses { get; set; }
        public school()
        {
            Students = new List<Student>();
            Instructors = new List<Instructor>();
            Courses = new List<Course>();
        }
        public bool AddStudent(Student student)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].StudentId == student.StudentId)
                {
                    return false;
                }
            }
            Students.Add(student);
            return true;
        }
        public bool AddCourse(Course course)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == course.CourseId)
                {
                    return false;
                }
            }
            Courses.Add(course);
            return true;
        }
        public bool AddInstructor(Instructor instructor)
        {
            for (int i = 0; i < Instructors.Count; i++)
            {
                if (Instructors[i].InstructorId == instructor.InstructorId)
                {
                    return false;
                }
            }
            Instructors.Add(instructor);
            return true;
        }
        public Student FindStudent(int studentId)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].StudentId == studentId)
                {
                    return Students[i];
                }
            }
            return null;
        }
        public Course FindCourse(int courseId)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == courseId)
                {
                    return Courses[i];
                }
            }
            return null;
        }
        public Instructor FindInstructor(int instructorId)
        {
            for (int i = 0; i < Instructors.Count; i++)
            {
                if (Instructors[i].InstructorId == instructorId)
                {
                    return Instructors[i];
                }
            }
            return null;
        }
        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);
            Course course = FindCourse(courseId);
            if (student == null || course == null)
            {
                return false;
            }
            return student.Enroll(course);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            school mySchool = new school();
            int x;
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll students in course");
                Console.WriteLine("5. Showw all students");
                Console.WriteLine("6. Showw all courses");
                Console.WriteLine("7. Showw all instructors");
                Console.WriteLine("8. find student by id or name");
                Console.WriteLine("9. find course by id or name");
                Console.WriteLine("10. Exit");
                x = Convert.ToInt32(Console.ReadLine());
                switch (x)
                {
                    case 1:
                        Console.Write("ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Name: ");
                        string name = Console.ReadLine();

                        Console.Write("Age: ");
                        int age = Convert.ToInt32(Console.ReadLine());

                        mySchool.AddStudent(new Student(id, name, age));
                        break;
                    case 2:
                        Console.Write("ID: ");
                        int insId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Name: ");
                        string insName = Console.ReadLine();
                        Console.Write("Specialization: ");
                        string specialization = Console.ReadLine();

                        mySchool.AddInstructor(new Instructor { InstructorId = insId, Name = insName, Specialization = specialization });
                        break;
                    case 3:
                        Console.Write("ID: ");
                        int courseId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Title: ");
                        string title = Console.ReadLine();
                        Console.Write("Instructor ID: ");
                        int instructorId = Convert.ToInt32(Console.ReadLine());
                        Instructor instructor = mySchool.FindInstructor(instructorId);
                        if (instructor != null)
                        {
                            mySchool.AddCourse(new Course { CourseId = courseId, Title = title, Instructor = instructor });
                        }
                        else
                        {
                            Console.WriteLine("Instructor not found.");
                        }
                        break;
                    case 4:
                        Console.Write("Student ID: ");
                        int stuId = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Course ID: ");
                        int courId = Convert.ToInt32(Console.ReadLine());
                        if (mySchool.EnrollStudentInCourse(stuId, courId))
                        {
                            Console.WriteLine("Enrollment successful.");
                        }
                        else
                        {
                            Console.WriteLine("Enrollment failed.");
                        }
                        break;
                    case 5:
                        for (int i = 0; i < mySchool.Students.Count; i++)
                        {
                            mySchool.Students[i].PrintDetails();
                        }
                        break;
                    case 6:
                        for (int i = 0; i < mySchool.Courses.Count; i++)
                        {
                            mySchool.Courses[i].PrintDetails();
                        }
                        break;
                    case 7:
                        for (int i = 0; i < mySchool.Instructors.Count; i++)
                        {
                            mySchool.Instructors[i].PrintDetails();
                        }
                        break;
                    case 8:
                        Console.Write("Enter Student ID: ");
                        int searchStudentId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Student Name: ");
                        string searchStudentName = Console.ReadLine();

                        Student foundStudent = mySchool.FindStudent(searchStudentId);

                        if (foundStudent != null)
                        {
                            if (foundStudent.Name == searchStudentName)
                            {
                                foundStudent.PrintDetails();
                            }
                            else
                            {
                                foundStudent.PrintDetails();
                            }
                        }
                        else
                        {
                            Console.WriteLine("Student not found.");
                        }
                        break;

                    case 9:
                        Console.Write("Enter Course ID: ");
                        int searchCourseId = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter Course Title: ");
                        string searchCourseTitle = Console.ReadLine();
                        Course foundCourse = mySchool.FindCourse(searchCourseId);
                        if (foundCourse != null && foundCourse.Title == searchCourseTitle)
                        {
                            foundCourse.PrintDetails();
                        }
                        else
                        {
                            Console.WriteLine("Course not found.");
                        }
                        break;
                    case 10:
                        exit = true;
                        break;
                }
            }
        }
    }
}