using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Text;
using System.Threading;

public class Program
{

    public abstract class clsFileSystemItem
    {
        public string Name { get; }

        public DateTime CreatedDate { get; }

        protected clsFileSystemItem(string Name)
        {
            this.Name = Name;

            CreatedDate = DateTime.Now;
        }
    }

    public class clsFile : clsFileSystemItem
    {
        public long Size { get; private set; }

        public string Extension { get; }

        public clsFile(string Name, string Extension, long Size)
            : base(Name + Extension)
        {
            if (Size < 0)
                throw new ArgumentOutOfRangeException(nameof(Size));

            if (string.IsNullOrWhiteSpace(Extension) ||
                !Extension.StartsWith(".") ||
                Extension.Length == 1)
            {
                throw new ArgumentException("Invalid file extension.");
            }

            this.Extension = Extension;
            this.Size = Size;
        }

        public bool UpdateSize(long NewSize)
        {
            if (NewSize < 0)
                return false;

            Size = NewSize;

            return true;
        }
    }

    public class clsDirectory : clsFileSystemItem
    {
        private readonly Dictionary<string, clsFileSystemItem> _Children;

        public int ChildrenCount => _Children.Count;

        public clsDirectory(string Name) : base(Name)
        {
            _Children = new Dictionary<string, clsFileSystemItem>();
        }

        internal clsFileSystemItem? Find(string Name)
        {
            if (_Children.TryGetValue(Name, out var Item))
                return Item;

            return null;
        }

        internal bool Remove(string Name)
        {
            return _Children.Remove(Name);
        }

        internal bool Add(clsFileSystemItem Item)
        {
            if (Item == null || ReferenceEquals(this, Item))
                return false;

            return _Children.TryAdd(Item.Name, Item);
        }

        internal IEnumerable<clsFileSystemItem> GetChildren()
        {
            foreach (clsFileSystemItem Item in _Children.Values)
            {
                yield return Item;
            }
        }
    }

    public class clsFileSystemManager
    {
        private readonly clsDirectory _Root;

        public clsFileSystemManager(string RootName)
        {
            _Root = new clsDirectory(RootName);
        }

        public clsDirectory Root => _Root;

        public bool CreateDirectory(string ParentPath, string Name)
        {
            if (FindItem(ParentPath) is not clsDirectory Parent)
                return false;

            clsDirectory NewDirectory = new clsDirectory(Name);

            return Parent.Add(NewDirectory);
        }

        public bool CreateFile(string ParentPath, string Name,
                               string Extension, long Size)
        {
            if (FindItem(ParentPath) is not clsDirectory Parent)
                return false;

            clsFile NewFile = new clsFile(Name, Extension, Size);

            return Parent.Add(NewFile);
        }

        public bool DeleteItem(string Path)
        {
            if (string.IsNullOrWhiteSpace(Path))
                return false;

            int LastIndex = Path.LastIndexOf('/');

            if (LastIndex == -1)
                return false;

            string ParentPath = Path.Substring(0, LastIndex);

            string ItemName = Path.Substring(LastIndex + 1);

            if (FindItem(ParentPath) is not clsDirectory Parent)
                return false;

            return Parent.Remove(ItemName);
        }

        private clsFileSystemItem? FindItem(string Path)
        {
            if (string.IsNullOrWhiteSpace(Path))
                return null;

            string[] Parts = Path.Split('/');

            if (Parts[0] != _Root.Name)
                return null;

            clsFileSystemItem CurrentItem = _Root;

            for (int i = 1; i < Parts.Length; i++)
            {
                if (CurrentItem is not clsDirectory CurrentDirectory)
                    return null;

                clsFileSystemItem? NextItem =
                    CurrentDirectory.Find(Parts[i]);

                if (NextItem == null)
                    return null;

                CurrentItem = NextItem;
            }

            return CurrentItem;
        }

