using Spectre.Console;
using System.Net.NetworkInformation;
using static Scholarship_Application___Final.FileHandling;

namespace Scholarship_Application___Final
{
    internal interface INotification
    {
        void NotificationsDisplay();
    }

    internal class Program
    {
        public const int WIDTH = 100;

        // Main Program
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            while (true)
            {
                try
                {
                    FileHandling.InitializeFiles();

                    ClearResetDisplay();
                    int choice = Menu("Log In As:", true, "Student", "Admin/Moderator");
                    switch (choice)
                    {
                        case 1:
                            ConfirmStudentMenu();
                            break;
                        case 2:
                            ConfirmModeratorMenu();
                            break;
                        case 0:
                            Console.WriteLine("\n~~ Goodbye! ~~");
                            return;
                        default:
                            InvalidInput();
                            continue;
                    }
                }
                catch (FileAccessException e)
                {
                    ErrorHeader(e.Message);
                    EnterToContinue();
                }
            }
        }

        // Scholar Menu
        public static void ConfirmStudentMenu()
        {
            ClearResetDisplay();
            string ID = Program.CheckID("Please Enter Your ID Number: ");

            if (FindScholar(ID) == true) ScholarMenu(ID);
            else if (FindApplicant(ID) == true) ApplicantMenu(ID);
            else
            {
                ClearResetDisplay();
                Box("bold red", "Your Details/Record Was Not Found");
                Console.WriteLine();
                int choice = Menu("Are You an Existing Scholar?", false, "Yes", "No");
                switch (choice)
                {
                    case 1:
                        ClearResetDisplay();
                        Box("white", "Scholar Records Are Added By A Moderator.", "Please Ask a Moderator To Add Your Record.");
                        EnterToContinue();
                        break;
                    case 2:
                        ClearResetDisplay();
                        choice = Menu("Would You Like to Apply for a Scholarship?", false, "Yes", "No");
                        switch (choice)
                        {
                            case 1:
                                ApplicantMenu(ID);
                                break;
                            case 2:
                                return;
                            default:
                                InvalidInput();
                                break;
                        }
                        break;
                    default:
                        InvalidInput();
                        break;
                }
            }
        }
        public static bool FindScholar(string searchID)
        {
            if (!File.Exists(FileHandling.SCHOLAR_RECORD_FILE)) return false;
            string[] lines = FileHandling.ReadLines(FileHandling.SCHOLAR_RECORD_FILE);

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length < 9) continue;

