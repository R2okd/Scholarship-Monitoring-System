using System;
using System.Collections.Generic;
using System.Text;
using Spectre.Console;

namespace Scholarship_Application___Final
{
    internal partial class Moderator
    {
        // Scholars Record  
        public void ScholarsRecordMenu()
        {
            while (true)
            {
                Program.ClearResetDisplay();
                int choice = Program.Menu("Scholars Record", true, "Add a Scholar", "Search / Update Scholar", "View All Scholars", "Delete a Scholar");
                switch (choice)
                {
                    case 1:
                        AddScholar();
                        break;
                    case 2:
                        SearchUpdateScholar();
                        break;
                    case 3:
                        ViewAllScholars();
                        break;
                    case 4:
                        DeleteScholar();
                        break;
                    case 0:
                        return;
                    default:
                        Program.InvalidInput();
                        break;
                }
            }
        }

        public static void AddScholar()
        {

            if (!File.Exists(FileHandling.SCHOLARSHIP_TYPES_FILE) || FileHandling.ReadLines(FileHandling.SCHOLARSHIP_TYPES_FILE).Length == 0)
            {
                Program.Box("yellow", "-- No Scholarships Found! --", "Please Add Scholarship First!");
                Program.EnterToContinue();
                return;
            }

            while (true)
            {
                Scholar scholar = new Scholar();

                Program.ClearResetDisplay();
                Program.ColoredHeader("bold yellow", "ADD SCHOLAR");
                string scholarName = Program.CheckInput("Please Enter Scholar Name: ");
                string scholarID = Program.CheckID("Please Enter Scholar ID Number: ");
                if (Program.FindScholar(scholarID))
                {
                    Program.ErrorHeader("DUPLICATE Scholar!");
                    Program.EnterToContinue();
                    return;
                }
                string scholarYearLevel = Program.CheckNumber("Please Enter Scholar Year Level (1-6): ", 1, 6);
                string scholarCourse = Program.CheckInput("Please Enter Scholar Course: ");
                string scholarAY = Program.CheckInput("Please Enter Scholar Academic Year: ");

                Program.ClearResetDisplay();

                if (!File.Exists(FileHandling.REQUIREMENTS_TYPES_FILE)) return;
                Scholarship.ScholarshipsList(false);

                if (!File.Exists(FileHandling.SCHOLARSHIP_TYPES_FILE)) return;
                string[] types = FileHandling.ReadLines(FileHandling.SCHOLARSHIP_TYPES_FILE);
                int type = 0;

                while (true)
                {
                    Console.Write("\nChoose The Number According to Scholarship Type (0 to Cancel)\n:: ");
                    if (!int.TryParse(Console.ReadLine(), out type)) type = -1;
                    if (type == 0) return;
                    if (type < 1 || type > types.Length)
                    {
                        Program.InvalidInput();
                        continue;
                    }
                    else break;
                }

                string chosen = types[type - 1].Split('|')[0];
                scholar.ScholarScholarshipType = chosen;

                Program.ClearResetDisplay();
                string[] details =
                {
                     "[white]Scholar Name:[/]             " + Markup.Escape(scholarName),
                     "[white]Scholar ID:[/]               " + Markup.Escape(scholarID),
                     "[white]Scholar Year Level:[/]       " + Markup.Escape(scholarYearLevel),
                     "[white]Scholar Course:[/]           " + Markup.Escape(scholarCourse),
                     "[white]Scholar Academic Year:[/]    " + Markup.Escape(scholarAY),
                     "[white]Scholar Scholarship Type:[/] " + Markup.Escape(scholar.ScholarScholarshipType)
                };

                string body = "";
                for (int i = 0; i < details.Length; i++) body += "\n" + details[i];
                Program.ShowPanel("bold yellow", "Scholar Details", body);

                int choice = Program.Menu("Add Scholar?", false, "Yes", "No");
                switch (choice)
                {
                    case 1:
                        break;
                    case 2:
                        Program.Box("yellow", "-- Scholar Not Added! --");
                        Program.EnterToContinue();
                        return;
                    default:
                        Program.InvalidInput();
                        continue;
                }
                Program.ClearResetDisplay();
                string due1 = Program.CheckDate("Set 1st Semester Due Date (YYYY-MM-DD): ");
                string due2 = Program.CheckDate("Set 2nd Semester Due Date (YYYY-MM-DD): ");
                
                // ID#|Name|Course|AY|Year Level|Scholarship Type|Overall Status|Sem 1 Status|Sem 2 Status
                string line = scholarID + "|" + scholarName + "|" + scholarCourse + "|" + scholarAY + "|" + scholarYearLevel + "|" + scholar.ScholarScholarshipType + "|Pending|Pending|Pending";

                FileHandling.AppendNewRecordLine(FileHandling.SCHOLAR_RECORD_FILE, line);
                FileHandling.CreateRequirements(scholarID, scholarAY, scholar.ScholarScholarshipType, due1, due2);
                Program.Box("bold green", "Scholar Successfully Added!");
                Program.EnterToContinue();
                return;
            }
        }

