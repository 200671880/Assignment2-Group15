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
