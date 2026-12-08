
using System.Collections.Generic;

namespace ASSIGNMENT_2_STUDENT_REGISTRATION
{
    public class Student
    {
        // Student information

        public string StudentID { get; set; }
        public string StudentName { get; set; }

        // Store registered courses

        private List<string> registeredCourses = new List<string>();

        // Constructor

        public Student(string id, string name)
        {
            StudentID = id;
            StudentName = name;
        }

        // Register a course

        public bool RegisterCourse(string courseCode)
        {
            if (registeredCourses.Contains(courseCode))
            {
                return false;
            }

            registeredCourses.Add(courseCode);
            return true;
        }

        // Get all registered courses

        public List<string> GetRegisteredCourses()
        {
            return registeredCourses;
        }
    }
}