        public void SearchUpdateScholar()
        {
            Program.ClearResetDisplay();
            if (!File.Exists(FileHandling.SCHOLAR_RECORD_FILE) || FileHandling.ReadLines(FileHandling.SCHOLAR_RECORD_FILE).Length == 0)
            {
                Program.Box("yellow", "-- No Scholars Found! --", "Please Add Scholars First!");
                Program.EnterToContinue();
                return;
            }

            Program.ColoredHeader("bold yellow", "SEARCH / UPDATE SCHOLAR");

            Scholar scholar = new Scholar();
            
            string input = Program.CheckInput("Please Enter the ID/Full Name of the Scholar: ");
            scholar.RetrieveScholarDetails(input);

            if (scholar.StudentID != "")
            {
                Program.ClearResetDisplay();
                Program.ColoredHeader("bold yellow", "! Scholar Found !");
                Console.WriteLine();
                scholar.ViewDetails();
                Program.EnterToContinue();
                scholar.ScholarshipRequirementsDisplay(true);
            }
            else
            {
                Program.ClearResetDisplay();
                Program.Box("yellow", "-- Scholar Not Found! --", "Please Add Scholar First!");
                Program.EnterToContinue();
                return;
            }
        }

        public void ViewAllScholars()
        {
            Program.ClearResetDisplay();

            if (!File.Exists(FileHandling.SCHOLAR_RECORD_FILE) || FileHandling.ReadLines(FileHandling.SCHOLAR_RECORD_FILE).Length == 0)
            {
                Program.Box("yellow", "-- No Scholars Found! --", "Please Add Scholars First!");
                Program.EnterToContinue();
                return;
            }

            int semester = Program.ChooseSemester();
            if (semester == 0) return;

            Program.ClearResetDisplay();
            int recordChoice = Program.Menu("Which Requirement Record Would You Like to View?", false, "Completed Scholars", "Lacking Scholars", "All Scholars", "Overdue Scholars");
            if (recordChoice < 1 || recordChoice > 4)
            {
                Program.InvalidInput();
                return;
            }

            int approvalChoice = 3;
            if (recordChoice == 1)
            {
                Program.ClearResetDisplay();
                approvalChoice = Program.Menu("Which Approval Record Would You Like to View?", false, "Approved Scholars", "Pending Scholars", "All Completed Scholars");
                if (approvalChoice < 1 || approvalChoice > 3)
                {
                    Program.InvalidInput();
                    return;
                }
            }

            string[] scholars = FileHandling.ReadLines(FileHandling.SCHOLAR_RECORD_FILE);
            string[] requirements;
            if (File.Exists(FileHandling.SCHOLAR_REQUIREMENTS_RECORD_FILE))
            {
                requirements = FileHandling.ReadLines(FileHandling.SCHOLAR_REQUIREMENTS_RECORD_FILE);
            }
            else
            {
                requirements = new string[0];
            }

            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.BorderColor(Color.Aqua);
            table.Width(Program.WIDTH);
            table.AddColumn("[bold yellow]#[/]");
            table.AddColumn("[bold yellow]ID#[/]");
            table.AddColumn("[bold yellow]Name[/]");
            table.AddColumn("[bold yellow]Yr. Lvl[/]");
            table.AddColumn("[bold yellow]Course[/]");
            table.AddColumn("[bold yellow]Requirements[/]");
            table.AddColumn("[bold yellow]Status[/]");

            int listed = 0;

            for (int i = 0; i < scholars.Length; i++)
            {
                string[] p = scholars[i].Split('|');
                if (p.Length < 7) continue;

                string overall = GetRequirementsStatus(requirements, p[0], semester, out string approval, out bool overdue);

                bool show = false;
                if (recordChoice == 1 && overall == "Complete")
                {
                    if (approvalChoice == 3) show = true;
                    else if (approvalChoice == 1 && approval == "Approved") show = true;
                    else if (approvalChoice == 2 && approval == "Pending") show = true;
                }
                else if (recordChoice == 2 && overall != "Complete") show = true;
                else if (recordChoice == 3) show = true;
                else if (recordChoice == 4 && overdue) show = true;

                if (show)
                {
                    table.AddRow((listed + 1).ToString(), Markup.Escape(p[0]), Markup.Escape(p[1]), "Year " + Markup.Escape(p[4]), Markup.Escape(p[2]), Program.Colored(overdue ? "Overdue" : overall), Program.Colored(overall == "Complete" ? approval : "---"));
                    listed++;
                }
            }

            Program.ClearResetDisplay();
            if (listed == 0)
            {
                Program.Box("yellow", "-- No Scholars Found! --");
                Program.EnterToContinue();
                return;
            }

            Program.ColoredHeader("bold yellow", "SCHOLARS LIST");
            Console.WriteLine();

            if (semester == 1) Program.ColoredHeader("bold yellow", "First Semester");
            else Program.ColoredHeader("bold yellow", "Second Semester");
            Console.WriteLine();

            AnsiConsole.Write(table);
            Console.WriteLine(Program.Header("Showing " + listed + " of " + scholars.Length + " Scholar(s)"));
            Program.EnterToContinue();
        }
        private string GetRequirementsStatus(string[] requirements, string ID, int semester, out string approval, out bool overdue)
        {
            overdue = false;
            int total = 0, submitted = 0, approved = 0;

            for (int i = 0; i < requirements.Length; i++)
            {
                string[] p = requirements[i].Split('|');
                if (p.Length < 5) continue;
                if (!int.TryParse(p[2], out int lineSem)) continue;

                if (p[0] == ID && lineSem == semester)
                {
                    total++;
                    if (p.Length >= 7 && Program.IsOverdue(p[4], p[6])) overdue = true;
                    if (p[4] == "Submitted" || p[4] == "Approved") submitted++;
                    if (p[4] == "Approved") approved++;
                }
            }

            if (total > 0 && approved == total) approval = "Approved";
            else approval = "Pending";

            if (total > 0 && submitted == total) return "Complete";
            else return "Lacking";
        }

