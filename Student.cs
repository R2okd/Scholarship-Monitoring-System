using System;
using System.Collections.Generic;
using System.Text;

namespace Scholarship_Application___Final
{
    internal abstract class Student
    {
        // Private
        private protected string studentID = "";
        private protected string studentName = "";
        private protected string studentCourse = "";
        private protected string studentAY = "";
        private protected string studentYearLevel = "";

        // Public
        public string StudentID
        {
            get { return this.studentID; }
            set { this.studentID = value; }
        }
        public string StudentName
        {
            get { return this.studentName; }
            set { this.studentName = value; }
        }

        public abstract void ViewDetailsDisplay();
        public abstract void ViewDetails();
    }
}
