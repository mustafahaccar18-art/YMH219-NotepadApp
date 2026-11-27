# YMH219 - Notepad Application (YMH219-NotepadApp)

**Course:** Object-Oriented Programming (YMH 219)  
**Topic:** File Operations (File I/O) & JSON Serialization

## Project Purpose & Description
This project is a **C# / .NET Windows Forms** desktop notepad application that allows users to create, edit, delete, search, and filter notes with titles, categories, and rich text content. Notes are serialized to `notlar.json` using `System.Text.Json` and automatically reloaded whenever the application starts.

## Technologies Used
- **Language:** C#
- **Framework:** .NET 11.0 (Windows Forms)
- **Serialization:** `System.Text.Json`
- **File I/O:** `System.IO` (`File`, `StreamReader`, `StreamWriter`)
- **IDE:** Visual Studio / .NET CLI

*(No external NuGet packages are required; all libraries are included with the .NET SDK.)*

## Setup & Run Instructions
1. Clone the repository:
   ```bash
   git clone https://github.com/mustafahaccar18-art/YMH219-NotepadApp.git
   cd YMH219-NotepadApp
   ```
2. Open `YMH219NotepadApp.csproj` in Visual Studio or run via terminal:
   ```bash
   dotnet build
   dotnet run
   ```

## Core Features
- **Add, Edit, and Delete Notes:** Manage notes with title, category, and rich text content.
- **Automatic JSON Persistence:** Notes are saved to `notlar.json` on every save/delete operation and automatically loaded on startup.
- **Plain Text (.txt) Export:** Export any selected note as a `.txt` file.
- **Search & Category Filtering:** Instant search by title or content, plus filtering by category.
- **Basic Text Formatting:** Bold, Italic, and Underline formatting via `RichTextBox`.
- **Timestamps:** Creation and last-modified timestamps are automatically tracked for each note.
- **Error Handling:** Graceful handling and user-friendly messages for missing or corrupted JSON files.

## Screenshots
![Main Window](screenshots/ekran1.png)
![Export to .txt Dialog](screenshots/ekran2.png)

## Known Limitations / Development Notes
- Formatted text (Bold/Italic/Underline) is stored as plain text (`Text`) in JSON; RTF persistence can be added in a future version.
- `notlar.json` is created in the application's execution directory.

## Student Information
- **Full Name:** [Your Full Name]
- **Student Number:** [Your Student Number]