        private void _Print(clsFileSystemItem Item, int Level)
        {
            string Indent = new string(' ', Level * 4);

            if (Item is clsDirectory Directory)
            {
                Console.WriteLine($"{Indent}Directory: {Directory.Name}");

                foreach (clsFileSystemItem Child in Directory.GetChildren())
                {
                    _Print(Child, Level + 1);
                }
            }
            else if (Item is clsFile File)
            {
                Console.WriteLine($"{Indent}File: {File.Name}");
            }
        }

        public void Print()
        {
            Console.WriteLine("File System:");

            _Print(_Root, 0);
        }

        public long CalculateDirectorySize(clsDirectory Directory)
        {
            long TotalSize = 0;

            foreach (clsFileSystemItem Item in Directory.GetChildren())
            {
                if (Item is clsFile File)
                {
                    TotalSize += File.Size;
                }
                else if (Item is clsDirectory SubDirectory)
                {
                    TotalSize += CalculateDirectorySize(SubDirectory);
                }
            }

            return TotalSize;
        }

        public long CalculateTotalSize()
        {
            return CalculateDirectorySize(_Root);
        }
    }

    static void Main(string[] args)
    {
        clsFileSystemManager Manager = new clsFileSystemManager("C");

        // ==========================================
        // 1. Create System Directories
        // ==========================================

        Manager.CreateDirectory("C", "Windows");
        Manager.CreateDirectory("C", "Program Files");
        Manager.CreateDirectory("C", "Users");

        Manager.CreateDirectory("C/Windows", "System32");
        Manager.CreateDirectory("C/Windows", "Logs");

        // ==========================================
        // 2. Create User Directories
        // ==========================================

        Manager.CreateDirectory("C/Users", "Ahmed");

        Manager.CreateDirectory("C/Users/Ahmed", "Desktop");
        Manager.CreateDirectory("C/Users/Ahmed", "Documents");
        Manager.CreateDirectory("C/Users/Ahmed", "Downloads");
        Manager.CreateDirectory("C/Users/Ahmed", "Pictures");

        Manager.CreateDirectory(
            "C/Users/Ahmed/Documents", "Projects");

        Manager.CreateDirectory(
            "C/Users/Ahmed/Documents/Projects", "DVLD");

        Manager.CreateDirectory(
            "C/Users/Ahmed/Documents/Projects", "FileSystem");

        // ==========================================
        // 3. Create System Files
        // ==========================================

        Manager.CreateFile(
            "C/Windows/System32",
            "kernel32", ".dll", 750_000);

        Manager.CreateFile(
            "C/Windows/System32",
            "user32", ".dll", 450_000);

        Manager.CreateFile(
            "C/Windows/Logs",
            "System", ".log", 25_000);

        // ==========================================
        // 4. Create User Files
        // ==========================================

        Manager.CreateFile(
            "C/Users/Ahmed/Desktop",
            "Notes", ".txt", 2_500);

        Manager.CreateFile(
            "C/Users/Ahmed/Documents",
            "Resume", ".pdf", 150_000);

        Manager.CreateFile(
            "C/Users/Ahmed/Downloads",
            "VisualStudioSetup", ".exe", 5_000_000);

        Manager.CreateFile(
            "C/Users/Ahmed/Pictures",
            "Profile", ".jpg", 350_000);

        Manager.CreateFile(
            "C/Users/Ahmed/Documents/Projects/DVLD",
            "Program", ".cs", 12_000);

        Manager.CreateFile(
            "C/Users/Ahmed/Documents/Projects/DVLD",
            "Database", ".sql", 45_000);

        Manager.CreateFile(
            "C/Users/Ahmed/Documents/Projects/FileSystem",
            "Program", ".cs", 8_000);

        Manager.CreateFile(
            "C/Users/Ahmed/Documents/Projects/FileSystem",
            "README", ".md", 3_000);

        // ==========================================
        // 5. Print Initial File System
        // ==========================================

        Console.WriteLine("====================================");
        Console.WriteLine("       FILE SYSTEM MANAGEMENT");
        Console.WriteLine("====================================\n");

        Manager.Print();

        long InitialSize = Manager.CalculateTotalSize();

        Console.WriteLine($"\nTotal Size: {InitialSize:N0} Bytes");

        Console.WriteLine(
            $"Total Size: {InitialSize / (1024.0 * 1024):F2} MB");

        // ==========================================
        // 6. Test Duplicate Names
        // ==========================================

        Console.WriteLine("\n--- Testing Duplicate Names ---");

        bool DuplicateFile = Manager.CreateFile(
            "C/Users/Ahmed/Desktop",
            "Notes", ".txt", 5_000);

        Console.WriteLine(
            $"Create duplicate file: {DuplicateFile}");

        bool DuplicateDirectory = Manager.CreateDirectory(
            "C/Users/Ahmed", "Documents");

        Console.WriteLine(
            $"Create duplicate directory: {DuplicateDirectory}");

        // Same file name inside a different directory.

        bool SameNameDifferentDirectory = Manager.CreateFile(
            "C/Users/Ahmed/Documents",
            "Notes", ".txt", 4_000);

        Console.WriteLine(
            $"Same name in another directory: " +
            $"{SameNameDifferentDirectory}");

        // ==========================================
        // 7. Test Invalid Paths
        // ==========================================

        Console.WriteLine("\n--- Testing Invalid Paths ---");

        bool InvalidDirectory = Manager.CreateDirectory(
            "C/UnknownDirectory", "Test");

        Console.WriteLine(
            $"Create directory in invalid path: {InvalidDirectory}");

        bool InvalidFile = Manager.CreateFile(
            "C/Users/UnknownUser",
            "Test", ".txt", 100);

        Console.WriteLine(
            $"Create file in invalid path: {InvalidFile}");

        // Attempt to create a file inside another file.

        bool FileAsParent = Manager.CreateFile(
            "C/Users/Ahmed/Desktop/Notes.txt",
            "Test", ".txt", 100);

        Console.WriteLine(
            $"Create file inside another file: {FileAsParent}");

        // ==========================================
        // 8. Delete Files and Directories
        // ==========================================

        Console.WriteLine("\n--- Deleting Items ---");

        bool FileDeleted = Manager.DeleteItem(
            "C/Users/Ahmed/Downloads/VisualStudioSetup.exe");

        Console.WriteLine(
            $"Delete setup file: {FileDeleted}");

        bool DirectoryDeleted = Manager.DeleteItem(
            "C/Windows/Logs");

        Console.WriteLine(
            $"Delete Logs directory: {DirectoryDeleted}");

        bool MissingFileDeleted = Manager.DeleteItem(
            "C/Users/Ahmed/Desktop/Unknown.txt");

        Console.WriteLine(
            $"Delete non-existing file: {MissingFileDeleted}");

        bool RootDeleted = Manager.DeleteItem("C");

        Console.WriteLine(
            $"Delete root directory: {RootDeleted}");

        // ==========================================
        // 9. Print Final File System
        // ==========================================

        Console.WriteLine("\n--- Updated File System ---\n");

        Manager.Print();

        long FinalSize = Manager.CalculateTotalSize();

        Console.WriteLine("\n====================================");
        Console.WriteLine("          STORAGE SUMMARY");
        Console.WriteLine("====================================");

        Console.WriteLine(
            $"Initial Size : {InitialSize:N0} Bytes");

        Console.WriteLine(
            $"Final Size   : {FinalSize:N0} Bytes");

        Console.WriteLine(
            $"Net Reduction: {InitialSize - FinalSize:N0} Bytes");

        Console.WriteLine(
            $"Final Size   : {FinalSize / (1024.0 * 1024):F2} MB");

        Console.WriteLine("\nPress any key to exit...");

        Console.ReadKey();
    }
}