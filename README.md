
# File System Management

An in-memory file system simulation built with C# and .NET, demonstrating practical applications of Tree Data Structures, Object-Oriented Programming, Recursive Algorithms, and Software Design Principles.

## Project Overview

This project was developed as a practical exercise in Data Structures, specifically Trees.

The main objective was not only to implement basic file system operations, but also to design a structured, maintainable, and extensible system with clearly separated responsibilities.

The system simulates a hierarchical file system entirely in memory, without interacting with the actual operating system or physical storage.

## Features

- Create files and directories at different levels of the hierarchy.
- Navigate the file system using path-based traversal.
- Delete files and directories.
- Prevent duplicate item names within the same directory.
- Allow identical names across different directories.
- Validate file extensions and sizes.
- Update file sizes.
- Print the entire file system hierarchy recursively.
- Calculate the total size of individual directories.
- Calculate the total storage size of the file system.
- Handle invalid paths and prevent root directory deletion.

## Architecture and Class Design

The project consists of four main classes, each with a clearly defined responsibility.

### clsFileSystemItem

An abstract base class representing any item within the file system.

It contains shared properties:

- Name
- CreatedDate

This abstraction provides a common type for files and directories, enabling polymorphic storage and reducing code duplication.

### clsFile

Represents an individual file within the system.

Responsibilities:

- Managing file size.
- Managing file extensions.
- Validating file properties.
- Updating file size.

### clsDirectory

Represents a directory capable of containing both files and other directories.

Each directory maintains its own private collection:

```csharp
private readonly Dictionary<string, clsFileSystemItem> _Children;
```

Using a common base type allows files and directories to coexist within the same collection, creating a hierarchical tree structure.

The directory is responsible for managing its own children through controlled operations:

- Add
- Remove
- Find
- GetChildren

### clsFileSystemManager

Acts as the central management component of the file system.

Responsibilities:

- Managing the root directory.
- Resolving file system paths.
- Creating files and directories.
- Coordinating deletion operations.
- Printing the file system hierarchy.
- Calculating directory and total storage sizes.

The manager delegates internal collection operations to the directory itself instead of directly accessing its underlying storage.

## Class Structure

```mermaid
classDiagram
    clsFileSystemItem <|-- clsFile
    clsFileSystemItem <|-- clsDirectory
    clsDirectory "1" --> "0..*" clsFileSystemItem : contains
    clsFileSystemManager --> clsDirectory : manages root

    class clsFileSystemItem {
        <<abstract>>
        +Name
        +CreatedDate
    }

    class clsFile {
        +Size
        +Extension
        +UpdateSize()
    }

    class clsDirectory {
        -_Children
        +ChildrenCount
        ~Add()
        ~Remove()
        ~Find()
        ~GetChildren()
    }

    class clsFileSystemManager {
        -_Root
        +Root
        +CreateDirectory()
        +CreateFile()
        +DeleteItem()
        +Print()
        +CalculateDirectorySize()
        +CalculateTotalSize()
        -FindItem()
    }
```

## Design Decisions

### Dictionary-Based Storage

A Dictionary was selected instead of a List to provide efficient lookup, insertion, and deletion operations with an average time complexity of O(1) within an individual directory.

The item name is used as the key, while the corresponding file or directory object is stored as the value.

Since each directory maintains an independent Dictionary, item names must be unique only within their parent directory.

Identical names can therefore exist in different directories without conflicts, regardless of their depth within the tree.

### Encapsulation

The internal Dictionary is private and can only be accessed directly by the directory class itself.

The file system manager requests operations through the directory's exposed methods without depending on its internal storage implementation.

IEnumerable and yield return are used to provide controlled enumeration without exposing the underlying Dictionary.

### Separation of Concerns

Each class has a specific responsibility.

The manager coordinates file system operations, while directories manage their own internal collections and files manage their individual properties.

This approach reduces coupling and improves maintainability and extensibility.

### Composite Design Pattern

The architecture follows concepts similar to the Composite Design Pattern.

Files represent individual elements, while directories represent composite elements capable of containing other file system items.

Both share a common abstraction through clsFileSystemItem.

### Recursive Algorithms

Recursion is used to traverse the hierarchical structure for:

- Printing the complete file system.
- Calculating directory sizes.
- Calculating total storage usage.

