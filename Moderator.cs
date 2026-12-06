using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Scholarship_Application___Final
{
    internal partial class Moderator
    {
        private string moderatorName = "";
        private string moderatorID = "";

        public string ModeratorName
        {
            get { return this.moderatorName; }
            set { this.moderatorName = value; }
        }
        public string ModeratorID
        {
            get { return this.moderatorID; }
            set { this.moderatorID = value; }
        }

        public void NotificationsManagerMenu()
        {
            while (true)
            {
                Program.ClearResetDisplay();
                int choice = Program.Menu("Notifications Manager", true, "Send an Announcement", "Send a Requirement Reminder");
                switch (choice)
                {
                    case 1:
                        SendAnnouncement();
                        break;
                    case 2:
                        SendReminder();
                        break;
                    case 0:
                        return;
                    default:
                        Program.InvalidInput();
                        break;
                }
            }
        }

        public void SendAnnouncement()
        {
            Program.ClearResetDisplay();
            Program.ColoredHeader("bold white", "Send Announcement");

            if (!File.Exists(FileHandling.SCHOLAR_RECORD_FILE)) return;

            string target = Program.CheckInput("Enter Scholar ID (or Enter ALL): ");
            if (target.ToUpper() != "ALL" && !Program.FindScholar(target))
            {
                Program.Box("yellow", "-- Scholar Not Found! --");
                Program.EnterToContinue();
                return;
            }

            string content = Program.CheckInput("Announcement Details/Content: ");
            string dateToday = DateTime.Now.ToString("MMMM d, yyyy");

            string[] scholars = FileHandling.ReadLines(FileHandling.SCHOLAR_RECORD_FILE);
            int sent = 0;
            for (int i = 0; i < scholars.Length; i++)
            {
                string[] p = scholars[i].Split('|');
                if (p.Length < 9) continue;

                if (target.ToUpper() == "ALL" || p[0] == target)
                {
                    FileHandling.AppendNewRecordLine(FileHandling.NOTIFICATIONS_FILE, p[0] + "|ANNOUNCEMENT|" + dateToday + "|" + content + "|" + this.moderatorName);
                    sent++;
                }
            }

            Console.WriteLine(Program.Header("Announcement Sent to {" + sent + "} Scholar(s)"));
            Program.EnterToContinue();
        }

        public void SendReminder()
        {
            Program.ClearResetDisplay();
            Program.ColoredHeader("bold white", "Send Requirement Reminder");

            string ID = Program.CheckInput("Enter Scholar ID: ");
            if (!Program.FindScholar(ID))
            {
                Program.Box("yellow", "-- Scholar Not Found! --");
                Program.EnterToContinue();
                return;
            }

            Scholar scholar = new Scholar();
            scholar.RetrieveScholarDetails(ID);

            string topic = Program.CheckInput("Topic (e.g. OVERDUE): ").ToUpper();
            string requirement = Program.CheckInput("Requirement: ");
            string description = Program.CheckInput("Message/Description: ");
            string dateToday = DateTime.Now.ToString("MMMM d, yyyy");

            FileHandling.AppendNewRecordLine(FileHandling.NOTIFICATIONS_FILE, scholar.StudentID + "|Requirements Notification|" + dateToday + "|" + topic + "|" + scholar.ScholarScholarshipType + "|" + requirement + "|" + description + "|" + this.moderatorName);

            Program.Box("bold green", "Reminder Sent!");
            Program.EnterToContinue();
        }

        public void OptionsMenu()
        {
            while (true)
            {
                Program.ClearResetDisplay();
                int choice = Program.Menu("Options", true, "Change Display Name", "Change Password", "Change ID Number");
                switch (choice)
                {
                    case 1:
                        ChangeDisplayName();
                        break;
                    case 2:
                        ChangePassword();
                        break;
                    case 3:
                        ChangeModeratorID();
                        break;
                    case 0:
                        return;
                    default:
                        Program.InvalidInput();
                        break;
                }
            }
        }

        private void UpdateModeratorRecord(int field, string newValue)
        {
            string[] lines = FileHandling.ReadLines(FileHandling.MODERATOR_RECORD_FILE);

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length < 3) continue;

                if (parts[0] == this.moderatorID)
                {
                    parts[field] = newValue;
                    lines[i] = string.Join("|", parts);
                }
            }

            FileHandling.WriteLines(FileHandling.MODERATOR_RECORD_FILE, lines);
        }

        public void ChangeDisplayName()
        {
            Program.ClearResetDisplay();
            Program.ColoredHeader("bold white", "Change Display Name");
            Console.WriteLine("Current Name: {0}\n", this.moderatorName);

            string newName = Program.CheckInput("Enter New Display Name: ");

            int choice = Program.Menu("Save This Name?", false, "Yes", "No");
            if (choice != 1) return;

            UpdateModeratorRecord(1, newName);
            this.moderatorName = newName;

            Program.Box("bold green", "Display Name Updated!");
            Program.EnterToContinue();
        }

        public void ChangePassword()
        {
            Program.ClearResetDisplay();
            Program.ColoredHeader("bold white", "Change Password");

            string current = Program.AskPassword("Enter Current Password: ");
            if (Program.RetrieveModeratorDetails(this.moderatorID, current) == "")
            {
                Program.ErrorHeader("Incorrect Password!");
                Program.EnterToContinue();
                return;
            }

            string newPassword = Program.AskPassword("Enter New Password: ");
            string confirm = Program.AskPassword("Confirm New Password: ");

            if (newPassword != confirm)
            {
                Program.ErrorHeader("Passwords Do Not Match!");
                Program.EnterToContinue();
                return;
            }

            UpdateModeratorRecord(2, newPassword);

            Program.Box("bold green", "Password Updated!");
            Program.EnterToContinue();
        }

        public void ChangeModeratorID()
        {
            Program.ClearResetDisplay();
            Program.ColoredHeader("bold white", "Change ID Number");
            Console.WriteLine("Current ID: {0}\n", this.moderatorID);

            string newID = Program.CheckInput("Enter New ID Number: ");

            string[] lines = FileHandling.ReadLines(FileHandling.MODERATOR_RECORD_FILE);
            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                if (parts.Length < 3) continue;

                if (parts[0] == newID)
                {
                    Program.ErrorHeader("That ID Is Already Taken!");
                    Program.EnterToContinue();
                    return;
                }
            }

            int choice = Program.Menu("Save This ID?", false, "Yes", "No");
            if (choice != 1) return;

            UpdateModeratorRecord(0, newID);
            this.moderatorID = newID;

            Program.Box("bold green", "ID Number Updated!");
            Program.EnterToContinue();
        }
    }
}
