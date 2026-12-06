using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scholarship_Application___Final
{
    internal partial class Moderator
    {
        public void ScholarshipsRecordMenu()
        {
            while (true)
            {
                Program.ClearResetDisplay();
                int choice = Program.Menu("Scholarship Record", true, "View Scholarship", "Add a Scholarship", "Remove a Scholarship", "Edit/Modify Scholarship Details");
                switch (choice)
                {
                    case 1:
                        Scholarship.ScholarshipDetailsDisplay();
                        break;
                    case 2:
                        AddScholarship();
                        break;
                    case 3:
                        RemoveScholarship();
                        break;
                    case 4:
                        ModifyScholarship();
                        break;
                    case 0:
                        return;
                    default:
                        Program.InvalidInput();
                        break;
                }
            }
        }
        public void AddScholarship()
        {
            Program.ClearResetDisplay();
            Program.Box("bold yellow", "SCHOLARSHIP DETAILS");
            Console.WriteLine();

            string name = Program.CheckInput("Scholarship Name: ");

            // Block Duplicate Scholarship
            if (File.Exists(FileHandling.SCHOLARSHIP_TYPES_FILE))
            {
                string[] existing = FileHandling.ReadLines(FileHandling.SCHOLARSHIP_TYPES_FILE);
                for (int i = 0; i < existing.Length; i++)
                {
                    if (existing[i].Split('|')[0].ToLower() == name.ToLower())
                    {
                        Program.Box("yellow", "-- Scholarship Already Exists! --");
                        Program.EnterToContinue();
                        return;
                    }
                }
            }
            else
            {
                Program.Box("yellow", "-- No Scholarships FILE Found! --", "Please Relaunch Program to Initialize");
                Program.EnterToContinue();
                return;
            }

            int benefitAmount = int.Parse(Program.CheckNumber("Number of Benefits (1-10): ", 1, 10));
            string benefits = Program.AskList("Benefit", benefitAmount);

            int reqAmount = int.Parse(Program.CheckNumber("Number of Requirements (1-10): ", 1, 10));
            string requirements = Program.AskList("Requirement", reqAmount);

            // Name|Requirement Amount|Benefits|Requirements
            string line = name + "|" + reqAmount + "|" + benefits + "|" + requirements;
            FileHandling.AppendNewRecordLine(FileHandling.SCHOLARSHIP_TYPES_FILE, line);

            // One line per requirement: Scholarship|Requirement
            string[] reqList = requirements.Split(';');
            for (int i = 0; i < reqList.Length; i++)
            {
                FileHandling.AppendNewRecordLine(FileHandling.REQUIREMENTS_TYPES_FILE, name + "|" + reqList[i]);
            }

            Console.WriteLine();
            Program.Box("bold green", "Scholarship Successfully Added!");
            Program.EnterToContinue();
        }

        public void RemoveScholarship()
        {
            while (true)
            {
                Program.ClearResetDisplay();

                if (!File.Exists(FileHandling.SCHOLARSHIP_TYPES_FILE) || FileHandling.ReadLines(FileHandling.SCHOLARSHIP_TYPES_FILE).Length == 0)
                {
                    Program.Box("yellow", "-- No Scholarships Found! --");
                    Program.EnterToContinue();
                    return;
                }

                Program.Box("bold yellow", "SCHOLARSHIP DELETION");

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
                else
                {
                    string chosen = types[type - 1].Split('|')[0];

                    if (!File.Exists(FileHandling.SCHOLAR_RECORD_FILE)) return;
                    string[] lines = FileHandling.ReadLines(FileHandling.SCHOLAR_RECORD_FILE);

                    for (int i = 0; i < lines.Length; i++)
                    {
                        string[] parts = lines[i].Split('|');
                        if (parts.Length < 7) continue;
                        if (parts[5] == chosen)
                        {
                            Program.Box("red", "Cannot Delete Scholarship!", "There are Scholars/Applicants", "That Belong to this Scholarship");
                            Program.EnterToContinue();
                            return;
                        }
                    }

                    if (!File.Exists(FileHandling.APPLICANT_RECORD_FILE)) return;
                    lines = FileHandling.ReadLines(FileHandling.APPLICANT_RECORD_FILE);

                    for (int i = 0; i < lines.Length; i++)
                    {
                        string[] parts = lines[i].Split('|');
                        if (parts.Length < 7) continue;
                        if (parts[5] == chosen)
                        {
                            Program.Box("red", "Cannot Delete Scholarship!", "There are Scholars/Applicants", "That Belong to this Scholarship");
                            Program.EnterToContinue();
                            return;
                        }
                    }

                    int choice = Program.Menu("Are You Sure You Want to Delete This Scholarship?", false, "Yes", "No");
                    if (choice != 1) return;
                    FileHandling.RemoveRecordLines(FileHandling.SCHOLARSHIP_TYPES_FILE, chosen);
                    FileHandling.RemoveRecordLines(FileHandling.REQUIREMENTS_TYPES_FILE, chosen);

                    Program.Box("bold green", "Scholarship Successfully Deleted!");
                    Program.EnterToContinue();
                    return;
                }
            }
        }

        public void ModifyScholarship()
        {
            string[] chosen;
            int lineIndex = 0;
            while (true)
            {
                Program.ClearResetDisplay();

                if (!File.Exists(FileHandling.SCHOLARSHIP_TYPES_FILE) || FileHandling.ReadLines(FileHandling.SCHOLARSHIP_TYPES_FILE).Length == 0)
                {
                    Program.Box("yellow", "-- No Scholarships Found! --");
                    Program.EnterToContinue();
                    return;
                }

                Program.Box("bold yellow", "MODIFY SCHOLARSHIP");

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
                else
                {
                    chosen = types[type - 1].Split('|');
                    lineIndex = type - 1;
                    break;
                }
            }

            if (chosen.Length < 4) return;
            Scholarship.ScholarshipInformation(chosen);
            int choice = Program.Menu("Please Choose Which Part to Modify:", false, "Scholarship Name", "Description/Benefits", "Requirements");
            switch (choice)
            {
                case 1:
                    string name = Program.CheckInput("New Scholarship Name: ");
                    string[] existing = FileHandling.ReadLines(FileHandling.SCHOLARSHIP_TYPES_FILE);

                    for (int i = 0; i < existing.Length; i++)
                    {
                        if (i == lineIndex) continue;
                        if (existing[i].Split('|')[0].ToLower() == name.ToLower())
                        {
                            Program.Box("yellow", "-- Scholarship Already Exists! --");
                            Program.EnterToContinue();
                            return;
                        }
                    }

                    string prevName = chosen[0];
                    chosen[0] = name;
                    existing[lineIndex] = string.Join("|", chosen);                                       
                    
                    FileHandling.WriteLines(FileHandling.SCHOLARSHIP_TYPES_FILE, existing);

                    Program.RenameInFile(FileHandling.REQUIREMENTS_TYPES_FILE, 0, prevName, name);
                    Program.RenameInFile(FileHandling.SCHOLAR_RECORD_FILE, 5, prevName, name);
                    Program.RenameInFile(FileHandling.APPLICANT_RECORD_FILE, 5, prevName, name);
                    Program.RenameInFile(FileHandling.NOTIFICATIONS_FILE, 4, prevName, name);

                    Program.Box("bold green", "Scholarship Successfully Updated!");
                    Program.EnterToContinue();
                    return;
                case 2:
                    int benefitAmount = int.Parse(Program.CheckNumber("Number of Benefits (1-10): ", 1, 10));
                    string benefits = Program.AskList("Benefit", benefitAmount);
                    chosen[2] = benefits;

                    existing = FileHandling.ReadLines(FileHandling.SCHOLARSHIP_TYPES_FILE);
                    existing[lineIndex] = string.Join("|", chosen);
                    FileHandling.WriteLines(FileHandling.SCHOLARSHIP_TYPES_FILE, existing);

                    Program.Box("bold green", "Scholarship Successfully Updated!");
                    Program.EnterToContinue();
                    return;
                case 3:
                    if (!File.Exists(FileHandling.APPLICANT_RECORD_FILE)) return;
                    string[] lines = FileHandling.ReadLines(FileHandling.APPLICANT_RECORD_FILE);

                    for (int i = 0; i < lines.Length; i++)
                    {
                        string[] parts = lines[i].Split('|');
                        if (parts.Length < 7) continue;
                        if (parts[5] == chosen[0])
                        {
                            Program.Box("red", "Cannot Modify Requirements!", "There are Scholars/Applicants", "That Belong to this Scholarship");
                            Program.EnterToContinue();
                            return;
                        }
                    }

                    if (!File.Exists(FileHandling.SCHOLAR_RECORD_FILE)) return;
                    lines = FileHandling.ReadLines(FileHandling.SCHOLAR_RECORD_FILE);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string[] parts = lines[i].Split('|');
                        if (parts.Length < 7) continue;
                        if (parts[5] == chosen[0])
                        {
                            Program.Box("red", "Cannot Modify Requirements!", "There are Scholars/Applicants", "That Belong to this Scholarship");
                            Program.EnterToContinue();
                            return;
                        }
                    }

                    int reqAmount = int.Parse(Program.CheckNumber("Number of Requirements (1-10): ", 1, 10));
                    string requirements = Program.AskList("Requirement", reqAmount);
                    chosen[1] = reqAmount.ToString();
                    chosen[3] = requirements;

                    existing = FileHandling.ReadLines(FileHandling.SCHOLARSHIP_TYPES_FILE);
                    existing[lineIndex] = string.Join("|", chosen);
                    FileHandling.WriteLines(FileHandling.SCHOLARSHIP_TYPES_FILE, existing);

                    FileHandling.RemoveRecordLines(FileHandling.REQUIREMENTS_TYPES_FILE, chosen[0]);
                    string[] reqList = requirements.Split(';');
                    for (int i = 0; i < reqList.Length; i++)
                    {
                        FileHandling.AppendNewRecordLine(FileHandling.REQUIREMENTS_TYPES_FILE, chosen[0] + "|" + reqList[i]);
                    }

                    Program.Box("bold green", "Scholarship Successfully Updated!");
                    Program.EnterToContinue();
                    return;
                default:
                    Program.InvalidInput();
                    break;
            }
        }
    }
}
