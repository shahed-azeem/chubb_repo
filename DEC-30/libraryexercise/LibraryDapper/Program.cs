using LibraryDapper;

const string connectionString =
    "Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

var ops = new LibraryDapperOperations(connectionString);

// Ex 1: Object mapping
ops.DisplayAllBooks();

// Ex 2: Read by ID
Console.Write("\nEnter a Book ID to look up: ");
if (int.TryParse(Console.ReadLine(), out int id))
    ops.DisplayBookById(id);

// Ex 3: Insert 'Computer Networks' (4 copies), then update to 9
Console.WriteLine("\n--- Insert & Update Exercise ---");
int newBookId = ops.InsertBook("Computer Networks", "Technology", 4);
ops.UpdateBookCopies(newBookId, 9);

// Ex 4: Delete the newly added book
Console.WriteLine("\n--- Delete Exercise ---");
ops.DeleteBook(newBookId);

// Ex 5: Async display + add 'Nature Guide'
Console.WriteLine("\n--- Async Exercise ---");
await ops.RunAsyncExerciseAsync();