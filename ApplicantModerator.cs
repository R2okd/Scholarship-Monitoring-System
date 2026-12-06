using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;


namespace Scholarship_Application___Final
{
    internal partial class Moderator
    {
        // Applicants Record
        public void ApplicantsRecordMenu()
        {
            while (true)
            {
                Program.ClearResetDisplay();
                int choice = Program.Menu("Applicants Record", true, "Search Applicant", "Update Applicant Status", "View All Applicants", "Delete an Application");
                switch (choice)
                {
                    case 1:
                        SearchApplicant();
                        break;
                    case 2:
                        UpdateApplicant();
                        break;
                    case 3:
                        ViewAllApplicants();
                        break;
                    case 4:
                        DeleteApplication();
                        break;
                    case 0:
                        return;
                    default:
                        Program.InvalidInput();
                        break;
                }
            }
        }

        public void SearchApplicant()
        {
            Program.ClearResetDisplay();

            if (!File.Exists(FileHandling.APPLICANT_RECORD_FILE) || FileHandling.ReadLines(FileHandling.APPLICANT_RECORD_FILE).Length == 0)
            {
                Program.Box("yellow", "-- No Applicants Found! --");
                Program.EnterToContinue();
                return;
            }

            Program.ColoredHeader("bold yellow", "SEARCH APPLICANT");

            Applicant applicant = new Applicant();

            string input = Program.CheckInput("Please Enter the ID/Full Name of the Applicant: ");
            applicant.RetrieveApplicantDetails(input);

            if (applicant.StudentID != "")
            {
                Program.ColoredHeader("bold yellow", "! Applicant Found !");
                Console.WriteLine();
                applicant.ViewDetails();
                Program.EnterToContinue();
            }
            else
            {
                Program.Box("yellow", "-- Applicant Not Found! --");
                Program.EnterToContinue();
                return;
            }
        }

