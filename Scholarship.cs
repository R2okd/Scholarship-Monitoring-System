using System;
using System.Collections.Generic;
using System.Text;
using Spectre.Console;


namespace Scholarship_Application___Final
{
    internal class Scholarship
    {
        public static void ScholarshipsList(bool pause = true)
        {
            if (!File.Exists(FileHandling.SCHOLARSHIP_TYPES_FILE) || FileHandling.ReadLines(FileHandling.SCHOLARSHIP_TYPES_FILE).Length == 0)
            {
                Program.Box("yellow", "-- No Scholarships Found! --");
                Program.EnterToContinue();
                return;
            }

            string[] lines = FileHandling.ReadLines(FileHandling.SCHOLARSHIP_TYPES_FILE);
            string body = "";
            int found = 0;

            // Name|Requirement Amount|Benefits|Requirements
            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                body += "\n" + (i + 1) + ") " + parts[0];
                found++;
            }

            Program.ShowPanel("bold yellow", "Available Scholarships", body);

            Console.WriteLine(Program.Header("(" + found + ") Scholarship(s) Offered"));

            if (pause)
            {
                Program.EnterToContinue();
            }
        }

        public static void ScholarshipInformation(string[] parts)
        {
            Program.ClearResetDisplay();

            string body = "[bold yellow]" + parts[0] + "[/]";
            body += "\n\n" + Program.NumberedList("[yellow]Benefits:[/]", parts[2]);
            body += "\n\n" + Program.NumberedList("[yellow]Requirements:[/]", parts[3]);

            Program.ShowPanel("bold yellow", "SCHOLARSHIP DETAILS", body);
        }

        public static void ScholarshipDetailsDisplay()
        {
            if (!File.Exists(FileHandling.SCHOLARSHIP_TYPES_FILE) || FileHandling.ReadLines(FileHandling.SCHOLARSHIP_TYPES_FILE).Length == 0)
            {
                Program.Box("yellow", "-- No Scholarships Found! --");
                Program.EnterToContinue();
                return;
            }

            string[] types = FileHandling.ReadLines(FileHandling.SCHOLARSHIP_TYPES_FILE);

            while (true)
            {
                // Name|Requirement Amount|Benefits|Requirements
                Program.ClearResetDisplay();

                Program.Box("bold yellow", "SCHOLARSHIPS OFFERED");
                Console.WriteLine();

                string[] scholarships = new string[types.Length];
                for (int i = 0; i < types.Length; i++)
                {
                    scholarships[i] = types[i].Split('|')[0];
                }

                int choice = Program.Menu("Which Scholarship Do You Want To View?", true, scholarships);
                if (choice == 0) return;
                if (choice < 1 || choice > types.Length)
                {
                    Program.InvalidInput();
                    continue;
                }

                string[] parts = types[choice - 1].Split('|');
                if (parts.Length < 4)
                {
                    Program.Box("bold yellow", "Scholarship Details Are Incomplete");
                    Program.EnterToContinue();
                    continue;
                }

                ScholarshipInformation(parts);
                Program.EnterToContinue();
            }
        }
    }
}
