using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;

namespace Scholarship_Application___Final
{
    internal class Scholar : Student, INotification
    {
        // Private
        private string scholarScholarshipType = "";
        private string scholarScholarshipStatus = "";
        private string scholarScholarshipStatusSem1 = "";
        private string scholarScholarshipStatusSem2 = "";

        //Public
        public string ScholarScholarshipType
        {
            get { return this.scholarScholarshipType; }
            set { this.scholarScholarshipType = value; }
        }
        public string ScholarScholarshipStatusSem1
        {
            get { return this.scholarScholarshipStatusSem1; }
            set { this.scholarScholarshipStatusSem1 = value; }
        }
        public string ScholarScholarshipStatusSem2
        {
            get { return this.scholarScholarshipStatusSem2; }
            set { this.scholarScholarshipStatusSem2 = value; }
        }

        public override void ViewDetails()
        {
            string[] details =
            {
                 "[white]Scholar Name:[/]             " + Markup.Escape(this.studentName),
                 "[white]Scholar ID:[/]               " + Markup.Escape(this.studentID),
                 "[white]Scholar Year Level:[/]       " + Markup.Escape(this.studentYearLevel),
                 "[white]Scholar Course:[/]           " + Markup.Escape(this.studentCourse),
                 "[white]Scholar Academic Year:[/]    " + Markup.Escape(this.studentAY),
                 "[white]Scholar Scholarship Type:[/] " + Markup.Escape(this.scholarScholarshipType)
            };

            string body = "";
            for (int i = 0; i < details.Length; i++) body += "\n" + details[i];
            Program.ShowPanel("bold yellow", "Scholar Details", body);
        }

        public override void ViewDetailsDisplay()
        {
            Program.ClearResetDisplay();
            ViewDetails();
            Program.EnterToContinue();
        }

        public void RetrieveScholarDetails(string searchID)
        {
            if (!File.Exists(FileHandling.SCHOLAR_RECORD_FILE)) return;
            string[] lines = FileHandling.ReadLines(FileHandling.SCHOLAR_RECORD_FILE);

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length < 9) continue;
                if (parts[0] == searchID || parts[1].ToLower() == searchID.ToLower())
                {
                    this.studentID = parts[0];
                    this.studentName = parts[1];
                    this.studentCourse = parts[2];
                    this.studentAY = parts[3];
                    this.studentYearLevel = parts[4];
                    this.scholarScholarshipType = parts[5];
                    this.scholarScholarshipStatus = parts[6];
                    this.scholarScholarshipStatusSem1 = parts[7];
                    this.scholarScholarshipStatusSem2 = parts[8];
                    return;
                }
            }