        public void UpdateApplicant()
        {
            Program.ClearResetDisplay();

            if (!File.Exists(FileHandling.APPLICANT_RECORD_FILE) || FileHandling.ReadLines(FileHandling.APPLICANT_RECORD_FILE).Length == 0)
            {
                Program.Box("yellow", "-- No Applicants Found! --");
                Program.EnterToContinue();
                return;
            }

            Program.ColoredHeader("bold yellow", "UPDATE APPLICANT");

            Applicant applicant = new Applicant();
            applicant.StudentID = Program.CheckInput("Please Enter the ID Number of the Applicant: ");
            if (Program.FindApplicant(applicant.StudentID) == true)
            {
                applicant.RetrieveApplicantDetails(applicant.StudentID);
                Console.WriteLine();
                Program.ColoredHeader("bold yellow", "! Applicant Found !");
                Console.WriteLine();
                applicant.ViewDetails();

                int choice = Program.Menu("Would You Like to Update Application Status?", false, "Yes", "No");
                Program.ClearResetDisplay();
                switch (choice)
                {
                    case 1:
                        if (!File.Exists(FileHandling.APPLICANT_RECORD_FILE)) return;

                        string[] lines = FileHandling.ReadLines(FileHandling.APPLICANT_RECORD_FILE);
                        int[] lineIndex = new int[lines.Length];
                        string[] applications = new string[lines.Length];
                        int count = 0;

                        Console.WriteLine();
                        for (int i = 0; i < lines.Length; i++)
                        {
                            string[] parts = lines[i].Split('|');
                            if (parts.Length < 7) continue;

                            if (parts[0] == applicant.StudentID)
                            {
                                applications[count] = parts[5] + " - { " + parts[6] + " }";
                                lineIndex[count] = i;
                                count++;
                            }
                        }

                        Array.Resize(ref applications, count);
                        int pick = Program.Menu("Which Application to Update?", false, applications);
                        if (pick < 1 || pick > count) return;

                        string[] chosen = lines[lineIndex[pick - 1]].Split('|');
                        if (chosen[6] == "Approved")
                        {
                            Program.Box("bold red", "This Application Was Already Decided/Approved");
                            Program.EnterToContinue();
                            return;
                        }

                        int status = Program.Menu("Please Choose Status:", false, "Approved", "Denied");
                        if (status < 1 || status > 2) return;

                        string applicantID = chosen[0];
                        string applicantScholarshipType = chosen[5];

                        if (status == 1 && Program.FindScholar(applicantID))
                        {
                            Program.Box("red", "-- This Student Is Already a Scholar! --", "Only (1) Scholarship per Student is Allowed");
                            Program.EnterToContinue();
                            return;
                        }

                        chosen[6] = (status == 1) ? "Approved" : "Denied";
                        lines[lineIndex[pick - 1]] = string.Join("|", chosen);

                        string dateToday = DateTime.Now.ToString("MMMM d, yyyy");

                        if (status == 1)
                        {
                            string[] deniedNow = new string[lines.Length];
                            int deniedCount = 0;

                            for (int i = 0; i < lines.Length; i++)
                            {
                                string[] p = lines[i].Split('|');
                                if (p.Length >= 7 && p[0] == applicantID && p[6] == "Pending")
                                {
                                    p[6] = "Denied";
                                    lines[i] = string.Join("|", p);
                                    deniedNow[deniedCount] = p[5];
                                    deniedCount++;
                                }
                            }
                            Program.ClearResetDisplay();

                            FileHandling.WriteLines(FileHandling.APPLICANT_RECORD_FILE, lines);
                            string due1 = Program.CheckDate("Set 1st Semester Due Date (YYYY-MM-DD): ");
                            string due2 = Program.CheckDate("Set 2nd Semester Due Date (YYYY-MM-DD): ");
                            
                            for (int i = 0; i < deniedCount; i++)
                            {
                                FileHandling.AppendNewRecordLine(FileHandling.NOTIFICATIONS_FILE, applicantID + "|Scholarship Application|DENIED|" + dateToday + "|" + deniedNow[i] + "|We regret to inform you that your application for " + deniedNow[i] + " was DENIED.|" + ModeratorName);
                            }
                            FileHandling.AppendNewRecordLine(FileHandling.SCHOLAR_RECORD_FILE, chosen[0] + "|" + chosen[1] + "|" + chosen[2] + "|" + chosen[3] + "|" + chosen[4] + "|" + applicantScholarshipType + "|Pending|Pending|Pending");                            
                            FileHandling.CreateRequirements(applicantID, chosen[3], applicantScholarshipType, due1, due2);
                            FileHandling.AppendNewRecordLine(FileHandling.NOTIFICATIONS_FILE, applicantID + "|Scholarship Application|ACCEPTED|" + dateToday + "|" + applicantScholarshipType + "|CONGRATULATIONS! Your Application for " + applicantScholarshipType + " has been APPROVED.|" + ModeratorName);
                        }
                        else
                        {
                            FileHandling.WriteLines(FileHandling.APPLICANT_RECORD_FILE, lines);
                            FileHandling.AppendNewRecordLine(FileHandling.NOTIFICATIONS_FILE, applicantID + "|Scholarship Application|DENIED|" + dateToday + "|" + applicantScholarshipType + "|We regret to inform you that your application for " + applicantScholarshipType + " was DENIED.|" + ModeratorName);
                        }
                        break;
                    case 2:
                        return;
                    default:
                        Program.InvalidInput();
                        return;
                }

                Program.Box("bold green", "Status Updated!");
                Program.EnterToContinue();
            }
            else
            {
                Program.Box("yellow", "-- Applicant Not Found! --");
                Program.EnterToContinue();
                return;
            }
        }

