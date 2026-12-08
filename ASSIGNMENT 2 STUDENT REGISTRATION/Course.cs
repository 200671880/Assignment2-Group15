
using System;

namespace ASSIGNMENT_2_STUDENT_REGISTRATION
{
    public class Course
    {
        // Course information

        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public int Credits { get; set; }

        // Constructor

        public Course(string code, string name, int credits)
        {
            CourseCode = code;
            CourseName = name;
            Credits = credits;
        }

        // Display course information

        public void DisplayCourseInfo()
        {
            Console.WriteLine(
                $"{CourseCode,-12} {CourseName,-35} {Credits}");
        }
    }
}


