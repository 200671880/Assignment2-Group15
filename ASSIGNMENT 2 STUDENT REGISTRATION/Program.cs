using System;
using System.Collections.Generic;
using System.Text;

namespace ASSIGNMENT_2_STUDENT_REGISTRATION
{
    class Program
    {
        // #################################################################
        // SECTION 1: DATA STORAGE
        // Lists that hold all students and courses while the program runs
        // #################################################################

        static List<Course> courses = new List<Course>();
        static List<Student> students = new List<Student>();


        // #################################################################
        // SECTION 2: MAIN PROGRAM
        // Program entry point: loads starting courses and runs the menu loop
        // #################################################################

        static void Main(string[] args)
        {
            // =====================================
            // INITIAL AVAILABLE COURSES
            // =====================================

            courses.Add(new Course("COMP1030", "Programming Fundamentals", 3));
            courses.Add(new Course("COMP1035", "Network Essentials", 3));
            courses.Add(new Course("COMP1045", "Computer Hardware", 3));
            courses.Add(new Course("COMP1050", "Web Development", 4));
            courses.Add(new Course("MATH1000", "Mathematics", 3));
            courses.Add(new Course("COMP1060", "Database Fundamentals", 3));
            courses.Add(new Course("COMP1070", "Software Development", 3));

            bool running = true;

            // =====================================
            // MAIN MENU LOOP
            // =====================================

            while (running)
            {
                DisplayDashboard();

                Console.Write("\nEnter your choice: ");
                string input = Console.ReadLine() ?? "";

                // EXCEPTION HANDLING: menu choice must be a number from 1 to 6

                int choice;

                try
                {
                    choice = int.Parse(input.Trim());
                }
                catch (FormatException)
                {
                    Console.WriteLine("\nError: Invalid menu choice. Please enter a number from 1 to 6.");
                    PauseForDashboard();
                    continue;
                }
                catch (OverflowException)
                {
                    Console.WriteLine("\nError: That number is too large. Please enter a number from 1 to 6.");
                    PauseForDashboard();
                    continue;
                }

                // MENU OPTIONS

                switch (choice)
                {
                    case 1:
                        RegisterStudent();
                        break;

                    case 2:
                        DisplayStudents();
                        break;

                    case 3:
                        DisplayCourses();
                        break;

                    case 4:
                        GenerateReport();
                        break;

                    case 5:
                        AddCourse();
                        break;

                    case 6:
                        running = false;
                        Console.WriteLine("\nThank you for using the Student Registration System!\nGoodbye!");
                        break;

                    default:
                        Console.WriteLine("\nError: Invalid choice. Please select 1 to 6.");
                        break;
                }

                if (running)
                {
                    PauseForDashboard();
                }
            }
        }


        // #################################################################
        // SECTION 3: INPUT VALIDATION HELPERS
        // Reusable methods that keep asking until the input is valid
        // (these contain the try-catch exception handling)
        // #################################################################

        // =====================================
        // PAUSE BEFORE RETURNING TO MENU
        // =====================================

        static void PauseForDashboard()
        {
            Console.WriteLine("\nPress ENTER to return to dashboard.");
            Console.ReadLine();
        }

        // =====================================
        // READ STUDENT ID (NUMBERS ONLY)
        // =====================================

        // Keeps asking until the user enters a whole-number Student ID.
        // Letters (or anything non-numeric) show an error and ask again.
        static string ReadStudentId()
        {
            while (true)
            {
                Console.Write("\nEnter Student Index Number: ");
                string input = (Console.ReadLine() ?? "").Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Error: Student number cannot be empty. Please try again.");
                    continue;
                }

                try
                {
                    int id = int.Parse(input);

                    if (id <= 0)
                    {
                        Console.WriteLine("Error: Student number must be a positive number. Please try again.");
                        continue;
                    }

                    return input;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Student number must contain digits only (no letters). Please try again.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Error: Student number is too large. Please try again.");
                }
            }
        }

        // =====================================
        // READ NON-EMPTY TEXT (NAMES, CODES)
        // =====================================

