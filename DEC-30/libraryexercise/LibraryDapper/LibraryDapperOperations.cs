using Dapper;
using LibraryDapper.Models;
using Microsoft.Data.SqlClient;

namespace LibraryDapper;

public class LibraryDapperOperations
{
    private readonly string _connectionString;

    public LibraryDapperOperations(string connectionString)
    {
        _connectionString = connectionString;
    }

    // Exercise 1: Object mapping using Query<Book>()
    public void DisplayAllBooks()
    {
        const string sql = "SELECT Id, Title, Category, AvailableCopies FROM Books;";

        using SqlConnection connection = new SqlConnection(_connectionString);
        IEnumerable<Book> books = connection.Query<Book>(sql);

        Console.WriteLine("\n--- All Books (Dapper Sync) ---");
        foreach (var b in books)
        {
            Console.WriteLine($"[{b.Id}] {b.Title} | {b.Category} | Copies: {b.AvailableCopies}");
        }
    }

    // Exercise 2: Read by ID with null check
    public void DisplayBookById(int id)
    {
        const string sql = "SELECT Id, Title, Category, AvailableCopies FROM Books WHERE Id = @Id;";

        using SqlConnection connection = new SqlConnection(_connectionString);
        Book? book = connection.QueryFirstOrDefault<Book>(sql, new { Id = id });

        if (book is null)
            Console.WriteLine($"Book with ID {id} does not exist.");
        else
            Console.WriteLine($"Found: [{book.Id}] {book.Title} | {book.Category} | Copies: {book.AvailableCopies}");
    }

    // Exercise 3a: Insert 'Computer Networks' and return new ID
    public int InsertBook(string title, string category, int availableCopies)
    {
        const string sql = """
            INSERT INTO Books (Title, Category, AvailableCopies)
            OUTPUT INSERTED.Id
            VALUES (@Title, @Category, @AvailableCopies);
            """;

        using SqlConnection connection = new SqlConnection(_connectionString);
        int newId = connection.ExecuteScalar<int>(sql, new
        {
            Title = title,
            Category = category,
            AvailableCopies = availableCopies
        });

        Console.WriteLine($"Inserted '{title}' with ID = {newId}");
        return newId;
    }

    // Exercise 3b: Update copies using Execute()
    public void UpdateBookCopies(int id, int newCopies)
    {
        const string sql = "UPDATE Books SET AvailableCopies = @Copies WHERE Id = @Id;";

        using SqlConnection connection = new SqlConnection(_connectionString);
        int rowsAffected = connection.Execute(sql, new { Copies = newCopies, Id = id });
        Console.WriteLine($"Updated Book ID {id} to {newCopies} copies. Rows affected: {rowsAffected}");
    }

    // Exercise 4: Delete by ID using Execute()
    public void DeleteBook(int id)
    {
        const string sql = "DELETE FROM Books WHERE Id = @Id;";

        using SqlConnection connection = new SqlConnection(_connectionString);
        int rowsAffected = connection.Execute(sql, new { Id = id });
        Console.WriteLine($"Deleted Book ID {id}. Rows affected: {rowsAffected}");
    }

    // Exercise 5: Asynchronous operations (OpenAsync, QueryAsync, ExecuteAsync)
    public async Task RunAsyncExerciseAsync()
    {
        using SqlConnection connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        // Add 'Nature Guide' asynchronously
        const string insertSql = """
            INSERT INTO Books (Title, Category, AvailableCopies)
            VALUES (@Title, @Category, @AvailableCopies);
            """;
        int added = await connection.ExecuteAsync(insertSql, new
        {
            Title = "Nature Guide",
            Category = "Science",
            AvailableCopies = 3
        });
        Console.WriteLine($"\n[Async] Inserted 'Nature Guide'. Rows affected: {added}");

        // Display all books asynchronously
        const string selectSql = "SELECT Id, Title, Category, AvailableCopies FROM Books;";
        IEnumerable<Book> books = await connection.QueryAsync<Book>(selectSql);

        Console.WriteLine("\n--- All Books (Dapper Async) ---");
        foreach (var b in books)
        {
            Console.WriteLine($"[{b.Id}] {b.Title} | {b.Category} | Copies: {b.AvailableCopies}");
        }
    }
}