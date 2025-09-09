using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    public enum ItemType
    {
        Novel,
        Magazine,
        TextBook
    }

    public abstract class LibraryItem
    {
        private readonly int id;
        private readonly string title;
        private readonly ItemType itemType;

        public int Id => id;
        public string Title => title;
        public ItemType Type => itemType;

        public LibraryItem(int id, string title, ItemType itemType)
        {
            this.id = id;
            this.title = title;
            this.itemType = itemType;
        }

        public abstract string GetDetails();
    }

    public class Novel : LibraryItem
    {
        private readonly string author;
        public string Author => author;

        public Novel(int id, string title, string author) 
            : base(id, title, ItemType.Novel)
        {
            this.author = author;
        }

        public override string GetDetails()
        {
            return $"Novel: {Title} by {Author}";
        }
    }

    public class Magazine : LibraryItem
    {
        private readonly int issueNumber;
        public int IssueNumber => issueNumber;

        public Magazine(int id, string title, int issueNumber) 
            : base(id, title, ItemType.Magazine)
        {
            this.issueNumber = issueNumber;
        }

        public override string GetDetails()
        {
            return $"Magazine: {Title}, Issue #{IssueNumber}";
        }
    }

    public class TextBook : LibraryItem
    {
        private readonly string publisher;
        public string Publisher => publisher;

        public TextBook(int id, string title, string publisher) 
            : base(id, title, ItemType.TextBook)
        {
            this.publisher = publisher;
        }

        public override string GetDetails()
        {
            return $"TextBook: {Title} published by {Publisher}";
        }
    }

    public class Member
    {
        private readonly string name;
        private readonly List<LibraryItem> borrowedItems;

        public string Name => name;
        public List<LibraryItem> BorrowedItems => borrowedItems;

        public Member(string name)
        {
            this.name = name;
            this.borrowedItems = new List<LibraryItem>();
        }

        public string BorrowItem(LibraryItem item)
        {
            if (borrowedItems.Count >= 3)
            {
                return "You cannot borrow more than 3 items.";
            }

            borrowedItems.Add(item);
            return $"{item.GetDetails()} has been added to {Name}'s borrowed items.";
        }

        public string ReturnItem(LibraryItem item)
        {
            if (borrowedItems.Contains(item))
            {
                borrowedItems.Remove(item);
                return $"{item.GetDetails()} has been successfully returned by {Name}.";
            }
            else
            {
                return $"{item.GetDetails()} was not in {Name}'s list of borrowed items.";
            }
        }

        public List<LibraryItem> GetBorrowedItems()
        {
            return borrowedItems;
        }
    }

    public class LibraryManager
    {
        private readonly List<LibraryItem> catalog;
        private readonly List<Member> members;

        public LibraryManager()
        {
            catalog = new List<LibraryItem>();
            members = new List<Member>();
        }

        public void AddItem(LibraryItem item)
        {
            catalog.Add(item);
        }

        public void RegisterMember(Member member)
        {
            members.Add(member);
        }

        public void ShowCatalog()
        {
            Console.WriteLine("=== Library Catalog ===");
            if (catalog.Count == 0)
            {
                Console.WriteLine("The catalog is empty.");
                return;
            }

            foreach (var item in catalog)
            {
                Console.WriteLine($"- {item.GetDetails()} (ID: {item.Id})");
            }
        }

        public LibraryItem? FindItemById(int id)
        {
            return catalog.Find(i => i.Id == id);
        }

        public Member? FindMemberByName(string name)
        {
            return members.Find(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            LibraryManager library = new LibraryManager();

            library.AddItem(new Novel(1, "Pride and Prejudice", "Jane Austen"));
            library.AddItem(new Magazine(2, "Time Magazine", 1024));
            library.AddItem(new TextBook(3, "Calculus", "Pearson Education"));
            library.AddItem(new Novel(4, "1984", "George Orwell"));
            library.AddItem(new Novel(5, "The Catcher in the Rye", "J.D. Salinger"));
            library.AddItem(new Magazine(6, "Scientific American", 789));

            Member alice = new Member("Alice");
            Member bob = new Member("Bob");

            library.RegisterMember(alice);
            library.RegisterMember(bob);

            library.ShowCatalog();
            Console.WriteLine();

            Console.WriteLine("=== Alice Borrowing Books ===");
            LibraryItem item1 = library.FindItemById(1);
            if (item1 != null) Console.WriteLine(alice.BorrowItem(item1));

            LibraryItem item2 = library.FindItemById(2);
            if (item2 != null) Console.WriteLine(alice.BorrowItem(item2));

            LibraryItem item3 = library.FindItemById(3);
            if (item3 != null) Console.WriteLine(alice.BorrowItem(item3));

            LibraryItem item4 = library.FindItemById(4);
            if (item4 != null) Console.WriteLine(alice.BorrowItem(item4));

            Console.WriteLine();

            Console.WriteLine("=== Alice's Borrowed Books ===");
            foreach (var book in alice.GetBorrowedItems())
            {
                Console.WriteLine($"- {book.GetDetails()}");
            }

            Console.WriteLine();

            Console.WriteLine("=== Alice Returning a Book ===");
            if (item1 != null) Console.WriteLine(alice.ReturnItem(item1));

            Console.WriteLine();

            Console.WriteLine("=== Alice Borrowing Another Book ===");
            if (item4 != null) Console.WriteLine(alice.BorrowItem(item4));

            Console.WriteLine();

            Console.WriteLine("=== Bob Borrowing a Book ===");
            LibraryItem item5 = library.FindItemById(5);
            if (item5 != null) Console.WriteLine(bob.BorrowItem(item5));

            Console.WriteLine();
            Console.WriteLine("=== Finding Members ===");
            Member foundMember = library.FindMemberByName("Alice");
            if (foundMember != null)
            {
                Console.WriteLine($"Found member: {foundMember.Name}");
            }
        }
    }
}