        public void ViewAllApplicants()
        {
            Program.ClearResetDisplay();            

            if (!File.Exists(FileHandling.APPLICANT_RECORD_FILE) || FileHandling.ReadLines(FileHandling.APPLICANT_RECORD_FILE).Length == 0)
            {
                Program.Box("yellow", "-- No Applicants Found! --");
                Program.EnterToContinue();
                return;
            }

            int approvalChoice = Program.Menu("Which Approval Record Would You Like to View?", false, "Approved Applicants", "Pending Applicants", "Denied Applicants", "All Applicants");
            if (approvalChoice < 1 || approvalChoice > 4)
            {
                Program.InvalidInput();
                return;
            }

            string[] applicants = FileHandling.ReadLines(FileHandling.APPLICANT_RECORD_FILE);

            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.BorderColor(Color.Aqua);
            table.Width(Program.WIDTH);
            table.AddColumn("[bold yellow]#[/]");
            table.AddColumn("[bold yellow]ID#[/]");
            table.AddColumn("[bold yellow]Name[/]");
            table.AddColumn("[bold yellow]Yr. Lvl[/]");
            table.AddColumn("[bold yellow]Course[/]");
            table.AddColumn("[bold yellow]Scholarship Type[/]");
            table.AddColumn("[bold yellow]Status[/]");

            int listed = 0;

            for (int i = 0; i < applicants.Length; i++)
            {
                string[] p = applicants[i].Split('|');
                if (p.Length < 7) continue;

                bool show = false;
                if (approvalChoice == 4) show = true;
                else if (approvalChoice == 1 && p[6] == "Approved") show = true;
                else if (approvalChoice == 2 && p[6] == "Pending") show = true;
                else if (approvalChoice == 3 && p[6] == "Denied") show = true;

                if (show)
                {
                    table.AddRow((listed + 1).ToString(), Markup.Escape(p[0]), Markup.Escape(p[1]), "Year " + Markup.Escape(p[4]), Markup.Escape(p[2]), Markup.Escape(p[5]), Program.Colored(p[6]));
                    listed++;
                }
            }
            Program.ClearResetDisplay();
            if (listed == 0)
            {
                Program.Box("yellow", "-- No Applicants Found! --");
                Program.EnterToContinue();
                return;
            }

            Program.ColoredHeader("bold yellow", "APPLICANTS LIST");
            Console.WriteLine();
            AnsiConsole.Write(table);
            Console.WriteLine(Program.Header("Showing " + listed + " of " + applicants.Length + " Applicant(s)"));
            Program.EnterToContinue();
        }

        public void DeleteApplication()
        {
            Program.ClearResetDisplay();

            if (!File.Exists(FileHandling.APPLICANT_RECORD_FILE) || FileHandling.ReadLines(FileHandling.APPLICANT_RECORD_FILE).Length == 0)
            {
                Program.Box("yellow", "-- No Applicants Found! --");
                Program.EnterToContinue();
                return;
            }

            Program.ColoredHeader("bold yellow", "APPLICATION DELETION");
            string ID = Program.CheckInput("Enter the ID of the Applicant to Delete an Application: ");
            Applicant applicant = new Applicant();
            applicant.RetrieveApplicantDetails(ID);

            if (Program.FindApplicant(ID) == false)
            {
                Program.Box("yellow", "-- Applicant Not Found! --");
                Program.EnterToContinue();
                return;
            }
            Console.WriteLine();
            Program.ColoredHeader("bold yellow", "Applicant " + applicant.StudentName);

            if (!File.Exists(FileHandling.APPLICANT_RECORD_FILE)) return;
            string[] applicants = FileHandling.ReadLines(FileHandling.APPLICANT_RECORD_FILE);
            int[] lineIndex = new int[applicants.Length];
            string[] applications = new string[applicants.Length];
            int count = 0;

            Console.WriteLine();
            Program.Box("bold yellow", "Applicant Application Record");
            Console.WriteLine();

            for (int i = 0; i < applicants.Length; i++)
            {
                string[] parts = applicants[i].Split('|');
                if (parts.Length < 7) continue;

                if (parts[0] == ID)
                {
                    applications[count] = parts[5] + " - {" + parts[6] + "}";
                    lineIndex[count] = i;
                    count++;
                }
            }

            Array.Resize(ref applications, count);
            int pick = Program.Menu("Please Choose Which Application to Delete:", false, applications);
            if (pick < 1 || pick > count) return;

            if (applicants[lineIndex[pick - 1]].Split('|')[6] == "Approved")
            {
                Program.Box("red", "Cannot Delete Approved Application!");
                Program.EnterToContinue();
                return;
            }

            int choice = Program.Menu("Are You Sure You Want to Delete This Application?", false, "Yes", "No");
            if (choice != 1) return;

            FileHandling.RemoveLineApplication(FileHandling.APPLICANT_RECORD_FILE, lineIndex[pick - 1]);

            Program.Box("bold green", "Application Successfully Deleted!");
            Program.EnterToContinue();
        }
        
    }
}