        // Keeps asking until the user enters something that is not empty.
        static string ReadNonEmptyText(string prompt, string errorMessage)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine(errorMessage);
                    continue;
                }

                return input;
            }
        }

        // =====================================
        // READ CREDIT HOURS (NUMBERS ONLY)
        // =====================================

        // Keeps asking until the user enters a positive whole number.
        static int ReadCredits()
        {
            while (true)
            {
                Console.Write("Enter Credit Hours: ");
                string input = (Console.ReadLine() ?? "").Trim();

                try
                {
                    int credits = int.Parse(input);

                    if (credits <= 0)
                    {
                        Console.WriteLine("Error: Credit hours must be greater than 0. Please try again.\n");
                        continue;
                    }

                    return credits;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Credit hours must be a number (no letters). Please try again.\n");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Error: Credit hours number is too large. Please try again.\n");
                }
            }
        }


        // #################################################################
        // SECTION 4: DISPLAY METHODS
        // Screens that show information (dashboard, courses, students)
        // #################################################################

        // =====================================
        // MAIN DASHBOARD
        // =====================================

        static void DisplayDashboard()
        {
            Console.Clear();

            Console.WriteLine("==================================================");
            Console.WriteLine("          STUDENT COURSE REGISTRATION");
            Console.WriteLine("==================================================");

            Console.WriteLine("\n                 MAIN DASHBOARD");
            Console.WriteLine("--------------------------------------------------");

            Console.WriteLine("1. Register Student");
            Console.WriteLine("2. View Registered Students");
            Console.WriteLine("3. View Available Courses");
            Console.WriteLine("4. Generate Registration Report");
            Console.WriteLine("5. Add New Course");
            Console.WriteLine("6. Exit");

            Console.WriteLine("--------------------------------------------------");

            Console.WriteLine("\nTotal Registered Students: " + students.Count);
            Console.WriteLine("Total Available Courses: " + courses.Count);

            Console.WriteLine("==================================================");
        }

        // =====================================
        // DISPLAY AVAILABLE COURSES
        // =====================================

        static void DisplayCourses()
        {
            Console.WriteLine("\n==================================================");
            Console.WriteLine("                AVAILABLE COURSES");
            Console.WriteLine("==================================================");

            Console.WriteLine(
                $"{"COURSE CODE",-12} {"COURSE NAME",-35} {"CREDITS"}");

            Console.WriteLine("--------------------------------------------------");

            foreach (Course course in courses)
            {
                course.DisplayCourseInfo();
            }

            Console.WriteLine("==================================================");
            Console.WriteLine("Total Available Courses: " + courses.Count);
        }

        // =====================================
        // DISPLAY REGISTERED STUDENTS
        // =====================================

        static void DisplayStudents()
        {
            Console.Clear();

            Console.WriteLine("==================================================");
            Console.WriteLine("               REGISTERED STUDENTS");
            Console.WriteLine("==================================================");

            if (students.Count == 0)
            {
                Console.WriteLine("\nNo students registered yet.");
                return;
            }

            foreach (Student student in students)
            {
                Console.WriteLine("\nStudent ID: " + student.StudentID);
                Console.WriteLine("Student Name: " + student.StudentName);

                Console.WriteLine("\nREGISTERED COURSES:");

                foreach (string code in student.GetRegisteredCourses())
                {
                    foreach (Course course in courses)
                    {
                        if (course.CourseCode.Equals(
                            code, StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine("Course Code: " + course.CourseCode);
                            Console.WriteLine("Course Name: " + course.CourseName);
                            Console.WriteLine("Credit Hours: " + course.Credits);
                        }
                    }
                }

                Console.WriteLine("------------------------------------------");
            }

            Console.WriteLine("\nTotal Registered Students: " + students.Count);
        }


        // #################################################################
        // SECTION 5: STUDENT REGISTRATION
        // Registering a new student and choosing their courses
        // #################################################################

        // =====================================
        // REGISTER STUDENT
        // =====================================

        static void RegisterStudent()
        {
            Console.Clear();

            Console.WriteLine("==================================================");
            Console.WriteLine("              STUDENT REGISTRATION");
            Console.WriteLine("==================================================");

            // ENTER STUDENT ID (numeric only, asks again on error)

            string studentID = ReadStudentId();

            // CHECK DUPLICATE STUDENT ID

            foreach (Student existingStudent in students)
            {
                if (existingStudent.StudentID.Equals(
                    studentID, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("\nError: This student number is already registered.");
                    return;
                }
            }

            // ENTER STUDENT NAME (asks again if empty)

            string studentName = ReadNonEmptyText(
                "Enter Student Name: ",
                "Error: Student name cannot be empty. Please enter a valid name.\n");

            // CREATE STUDENT

            Student newStudent = new Student(studentID, studentName);

            // DISPLAY AVAILABLE COURSES

            DisplayCourses();

            // ALLOW STUDENT TO SELECT COURSES

            bool selectingCourses = true;

            while (selectingCourses)
            {
                Console.Write("\nEnter Course Code to Register (or DONE to finish): ");

                string courseCode = (Console.ReadLine() ?? "").Trim();

                if (courseCode.Equals("DONE",
                    StringComparison.OrdinalIgnoreCase))
                {
                    if (newStudent.GetRegisteredCourses().Count == 0)
                    {
                        Console.WriteLine("\nError: Please register at least one course.");
                        continue;
                    }

                    selectingCourses = false;
                    break;
                }

                if (string.IsNullOrWhiteSpace(courseCode))
                {
                    Console.WriteLine("\nError: Course code cannot be empty.");
                    continue;
                }

                Course selectedCourse = null;

                foreach (Course course in courses)
                {
                    if (course.CourseCode.Equals(
                        courseCode, StringComparison.OrdinalIgnoreCase))
                    {
                        selectedCourse = course;
                        break;
                    }
                }

                // COURSE DOES NOT EXIST

                if (selectedCourse == null)
                {
                    Console.WriteLine("\nError: Course \"" + courseCode + "\" does not exist. Please try again.");
                    continue;
                }

                // REGISTER SELECTED COURSE

                bool added = newStudent.RegisterCourse(
                    selectedCourse.CourseCode);

                if (added)
                {
                    Console.WriteLine("\nCourse added to student registration.");
                    Console.WriteLine("Course Name: " + selectedCourse.CourseName);
                    Console.WriteLine("Credit Hours: " + selectedCourse.Credits);
                }
                else
                {
                    Console.WriteLine("\nThis student has already selected this course.");
                }
            }

            // GENERATE INDIVIDUAL REPORT

            GenerateStudentRegistrationReport(newStudent);

            // ASK FOR CONFIRMATION

            Console.WriteLine("\nPlease review your registration details.");

            Console.Write("Type CONFIRMED to complete registration: ");

            string confirmation = Console.ReadLine() ?? "";

            if (confirmation.Trim().Equals(
                "CONFIRMED", StringComparison.OrdinalIgnoreCase))
            {
                students.Add(newStudent);

                Console.WriteLine("\n==================================================");
                Console.WriteLine("       STUDENT REGISTRATION SUCCESSFUL!");
                Console.WriteLine("==================================================");

                Console.WriteLine("Student ID: " + newStudent.StudentID);
                Console.WriteLine("Student Name: " + newStudent.StudentName);

                Console.WriteLine("\nYour registration has been saved successfully.");
            }
            else
            {
                Console.WriteLine("\nRegistration cancelled.");
                Console.WriteLine("Student was not added to the system.");
            }
        }


        // #################################################################
        // SECTION 6: COURSE MANAGEMENT
        // Adding new courses to the system
        // #################################################################

        // =====================================
        // ADD NEW COURSE
        // =====================================

        static void AddCourse()
        {
            Console.Clear();

            Console.WriteLine("==================================================");
            Console.WriteLine("                 ADD NEW COURSE");
            Console.WriteLine("==================================================");

            // COURSE CODE (asks again if empty)

            string code = ReadNonEmptyText(
                "\nEnter Course Code: ",
                "Error: Course code cannot be empty. Please try again.");

            // CHECK DUPLICATE COURSE CODE

            foreach (Course course in courses)
            {
                if (course.CourseCode.Equals(
                    code, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("\nError: This course code already exists.");
                    return;
                }
            }

            // COURSE NAME (asks again if empty)

            string name = ReadNonEmptyText(
                "Enter Course Name: ",
                "Error: Course name cannot be empty. Please enter a valid course name.\n");

            // CREDIT HOURS (asks again if letters / invalid)

            int credits = ReadCredits();

            // CREATE AND ADD NEW COURSE

            Course newCourse = new Course(code, name, credits);

            courses.Add(newCourse);

            Console.WriteLine("\n==================================================");
            Console.WriteLine("          COURSE ADDED SUCCESSFULLY!");
            Console.WriteLine("==================================================");

            Console.WriteLine("Course Code: " + newCourse.CourseCode);
            Console.WriteLine("Course Name: " + newCourse.CourseName);
            Console.WriteLine("Credit Hours: " + newCourse.Credits);

            Console.WriteLine("\nTotal Available Courses: " + courses.Count);
        }


        // #################################################################
        // SECTION 7: REPORTS
        // Registration reports built with StringBuilder
        // #################################################################

        // =====================================
        // INDIVIDUAL REGISTRATION REPORT
        // USING STRINGBUILDER
        // =====================================

        static void GenerateStudentRegistrationReport(Student student)
        {
            StringBuilder report = new StringBuilder();

            report.AppendLine();
            report.AppendLine("==================================================");
            report.AppendLine("           STUDENT REGISTRATION REPORT");
            report.AppendLine("==================================================");

            report.AppendLine("Student ID: " + student.StudentID);
            report.AppendLine("Student Name: " + student.StudentName);

            report.AppendLine("\nREGISTERED COURSES:");

            int totalCredits = 0;

            foreach (string code in student.GetRegisteredCourses())
            {
                foreach (Course course in courses)
                {
                    if (course.CourseCode.Equals(
                        code, StringComparison.OrdinalIgnoreCase))
                    {
                        report.AppendLine("------------------------------------------");
                        report.AppendLine("Course Code: " + course.CourseCode);
                        report.AppendLine("Course Name: " + course.CourseName);
                        report.AppendLine("Credit Hours: " + course.Credits);

                        totalCredits += course.Credits;
                    }
                }
            }

            report.AppendLine("------------------------------------------");
            report.AppendLine("Total Credit Hours: " + totalCredits);
            report.AppendLine("==================================================");
            report.AppendLine("           PENDING CONFIRMATION");
            report.AppendLine("==================================================");

            Console.WriteLine(report.ToString());
        }

        // =====================================
        // GENERATE REPORT FOR ALL STUDENTS
        // USING STRINGBUILDER
        // =====================================

        static void GenerateReport()
        {
            Console.Clear();

            Console.WriteLine("==================================================");
            Console.WriteLine("             REGISTRATION REPORT");
            Console.WriteLine("==================================================");

            if (students.Count == 0)
            {
                Console.WriteLine("\nNo students have been registered yet.");
                return;
            }

            StringBuilder report = new StringBuilder();

            foreach (Student student in students)
            {
                report.AppendLine();
                report.AppendLine("Student ID: " + student.StudentID);
                report.AppendLine("Student Name: " + student.StudentName);

                report.AppendLine("\nRegistered Courses:");

                int totalCredits = 0;

                foreach (string code in student.GetRegisteredCourses())
                {
                    foreach (Course course in courses)
                    {
                        if (course.CourseCode.Equals(
                            code, StringComparison.OrdinalIgnoreCase))
                        {
                            report.AppendLine("------------------------------------------");
                            report.AppendLine("Course Code: " + course.CourseCode);
                            report.AppendLine("Course Name: " + course.CourseName);
                            report.AppendLine("Credit Hours: " + course.Credits);

                            totalCredits += course.Credits;
                        }
                    }
                }

                report.AppendLine("Total Credit Hours: " + totalCredits);
                report.AppendLine("------------------------------------------");
            }

            report.AppendLine("\nTotal Registered Students: " + students.Count);
            report.AppendLine("==================================================");

            Console.WriteLine(report.ToString());
        }
    }
}