        public void DeleteScholar()
        {
            Program.ClearResetDisplay();

            if (!File.Exists(FileHandling.SCHOLAR_RECORD_FILE) || FileHandling.ReadLines(FileHandling.SCHOLAR_RECORD_FILE).Length == 0)
            {
                Program.Box("yellow", "-- No Scholars Found! --", "Please Add Scholars First!");
                Program.EnterToContinue();
                return;
            }

            Program.ColoredHeader("bold yellow", "SCHOLAR DELETION");

            string ID = Program.CheckInput("Enter the ID of the Scholar to Delete: ");
            Scholar scholar = new Scholar();
            scholar.RetrieveScholarDetails(ID);

            if (Program.FindScholar(ID) == false)
            {
                Program.Box("yellow", "-- Scholar Not Found! --");
                Program.EnterToContinue();
                return;
            }

            scholar.ViewDetails();

            int choice = Program.Menu("Are You Sure You Want to Delete This Scholar?", false, "Yes", "No");

            if (choice != 1) return;

            FileHandling.RemoveRecordLines(FileHandling.SCHOLAR_RECORD_FILE, ID);
            FileHandling.RemoveRecordLines(FileHandling.SCHOLAR_REQUIREMENTS_RECORD_FILE, ID);
            FileHandling.RemoveRecordLines(FileHandling.NOTIFICATIONS_FILE, ID);
            FileHandling.RemoveRecordLines(FileHandling.APPLICANT_RECORD_FILE, ID, 5, scholar.ScholarScholarshipType);

            Program.Box("bold green", "Scholar Successfully Deleted!");
            Program.EnterToContinue();
        }
    }
}