            return;
        }

        public void ScholarshipStatusDisplay()
        {
            Program.ClearResetDisplay();
            Program.Box("bold yellow", "SCHOLARSHIP STATUS");
            Console.WriteLine();

            if (string.IsNullOrWhiteSpace(this.scholarScholarshipType) == false)
            {
                string[] details =
                {
                     "[white]Overall Status:[/]       " + Program.Colored(this.scholarScholarshipStatus),
                     "[white]1st Semester Status:[/]  " + Program.Colored(this.scholarScholarshipStatusSem1),
                     "[white]2nd Semester Status:[/]  " + Program.Colored(this.scholarScholarshipStatusSem2)
                };

                string body = "";
                for (int i = 0; i < details.Length; i++) body += "\n" + details[i];
                Program.ShowPanel("bold yellow", this.scholarScholarshipType, body);

                if (this.scholarScholarshipStatus == "Pending" || this.scholarScholarshipStatusSem1 == "Pending" || this.scholarScholarshipStatusSem2 == "Pending") Console.WriteLine("Pending Reason: \nRequirements Not Yet Fulfilled / Waiting For Approval");

                Program.EnterToContinue();
                return;
            }
            else
            {
                Program.Box("yellow", "You Do Not Have a Scholarship");
                Program.EnterToContinue();
                return;
            }
        }

        public void ScholarshipRequirementsDisplay(bool isModerator = false)
        {
            Program.ClearResetDisplay();
            int semester = Program.ChooseSemester();
            if (semester == 0) return;
            ShowRequirementStatus(semester, isModerator);
        }
        public void ShowRequirementStatus(int semester, bool isModerator)
        {
            if (!File.Exists(FileHandling.SCHOLAR_REQUIREMENTS_RECORD_FILE)) return;

            string[] lines = FileHandling.ReadLines(FileHandling.SCHOLAR_REQUIREMENTS_RECORD_FILE);
            int[] lineIndex = new int[lines.Length];
            int found = 0;
            int count = 0;

            Program.ClearResetDisplay();
            Program.Box("bold yellow", "SCHOLARSHIP REQUIREMENTS", semester == 1 ? "First Semester" : "Second Semester");
            Console.WriteLine();

            string body = "";

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length < 6) continue;
                if (!int.TryParse(parts[2], out int lineSemester)) continue;

                if (parts[0] == this.studentID && lineSemester == semester)
                {
                    string due = parts.Length >= 7 ? parts[6] : "---";
                    string tag = Program.IsOverdue(parts[4], due) ? " [bold red]OVERDUE[/]" : "";
                    lineIndex[count] = i;
                    count++;
                    found++;
                    body += "\n" + count + ") " + Program.Colored(parts[4], 13) + " Due: " + due + tag + " " + parts[3] + " (Submitted: " + parts[5] + ")" ;
                }
            }

            if (found == 0)
            {
                Program.Box("yellow", "Scholarship Requirements Not Found!");
                Program.EnterToContinue();
                return;
            }

            Program.ShowPanel("bold yellow", this.scholarScholarshipType + " Requirements", body);

            string question = isModerator ? "Would You Like to Update The Scholar's Requirements?" : "Would You Like to Update Your Requirements?";
            int choice = Program.Menu(question, false, "Yes", "No");
            switch (choice)
            {
                case 1:
                    UpdateRequirements(lines, lineIndex, count, isModerator);
                    break;
                case 2:
                    return;
                default:
                    Program.InvalidInput();
                    return;
            }
        }
        public void UpdateRequirements(string[] lines, int[] lineIndex, int count, bool isModerator)
        {
            int pick = Program.CheckInt("\nPlease Choose Which Requirement to Update: ");
            if (pick < 1 || pick > count)
            {
                Program.InvalidInput();
                return;
            }

            string[] chosen = lines[lineIndex[pick - 1]].Split('|');

            if (isModerator == true)
            {
                int choice = Program.Menu("Please Choose Status:", false, "Submitted", "Not Submitted", "Approved", "Change Due Date (Whole Semester)");
                switch (choice)
                {
                    case 1:
                        chosen[4] = "Submitted";
                        chosen[5] = DateTime.Now.ToString("yyyy-MM-dd");
                        break;
                    case 2:
                        chosen[4] = "Not Submitted";
                        chosen[5] = "---";
                        break;
                    case 3:
                        chosen[4] = "Approved";
                        chosen[5] = DateTime.Now.ToString("yyyy-MM-dd");
                        break;
                    case 4:
                        string newDue = Program.CheckDate("New Due Date for This Semester (YYYY-MM-DD): ");

                        for (int k = 0; k < count; k++)
                        {
                            string[] r = lines[lineIndex[k]].Split('|');
                            if (r.Length < 7) Array.Resize(ref r, 7);
                            r[6] = newDue;
                            lines[lineIndex[k]] = string.Join("|", r);
                        }

                        if (chosen.Length < 7) Array.Resize(ref chosen, 7);
                        chosen[6] = newDue;
                        break;
                    default:
                        Program.InvalidInput();
                        return;
                }
            }
            else
            {
                if (chosen[4] == "Approved")
                {
                    Program.Box("red", "-- This requirement is Already Approved! --");
                    Program.EnterToContinue();
                    return;
                }
                if (chosen[4] == "Submitted")
                {
                    chosen[4] = "Not Submitted";
                    chosen[5] = "---";
                }
                else
                {
                    chosen[4] = "Submitted";
                    chosen[5] = DateTime.Now.ToString("yyyy-MM-dd");
                }
            }

            lines[lineIndex[pick - 1]] = string.Join("|", chosen);
            FileHandling.WriteLines(FileHandling.SCHOLAR_REQUIREMENTS_RECORD_FILE, lines);
            RefreshScholarStatus();

            Program.Box("bold green", "Requirement Successfully Updated!");
            Program.EnterToContinue();
        }

        public void NotificationsDisplay()
        {
            if (!File.Exists(FileHandling.NOTIFICATIONS_FILE))
            {
                Program.Box("bold yellow", "No Notifications");
                Program.EnterToContinue();
                return;
            }

            string[] lines = FileHandling.ReadLines(FileHandling.NOTIFICATIONS_FILE);
            int found = 0;
            string body = "";

            Program.ClearResetDisplay();

            body = "";
            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length >= 5 && parts[0] == this.studentID && parts[1] == "ANNOUNCEMENT")
                {
                    body = parts[2] + "\n\n[bold white]" + parts[3] + "[/]\n\n[bold yellow]From: " + parts[4] + "[/]";
                    Program.ShowPanel("bold yellow", "ANNOUNCEMENT!", body);

                    found++;
                    Program.EnterToContinue();
                    Program.ClearResetDisplay();
                }
            }

            body = "";
            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length >= 7 && parts[0] == this.studentID && parts[1] == "Scholarship Application")
                {
                    if (parts[2] == "ACCEPTED")
                    {
                        body = parts[3] + "\n" + parts[4] + " : [bold white on green] " + parts[2] + " [/]\n\n[bold white]" + parts[5] + "[/]\n\n[bold yellow]" + parts[6] + "[/]";
                        Program.ShowPanel("bold yellow", "CONGRATULATIONS!", body);

                        found++;
                        Program.EnterToContinue();
                        Program.ClearResetDisplay();
                    }
                    else if (parts[2] == "DENIED")
                    {
                        body = parts[3] + "\n" + parts[4] + " : [bold white on red] " + parts[2] + " [/]\n\n[bold white]" + parts[5] + "[/]\n\n[bold yellow]" + parts[6] + "[/]";
                        Program.ShowPanel("bold yellow", "IMPORTANT!", body);

                        found++;
                        Program.EnterToContinue();
                        Program.ClearResetDisplay();
                    }
                }
            }

            int reqNotifFound = 0;
            body = "";
            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length >= 8 && parts[0] == this.studentID && parts[1] == "Requirements Notification")
                {
                    body += "(" + parts[2] + ")\n" + Program.Colored(parts[3]) + " [bold yellow]" + parts[4] + "[/]" + "\n\n" + parts[5] + "\n[bold white]" + parts[6] + "[/]\n- [bold yellow]" + parts[7] + "[/]\n";
                    found++;
                    reqNotifFound++;
                }
            }

            if (found == 0)
            {
                Program.Box("bold yellow", "No Notifications");
                Program.EnterToContinue();
                return;
            }
            if (reqNotifFound > 0)
            {
                Program.ShowPanel("bold yellow", "REQUIREMENT NOTICES", body);
                Program.EnterToContinue();
            }
        }

        public void RefreshScholarStatus()
        {
            string[] requirements = FileHandling.ReadLines(FileHandling.SCHOLAR_REQUIREMENTS_RECORD_FILE);
            int[] total = new int[3];
            int[] approved = new int[3];

            for (int i = 0; i < requirements.Length; i++)
            {
                string[] p = requirements[i].Split('|');
                if (p.Length < 5 || p[0] != this.studentID) continue;
                if (!int.TryParse(p[2], out int sem) || sem < 1 || sem > 2) continue;

                total[sem]++;
                if (p[4] == "Approved") approved[sem]++;
            }

            string sem1 = (total[1] > 0 && approved[1] == total[1]) ? "Approved" : "Pending";
            string sem2 = (total[2] > 0 && approved[2] == total[2]) ? "Approved" : "Pending";
            this.scholarScholarshipStatusSem1 = sem1;
            this.scholarScholarshipStatusSem2 = sem2;
            this.scholarScholarshipStatus = (sem1 == "Approved" && sem2 == "Approved") ? "Approved" : "Pending";

            string[] scholars = FileHandling.ReadLines(FileHandling.SCHOLAR_RECORD_FILE);
            for (int i = 0; i < scholars.Length; i++)
            {
                string[] p = scholars[i].Split('|');
                if (p.Length < 7 || p[0] != this.studentID) continue;

                Array.Resize(ref p, 9);
                p[6] = this.scholarScholarshipStatus;
                p[7] = sem1;
                p[8] = sem2;
                scholars[i] = string.Join("|", p);
            }
            FileHandling.WriteLines(FileHandling.SCHOLAR_RECORD_FILE, scholars);
        }
    }
}
