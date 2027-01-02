using LibraryADO;

const string connectionString =
    "Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

var ops = new LibraryAdoOperations(connectionString);

// Ex 1: Test connection
ops.TestConnection();

// Ex 2: Read all books
ops.DisplayAllBooks();

// Ex 3: Filter by category
Console.Write("\nEnter a category to filter (e.g., Fiction, Technology): ");
string? category = Console.ReadLine();
ops.FilterByCategory(category ?? "");

// Ex 4: Insert 'Data Structures'
Console.WriteLine("\n--- Insert Exercise ---");
int newBookId = ops.InsertBook("Data Structures", "Technology", 5);

// Ex 5: Update to 7 copies, then delete that exact book
Console.WriteLine("\n--- Update & Delete Exercise ---");
ops.UpdateBookCopies(newBookId, 7);
ops.DeleteBook(newBookId);

// Ex 6: Scalar COUNT(*)
Console.WriteLine("\n--- Scalar Count Exercise ---");
ops.DisplayTotalBookCount();

// Ex 7: Transaction (First succeeds, Second fails on duplicate LoanCode 'L003' and rolls back)
Console.WriteLine("\n--- Transaction Exercise (Attempt 1: Should Commit) ---");
ops.BorrowBook(1, "L003", "Anil");

Console.WriteLine("\n--- Transaction Exercise (Attempt 2: Should Fail & Roll Back) ---");
ops.BorrowBook(1, "L003", "Anil");

// Verify stock of Book ID 1 only decreased by 1 (not 2)
ops.DisplayAllBooks();