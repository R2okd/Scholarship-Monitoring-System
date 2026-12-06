<img width="726" height="464" alt="Screenshot 2026-12-06 131629" src="https://github.com/user-attachments/assets/c9a78609-a9cc-4e09-9ac3-a21526d695b4" />

# Scholarship Requirements and Application Monitoring System

A C# console application that helps a scholarship office manage applicants, scholars, and their semester requirements. Students can apply and track their status, while moderators approve applications and monitor requirements. All data is saved in text files using file handling, so no database is needed.

Final project for **CPE261 - H1**.

by **John Benedict D. Tangaro** BSCPE - 2.

Instructor: Engr. Julian N. Semblante

## Features

**Students**
- Apply for a scholarship
- View application status and scholarship status
- View and update requirements per semester
- Read notifications and announcements

**Moderators**
- Register and log in with an ID and password
- Add, search, view, update, and delete scholars
- Approve, deny, search, and delete applications
- Add, modify, and remove scholarships
- Send announcements and requirement reminders

## Built With

- C# (console application)
- .NET 10.0
- Visual Studio
- System.IO (file handling)
- [Spectre.Console](https://spectreconsole.net) (NuGet package) for panels, tables, and menus

## How to Run

1. Clone or download this repository.
2. Open the `.sln` file in Visual Studio.
3. Let Visual Studio restore the NuGet packages (Spectre.Console).
4. Press **F5** to build and run.
5. On first run, the seven `.txt` data files are created automatically next to the executable.
6. To create the first moderator, choose **Admin/Moderator** and follow the registration prompts.

## File Handling

Records are stored in pipe-delimited `.txt` files (one record per line):

| File | Purpose |
|---|---|
| ApplicantRecord.txt | Scholarship applications and status |
| ScholarRecord.txt | Approved scholars and semester statuses |
| ScholarRequirementsRecord.txt | Requirements per scholar and semester |
| ScholarshipTypes.txt | Scholarships offered |
| RequirementsTypes.txt | Requirements of each scholarship |
| ModeratorRecord.txt | Moderator accounts |
| Notifications.txt | Announcements, application results, reminders |

Create, read, update, and delete are done with `File.CreateText`, `File.ReadAllLines`, `File.WriteAllLines`, and `File.AppendAllText`. File problems (a locked or read-only file) are caught in `FileHandling` and raised as a custom `FileAccessException`, which is handled once in `Main`, so the program shows a message instead of crashing.

## Project Structure

| Class | Purpose |
|---|---|
| Program | Main loop, menus, login, input checks, and display helpers |
| Student (abstract) | Base class for Scholar and Applicant |
| Scholar / Applicant | Student types; both implement