Each recursive call processes its own subtree and returns the result to its parent.

## Example File System Structure

```text
C
├── Windows
│   ├── System32
│   │   ├── kernel32.dll
│   │   └── user32.dll
│   └── Logs
│       └── System.log
├── Program Files
└── Users
    └── Ahmed
        ├── Desktop
        │   └── Notes.txt
        ├── Documents
        │   ├── Resume.pdf
        │   └── Projects
        │       ├── DVLD
        │       │   ├── Program.cs
        │       │   └── Database.sql
        │       └── FileSystem
        │           ├── Program.cs
        │           └── README.md
        ├── Downloads
        │   └── VisualStudioSetup.exe
        └── Pictures
            └── Profile.jpg
```

## Usage Example

```csharp
clsFileSystemManager Manager =
    new clsFileSystemManager("C");

Manager.CreateDirectory("C", "Users");

Manager.CreateDirectory("C/Users", "Documents");

Manager.CreateFile(
    "C/Users/Documents",
    "Report",
    ".pdf",
    150_000);

Manager.Print();

Console.WriteLine(
    Manager.CalculateTotalSize());

Manager.DeleteItem(
    "C/Users/Documents/Report.pdf");
```

## Time Complexity

| Operation | Average Time Complexity |
|-----------|-------------------------|
| Find child within a directory | O(1) |
| Add child within a directory | O(1) amortized |
| Remove child from a directory | O(1) |
| Resolve a file system path | O(D) |
| Create file or directory | O(D) |
| Delete item by path | O(D) |
| Print the entire file system | O(N) |
| Calculate total storage size | O(N) |

Where:

- D represents the number of components in the path.
- N represents the number of items being traversed.

Dictionary operations are described under typical hashing assumptions, excluding the additional cost of processing string keys and paths.

## Project Structure

```text
File-System-Management/
├── FileSystemManagement.sln
├── FileSystemManagement/
│   ├── FileSystemManagement.csproj
│   └── Program.cs
├── متطلبات المشروع ونتائجه/
│   ├── متطلب المشروع.png
│   ├── اللقطة 1.png
│   ├── اللقطة 2.png
│   └── اللقطة 3.png
├── .gitignore
└── README.md
```

## Project Requirements

![Project Requirements](<متطلبات المشروع ونتائجه/متطلب المشروع.png>)

## Execution Results

### File System Hierarchy

![Execution Result 1](<متطلبات المشروع ونتائجه/اللقطة 1.png>)

### File System Operations

![Execution Result 2](<متطلبات المشروع ونتائجه/اللقطة 2.png>)

### Storage Summary

![Execution Result 3](<متطلبات المشروع ونتائجه/اللقطة 3.png>)

## Technologies and Concepts

- C#
- .NET
- Object-Oriented Programming
- Tree Data Structures
- Dictionary and Hash Tables
- Recursion
- Abstraction
- Inheritance
- Polymorphism
- Encapsulation
- Separation of Concerns
- Composite Pattern Concepts
- Pattern Matching
- IEnumerable and yield return

## Getting Started

### Clone the repository

```bash
git clone https://github.com/AhmedJamalAlsageer1/File-System-Management.git
```

### Navigate to the project

```bash
cd File-System-Management
```

### Run the application

```bash
dotnet run --project FileSystemManagement/FileSystemManagement.csproj
```

Alternatively, open the solution file using Visual Studio and run the project.

## Future Improvements

The current architecture provides a foundation for further development.

Potential improvements include:

- CurrentDirectory tracking.
- Relative and absolute path navigation.
- Parent directory references.
- Command-line interface with commands such as cd, mkdir, ls, rm, and pwd.
- File and directory permission management.
- Permission inheritance.
- Moving and copying files and directories.
- Renaming file system items.
- Advanced search and filtering.
- File system serialization and persistence.
- Improved path validation.
- Unit testing.

These features are proposed extensions and are not part of the current implementation.

## Author

**Ahmed Jamal Alsageer**

[GitHub Profile](https://github.com/AhmedJamalAlsageer1)

## Copyright

Copyright © 2026 Ahmed Jamal Alsageer.

All rights reserved.

This repository is published for educational and portfolio purposes.
No additional license for reuse, modification, or redistribution is granted.
