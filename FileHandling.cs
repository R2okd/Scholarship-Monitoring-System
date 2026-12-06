using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Scholarship_Application___Final
{
    internal class FileHandling
    {
        public const string APPLICANT_RECORD_FILE = "ApplicantRecord.txt";
        public const string SCHOLAR_RECORD_FILE = "ScholarRecord.txt";
        public const string MODERATOR_RECORD_FILE = "ModeratorRecord.txt";
        public const string NOTIFICATIONS_FILE = "Notifications.txt";
        public const string REQUIREMENTS_TYPES_FILE = "RequirementsTypes.txt";
        public const string SCHOLAR_REQUIREMENTS_RECORD_FILE = "ScholarRequirementsRecord.txt";
        public const string SCHOLARSHIP_TYPES_FILE = "ScholarshipTypes.txt";

        public static void InitializeFiles()
        {
            string[] files = { SCHOLARSHIP_TYPES_FILE, SCHOLAR_REQUIREMENTS_RECORD_FILE, 
                SCHOLAR_RECORD_FILE, REQUIREMENTS_TYPES_FILE, 
                NOTIFICATIONS_FILE, MODERATOR_RECORD_FILE, 
                APPLICANT_RECORD_FILE };
            for (int i = 0; i < files.Length; i++)
            {
                if (!File.Exists(files[i])) using (StreamWriter writer = File.CreateText(files[i])) { }
            }
        }

        public static string[] ReadLines(string fileName)
        {
            try { return File.ReadAllLines(fileName); }
            catch (IOException) { throw new FileAccessException(fileName + " is In Use by Another Program."); }
            catch (UnauthorizedAccessException) { throw new FileAccessException("Access Denied to " + fileName + "."); }
        }

        public static void WriteLines(string fileName, string[] lines)
        {
            try { File.WriteAllLines(fileName, lines); }
            catch (IOException) { throw new FileAccessException(fileName + " is In Use by Another Program."); }
            catch (UnauthorizedAccessException) { throw new FileAccessException("Access Denied to " + fileName + "."); }
        }
        
        public static void AppendNewRecordLine(string fileName, string line)
        {
            try
            {
                // Create a New Line in File & Add New Line if there is no New Line before to AVOID same line data
                if (File.Exists(fileName))
                {
                    string text = File.ReadAllText(fileName);
                    if (text.Length > 0 && !text.EndsWith("\n")) File.AppendAllText(fileName, Environment.NewLine);
                }
                File.AppendAllText(fileName, line + Environment.NewLine);
            }
            catch (IOException)
            {
                throw new FileAccessException(fileName + " is In Use by Another Program.");
            }
            catch (UnauthorizedAccessException)
            {
                throw new FileAccessException("Access Denied to " + fileName + ".");
            }
        }

        public static void RemoveRecordLines(string fileName, string ID)
        {
            if (!File.Exists(fileName)) return;

            string[] lines = FileHandling.ReadLines(fileName);

            int keepCount = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Split('|')[0] != ID) keepCount++;
            }

            string[] kept = new string[keepCount];
            int index = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Split('|')[0] != ID)
                {
                    kept[index] = lines[i];
                    index++;
                }
            }

            FileHandling.WriteLines(fileName, kept);
        }
        public static void RemoveRecordLines(string fileName, string ID, int field, string value)
        {
            if (!File.Exists(fileName)) return;
            string[] lines = FileHandling.ReadLines(fileName);

            int keepCount = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                string[] p = lines[i].Split('|');
                if (!(p.Length > field && p[0] == ID && p[field] == value)) keepCount++;
            }

            string[] kept = new string[keepCount];
            int index = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                string[] p = lines[i].Split('|');
                if (!(p.Length > field && p[0] == ID && p[field] == value))
                {
                    kept[index] = lines[i];
                    index++;
                }
            }

            FileHandling.WriteLines(fileName, kept);
        }

        public static void RemoveLineApplication(string fileName, int lineNumber)
        {
            // To Remove an Application in File
            string[] lines = FileHandling.ReadLines(fileName);
            string[] kept = new string[lines.Length - 1];

            int index = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (i != lineNumber)
                {
                    kept[index] = lines[i];
                    index++;
                }
            }

            FileHandling.WriteLines(fileName, kept);
        }

        public static void CreateRequirements(string ID, string AY, string scholarshipType, string due1, string due2)
        {
            if (!File.Exists(REQUIREMENTS_TYPES_FILE)) return;
            string[] types = FileHandling.ReadLines(REQUIREMENTS_TYPES_FILE);

            for (int sem = 1; sem <= 2; sem++)
            {
                string due = (sem == 1) ? due1 : due2;
                for (int j = 0; j < types.Length; j++)
                {
                    string[] parts = types[j].Split('|');
                    if (parts.Length < 2) continue;
                    if (parts[0] == scholarshipType)
                        AppendNewRecordLine(SCHOLAR_REQUIREMENTS_RECORD_FILE, ID + "|" + AY + "|" + sem + "|" + parts[1] + "|Not Submitted|---|" + due);
                }
            }
        }

        // Exceptions
        public class FileAccessException : ApplicationException
        {
            public FileAccessException(string message) : base(message) { }
        }
    }
}
