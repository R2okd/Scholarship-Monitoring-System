using Spectre.Console;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Net.NetworkInformation;
using System.Reflection.Emit;
using System.Text;
using System.Xml.Linq;

namespace Scholarship_Application___Final
{
    internal class Applicant : Student, INotification
    {
        // Private
        private string applicantScholarshipType = "";
        private string applicantApplicationStatus = "";

        public override void ViewDetails()
        {
            string[] details =
            {
                 "[white]Applicant Name:[/]             " + Markup.Escape(this.studentName),
                 "[white]Applicant ID:[/]               " + Markup.Escape(this.studentID),
                 "[white]Applicant Year Level:[/]       " + Markup.Escape(this.studentYearLevel),
                 "[white]Applicant Course:[/]           " + Markup.Escape(this.studentCourse),
                 "[white]Applicant Academic Year:[/]    " + Markup.Escape(this.studentAY),
            };

            string body = "";
            for (int i = 0; i < details.Length; i++) body += "\n" + details[i];
            Program.ShowPanel("bold yellow", "Applicant Details", body);

            ListedApplications();
        }
        public void ListedApplications()
        {
            string body = "";
            int found = 0;
            if (File.Exists(FileHandling.APPLICANT_RECORD_FILE))
            {
                string[] lines = FileHandling.ReadLines(FileHandling.APPLICANT_RECORD_FILE);

                for (int i = 0; i < lines.Length; i++)
                {
                    string[] parts = lines[i].Split('|');
                    if (parts.Length < 7) continue;

                    if (parts[0] == this.studentID)
                    {
                        found++;
                        body += "\n" + found + ") " + parts[5] + " - " + Program.Colored(parts[6]);
                    }
                }
            }

            if (found == 0) Program.Box("yellow", "No Scholarship Applications Found");
            else Program.ShowPanel("bold yellow", "Scholarship Applications", body);
        }

        public override void ViewDetailsDisplay()
        {
            Program.ClearResetDisplay();
            ViewDetails();
            Program.EnterToContinue();
        }

        public void RetrieveApplicantDetails(string searchID)
        {
            if (!File.Exists(FileHandling.APPLICANT_RECORD_FILE)) return;

            string[] lines = FileHandling.ReadLines(FileHandling.APPLICANT_RECORD_FILE);

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length < 7) continue;
                if (parts[0] == searchID || parts[1].ToLower() == searchID.ToLower())
                {
                    this.studentID = parts[0];
                    this.studentName = parts[1];
                    this.studentCourse = parts[2];
                    this.studentAY = parts[3];
                    this.studentYearLevel = parts[4];
                    this.applicantScholarshipType = parts[5];
                    this.applicantApplicationStatus = parts[6];
                    return;
                }
            }
            return;
        }

        public void ScholarshipApplication()
        {
            if (!File.Exists(FileHandling.SCHOLARSHIP_TYPES_FILE) || FileHandling.ReadLines(FileHandling.SCHOLARSHIP_TYPES_FILE).Length == 0)
            {
                Program.Box("yellow", "-- No Scholarships Found! --", "Applications Are Closed");
                Program.EnterToContinue();
                return;
            }

            while (true)
            {
                if (this.studentName == "")
                {
                    Program.ClearResetDisplay();
                    Program.Box("bold yellow", "Applicant Details");
                    Console.WriteLine();

                    Console.WriteLine("Please Enter Your Details:");
                    this.studentName = Program.CheckInput("Name: ");
                    this.studentCourse = Program.CheckInput("Course: ");
                    this.studentAY = Program.CheckInput("Academic Year: ");
                    this.studentYearLevel = Program.CheckNumber("Year Level (1-6): ", 1, 6);
                }

                string[] details =
                {
                     "[white]Applicant Name:[/]             " + Markup.Escape(this.studentName),
                     "[white]Applicant ID:[/]               " + Markup.Escape(this.studentID),
                     "[white]Applicant Year Level:[/]       " + Markup.Escape(this.studentYearLevel),
                     "[white]Applicant Course:[/]           " + Markup.Escape(this.studentCourse),
                     "[white]Applicant Academic Year:[/]    " + Markup.Escape(this.studentAY),
                };

                string body = "";
                for (int i = 0; i < details.Length; i++) body += "\n" + details[i];

                Program.ClearResetDisplay();
                Program.ShowPanel("bold yellow", "Applicant Details", body);

                int choice = Program.Menu("Are You Sure That These Details Are Correct?", false, "Yes", "No");
                switch (choice)
                {
                    case 1:
                        break;
                    case 2:
                        studentName = "";
                        continue;
                    default:
                        Program.InvalidInput();
                        continue;
                }
                break;
            }

            while (true)
            {
                Program.ClearResetDisplay();
                Scholarship.ScholarshipsList(false);
                int type = Program.CheckInt("\nChoose The Number According to Scholarship Type (0 to Cancel)\n:: ");
                if (type == 0) return;

                if (!File.Exists(FileHandling.SCHOLARSHIP_TYPES_FILE)) return;
                string[] types = FileHandling.ReadLines(FileHandling.SCHOLARSHIP_TYPES_FILE);

                if (type < 1 || type > types.Length)
                {
                    Program.InvalidInput();
                    continue;
                }

                string chosen = types[type - 1].Split('|')[0];

                if (File.Exists(FileHandling.APPLICANT_RECORD_FILE))
                {
                    string[] records = FileHandling.ReadLines(FileHandling.APPLICANT_RECORD_FILE);
                    for (int j = 0; j < records.Length; j++)
                    {
                        string[] p = records[j].Split('|');
                        if (p.Length < 7) continue;

                        if (p[0] == this.studentID && p[5] == chosen)
                        {
                            Program.Box("bold yellow", "You Have Already Applied For This Scholarship");
                            Program.EnterToContinue();
                            return;
                        }
                    }
                }

                this.applicantScholarshipType = chosen;
                this.applicantApplicationStatus = "Pending";

                // ID#|Name|Course|AY|Year Level|Scholarship Type|Status
                string line = this.studentID + "|" + this.studentName + "|" + this.studentCourse + "|" + this.studentAY + "|" + this.studentYearLevel + "|" + this.applicantScholarshipType + "|" + this.applicantApplicationStatus;
                FileHandling.AppendNewRecordLine(FileHandling.APPLICANT_RECORD_FILE, line);

                Program.Box("bold green", "Application Successfully Submitted!");

                Program.EnterToContinue();
                return;
            }

        }

        public void ApplicationStatusDisplay()
        {
            Program.ClearResetDisplay();
            ListedApplications();
            Program.EnterToContinue();
        }

        public void NotificationsDisplay()
        {
            Scholar viewer = new Scholar();
            viewer.StudentID = this.studentID;
            viewer.NotificationsDisplay();
        }
    }
}