                if (parts[0] == searchID) return true;
            }

            return false;
        }
        public static void ScholarMenu(string ID)
        {
            Scholar scholar = new Scholar();
            scholar.RetrieveScholarDetails(ID);

            while (true)
            {
                ClearResetDisplay();
                AnsiConsole.MarkupLine("[grey]Student:[/] [aqua]" + Markup.Escape(scholar.StudentID) + " " + Markup.Escape(scholar.StudentName) + "[/]\n");
                int choice = Menu("Scholar's Menu", true, "Scholarship Status", "Scholarship Requirements", "Notifications & Announcements", "Offered Scholarships List", "View Your Details");
                switch (choice)
                {
                    case 1:
                        scholar.ScholarshipStatusDisplay();
                        break;
                    case 2:
                        scholar.ScholarshipRequirementsDisplay();
                        break;
                    case 3:
                        scholar.NotificationsDisplay();
                        break;
                    case 4:
                        ClearResetDisplay();
                        Scholarship.ScholarshipsList();
                        break;
                    case 5:
                        scholar.ViewDetailsDisplay();
                        break;
                    case 0:
                        return;
                    default:
                        InvalidInput();
                        break;
                }
            }
        }

        // Applicant Menu
        public static void ApplicantMenu(string ID)
        {
            Applicant applicant = new Applicant();
            applicant.StudentID = ID;
            applicant.RetrieveApplicantDetails(ID);

            while (true)
            {
                ClearResetDisplay();
                AnsiConsole.MarkupLine("[grey]Student:[/] [aqua]" + Markup.Escape(ID) + " " + Markup.Escape(applicant.StudentName) + "[/]\n");
                int choice = Menu("Applicant's Menu", true, "Apply For a Scholarship", "View Scholarship Application Status", "View Offered Scholarship Details", "View Your Details", "Notifications & Announcements");
                switch (choice)
                {
                    case 1:
                        applicant.ScholarshipApplication();
                        break;
                    case 2:
                        applicant.ApplicationStatusDisplay();
                        break;
                    case 3:
                        Scholarship.ScholarshipDetailsDisplay();
                        break;
                    case 4:
                        applicant.ViewDetailsDisplay();
                        break;
                    case 5:
                        applicant.NotificationsDisplay();
                        break;                      
                    case 0:
                        return;
                    default:
                        InvalidInput();
                        break;
                }
            }
        }
        public static bool FindApplicant(string searchID)
        {
            if (!File.Exists(FileHandling.APPLICANT_RECORD_FILE)) return false;
            string[] lines = FileHandling.ReadLines(FileHandling.APPLICANT_RECORD_FILE);

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length < 7) continue;

                if (parts[0] == searchID) return true;
            }

            return false;
        }

        // Moderator Menu
        public static void ConfirmModeratorMenu()
        {
            ClearResetDisplay();

            bool codeVerified = false;
            
            if (!File.Exists(FileHandling.MODERATOR_RECORD_FILE) || new FileInfo(FileHandling.MODERATOR_RECORD_FILE).Length == 0)
            {
                ErrorHeader("NO MODERATORS FOUND!");
                EnterToContinue();
                if (!VerifyModeratorRegisterCode()) return;
                codeVerified = true;
            }

            string ID = CheckInput("Please Enter Your ID Number: ");
            string password = AskPassword("Password: ");
            string name = RetrieveModeratorDetails(ID, password);

            if (name != "")
            {
                ModeratorMenu(ID, name);
                return;
            }

            if (!codeVerified)
            {
                Box("yellow", "INVALID CREDENTIALS", "Your Details/Record Was Not Found");
                Console.WriteLine();
                int choice = Menu("Would You Like to Add/Register As Moderator?", false, "Yes", "No");
                switch (choice)
                {
                    case 1:
                        if (!VerifyModeratorRegisterCode()) return;
                        break;
                    case 2:
                        return;
                    default:
                        InvalidInput();
                        return;
                }
            }

            RegisterModerator(ID, password);
        }
        public static bool FindModerator(string ID)
        {
            if (!File.Exists(FileHandling.MODERATOR_RECORD_FILE)) return false;

            string[] lines = FileHandling.ReadLines(FileHandling.MODERATOR_RECORD_FILE);
            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length < 3) continue;
                if (parts[0] == ID) return true;
            }

            return false;
        }
        public static string RetrieveModeratorDetails(string ID, string password)
        {
            if (!File.Exists(FileHandling.MODERATOR_RECORD_FILE)) return "";

            string[] lines = FileHandling.ReadLines(FileHandling.MODERATOR_RECORD_FILE);
            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length < 3) continue;

                if (parts[0] == ID && parts[2] == password) return parts[1];
            }

            return "";
        }
        public static bool VerifyModeratorRegisterCode()
        {
            ClearResetDisplay();
            string code = CheckInput("Please Enter Moderator Register Code To Continue: ");

            if (code == "123456789") return true;

            ErrorHeader("INVALID CODE!");

            Box("bold yellow", "Please Inform Head Admin To Register/Get Code!");
            EnterToContinue();

            return false;
        }

        public static void RegisterModerator(string ID, string password)
        {
            if (FindModerator(ID))
            {
                ErrorHeader("DUPLICATE Moderator!");
                EnterToContinue();
                return;
            }

            string name = CheckInput("Please Enter Your Name: ");
            FileHandling.AppendNewRecordLine(FileHandling.MODERATOR_RECORD_FILE, ID + "|" + name + "|" + password);
            ModeratorMenu(ID, name);
        }
        public static void ModeratorMenu(string moderatorID, string moderatorName)
        {
            Moderator moderator = new Moderator();
            moderator.ModeratorID = moderatorID;
            moderator.ModeratorName = moderatorName;

            while (true)
            {
                ClearResetDisplay();
                Program.ColoredHeader("bold yellow", "  WELCOME  ");
                AnsiConsole.MarkupLine("[grey]Moderator:[/] [aqua]" + Markup.Escape(moderator.ModeratorName) + "[/]\n");
                int choice = Menu("Moderator's Menu", true, "Scholars Record", "Applicants Record", "Scholarships Record", "Notifications Manager", "Options");
                switch (choice)
                {
                    case 1:
                        moderator.ScholarsRecordMenu();
                        break;
                    case 2:
                        moderator.ApplicantsRecordMenu();
                        break;
                    case 3:
                        moderator.ScholarshipsRecordMenu();
                        break;
                    case 4:
                        moderator.NotificationsManagerMenu();
                        break;
                    case 5:
                        moderator.OptionsMenu();
                        break;
                    case 0:
                        return;
                    default:
                        InvalidInput();
                        break;
                }
            }
        }

        // Methods Used in Other Classes        
        public static int ChooseSemester()
        {
            int semester = Menu("Which Semestral Record Would You Like to View?", false, "First Semester", "Second Semester");
            if (semester < 1 || semester > 2) semester = 0;

            ClearResetDisplay();
            switch (semester)
            {
                case 1:
                    Box("bold yellow", "First Semester");
                    Console.WriteLine();
                    break;
                case 2:
                    Box("bold yellow", "Second Semester");
                    Console.WriteLine();
                    break;
                default:
                    InvalidInput();
                    return 0;
            }

            return semester;
        }

        // Helper Methods
        public static void ClearResetDisplay()
        {
            // Cosmetic Helper for Reducing Clutter and Reset Display w/ Title
            Console.Clear();
            var panel = new Panel(new Markup("[bold yellow]Scholarship Requirements and Application Monitoring System[/]").Centered());
            panel.Border(BoxBorder.Double);
            panel.BorderColor(Color.Aqua);
            panel.Width = WIDTH;
            AnsiConsole.Write(panel);
            Console.WriteLine();
        }

        public static int Menu(string title, bool hasExit = true, params string[] options)
        {
            string body = "";
            for (int i = 0; i < options.Length; i++)
            {
                if (i == options.Length - 1) body += "[aqua]" + (i + 1) + ")[/] " + Markup.Escape(options[i]);
                else body += "[aqua]" + (i + 1) + ")[/] " + Markup.Escape(options[i]) + "\n";
            }
            if (hasExit)
            {
                string exitText = (title == "Log In As:") ? "Exit" : "Back";
                body += "\n\n[grey]0)[/] " + exitText;
            }

            ShowPanel("bold yellow", title, body);

            Console.Write(":: ");
            if (!int.TryParse(Console.ReadLine(), out int choice)) choice = -1;
            return choice;
        }

        public static string NumberedList(string title, string text)
        {
            // For Printing Numbered Details For Display Purposes
            string body = title + "\n";
            string[] items = text.Split(';');
            for (int i = 0; i < items.Length; i++)
            {
                if (i == items.Length - 1) body += (i + 1) + ") " + items[i].Trim();
                else body += (i + 1) + ") " + items[i].Trim() + "\n";
            }
            return body;
        }

        public static string CheckInput(string label)
        {
            // Check Input If NULL or ""
            while (true)
            {
                AnsiConsole.Markup("[bold yellow]" + label + "[/]");
                string input = Console.ReadLine().Trim();

                if (!string.IsNullOrWhiteSpace(input) && !input.Contains('|') && !input.Contains('[') && !input.Contains(']')) return input;

                ErrorHeader("INVALID INPUT! Input cannot be EMPTY or Contain | [ ]");
            }
        }
        public static string AskPassword(string label)
        {
            return AnsiConsole.Prompt(new TextPrompt<string>("[bold yellow]" + label + "[/]").Secret().Validate(p => p.Contains('|') ? ValidationResult.Error("'|' Is Not Allowed") : ValidationResult.Success()));
        }
        public static void EnterToContinue()
        {
            // Helper to Pause Menu Before Exit
            string t = " Please Press Enter to Continue ";
            int left = Math.Max(0, (WIDTH - t.Length) / 2);
            int right = Math.Max(0, WIDTH - t.Length - left);
            Console.WriteLine("\n" + new string('=', left) + t + new string('=', right));
            Console.ReadLine();
        }

        public static void InvalidInput()
        {
            // Invalid Input Helper Display
            ErrorHeader("INVALID INPUT!");
            EnterToContinue();
        }

        public static bool IsValidID(string ID)
        {
            // Check ID Input
            return ID.Length == 11 && ID[2] == '-' && ID[7] == '-' && ID[0..2].All(char.IsDigit) && ID[3..7].All(char.IsDigit) && ID[8..].All(char.IsDigit);
        }

        public static string CheckID(string label)
        {
            // Check ID if Following the Right Format
            while (true)
            {
                string input = CheckInput(label);
                if (IsValidID(input)) return input;
                ClearResetDisplay();
                ErrorHeader("ID Format Must Be Followed! (e.g. 25-8653-402)");
            }
        }
        public static int CheckInt(string label)
        {
            // Check INT Input
            while (true)
            {
                string input = CheckInput(label);
                if (int.TryParse(input, out int n)) return n;
                ErrorHeader("Please Enter a Number");
            }
        }
        public static string CheckNumber(string label, int min, int max)
        {
            // Check Number Input if Within Given Range
            while (true)
            {
                string input = CheckInput(label);
                if (int.TryParse(input, out int n) && n >= min && n <= max) return input;
                ErrorHeader("Please Enter a number from " + min + " to " + max);
            }
        }

        public static string CheckDate(string label)
        {
            // Check if the Date Input is Valid
            while (true)
            {
                string input = CheckInput(label);
                if (DateTime.TryParseExact(input, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime d)) return input;
                ErrorHeader("Use Format YYYY-MM-DD (e.g. 2026-12-15)");
            }
        }

        public static bool IsOverdue(string status, string due)
        {
            // Check if the Scholar has not Submitted Requirement after the Overdue Date
            if (status == "Submitted" || status == "Approved") return false;
            return DateTime.TryParseExact(due, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime d) && DateTime.Today > d;
        }

        public static string AskList(string label, int amount)
        {
            // Allows Input For Multiple Lines (e.g. Scholarship Details) 
            string result = "";
            for (int i = 0; i < amount; i++)
            {
                string item = Program.CheckInput(label + " (" + (i + 1) + "): ");

                if (item.Contains(';'))
                {
                    ErrorHeader("';' Is Not Allowed");
                    i--;
                    continue;
                }

                if (result != "") result += ";";
                result += item;
            }
            return result;
        }

        public static void RenameInFile(string fileName, int index, string prevName, string newName)
        {
            // Find Previous Name and Rename in the Text File
            if (!File.Exists(fileName)) return;
            string[] lines = FileHandling.ReadLines(fileName);
            for (int i = 0; i < lines.Length; i++)
            {
                string[] p = lines[i].Split('|');
                if (p.Length > index && p[index] == prevName)
                {
                    p[index] = newName;
                    lines[i] = string.Join("|", p);
                }
            }                        
            FileHandling.WriteLines(fileName, lines);
        }

        public static string Header(string title)
        {
            // Cosmetic Header Helper
            string t = " " + title + " ";
            int left = Math.Max(0, (WIDTH - t.Length) / 2);
            int right = Math.Max(0, WIDTH - t.Length - left);
            return new string('=', left) + t + new string('=', right);
        }
        public static void ColoredHeader(string color, string title)
        {
            // Cosmetic Colored Header Helper
            string t = " " + title + " ";
            int left = Math.Max(0, (WIDTH - t.Length) / 2);
            int right = Math.Max(0, WIDTH - t.Length - left);
            AnsiConsole.MarkupLine(new string('=', left) + "[" + color + "]" + t + "[/]" + new string('=', right));
        }
        public static void SuccessHeader(string title)
        {
            // Cosmetic Green Success Label
            AnsiConsole.MarkupLine("[bold white on green]" + Markup.Escape(Header(title)) + "[/]");
        }

        public static void ErrorHeader(string title)
        {
            // Cosmetic Red Error Label
            AnsiConsole.MarkupLine("[bold white on red]" + Markup.Escape(Header(title)) + "[/]");
        }

        public static string Colored(string status, int width = 0)
        {
            // Cosmetic Automatic Color Indicator For Status
            string color = "yellow";
            if (status == "Approved" || status == "Complete") color = "green";
            if (status == "Submitted") color = "aqua";
            else if (status == "Denied" || status == "Lacking" || status == "Overdue" || status == "OVERDUE") color = "red";
            else if (status == "---") color = "grey";

            string text = Markup.Escape(status.PadRight(width));
            //if (color == "yellow") return "[black on yellow]" + text + "[/]";
            return "[bold " + color + "] " + text + " [/]";            
        }

        public static string Center(string text)
        {
            // Cosmetic Center Text Display
            int left = (WIDTH - text.Length) / 2;
            if (left < 0) left = 0;
            return new string(' ', left) + text;
        }

        public static void Box(string color, params string[] lines)
        {
            // Cosmetic Enclose Center Text Display in a Box
            string border = new string('=', WIDTH);
            AnsiConsole.MarkupLine("[" + color + "]" + border + "[/]");
            for (int i = 0; i < lines.Length; i++)
            {
                AnsiConsole.MarkupLine("[" + color + "]" + Markup.Escape(Center(lines[i])) + "[/]");
            }
            AnsiConsole.MarkupLine("[" + color + "]" + border + "[/]");
        }

        public static void ShowPanel(string titleColor, string title, string body)
        {
            var p = new Panel(new Markup(body));
            p.Header("[" + titleColor + "]" + title + "[/]", Justify.Center);
            p.Border(BoxBorder.Rounded);
            p.BorderColor(Color.Aqua);
            p.Width = WIDTH;
            AnsiConsole.Write(p);
        }
    }
}
