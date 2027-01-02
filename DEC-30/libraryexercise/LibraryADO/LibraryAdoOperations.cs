using Microsoft.Data.SqlClient;

namespace LibraryADO;

public class LibraryAdoOperations
{
    private readonly string _connectionString;

    public LibraryAdoOperations(string connectionString)
    {
        _connectionString = connectionString;
    }

    //1: Connection using a 'using' block
    public void TestConnection()
    {
        using SqlConnection connection = new SqlConnection(_connectionString);
        connection.Open();
        Console.WriteLine($"Connected! Server: {connection.DataSource}, DB: {connection.Database}, State: {connection.State}");
    } 

    //2: Read all books using SqlDataReader
    public void DisplayAllBooks()
    {
        const string sql = "SELECT Id, Title, Category, AvailableCopies FROM Books;";

        using SqlConnection connection = new SqlConnection(_connectionString);
        using SqlCommand command = new SqlCommand(sql, connection);

        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();

        Console.WriteLine("\n--- All Books (ADO.NET) ---");
        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string title = reader.GetString(1);
            string category = reader.GetString(2);
            int copies = reader.GetInt32(3);

            Console.WriteLine($"[{id}] {title} | {category} | Copies: {copies}");
        }
    }

    //3: Filter by category with parameterized query
    public void FilterByCategory(string category)
    {
        const string sql = "SELECT Id, Title, Category, AvailableCopies FROM Books WHERE Category = @Category;";

        using SqlConnection connection = new SqlConnection(_connectionString);
        using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Category", category);

        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();

        Console.WriteLine($"\n--- Books in Category: '{category}' ---");
        bool found = false;
        while (reader.Read())
        {
            found = true;
            Console.WriteLine($"[{reader["Id"]}] {reader["Title"]} | Copies: {reader["AvailableCopies"]}");
        }

        if (!found)
            Console.WriteLine("No matching books found.");
    }

    //4: Insert and return the newly generated ID
    public int InsertBook(string title, string category, int availableCopies)
    {
        const string sql = """
            INSERT INTO Books (Title, Category, AvailableCopies)
            OUTPUT INSERTED.Id
            VALUES (@Title, @Category, @AvailableCopies);
            """;

        using SqlConnection connection = new SqlConnection(_connectionString);
        using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Title", title);
        command.Parameters.AddWithValue("@Category", category);
        command.Parameters.AddWithValue("@AvailableCopies", availableCopies);

        connection.Open();
        int newId = (int)command.ExecuteScalar();
        Console.WriteLine($"Inserted '{title}' with new ID = {newId}");
        return newId;
    }

    // 5a: Update copies and display affected rows
    public void UpdateBookCopies(int bookId, int newCopies)
    {
        const string sql = "UPDATE Books SET AvailableCopies = @Copies WHERE Id = @Id;";

        using SqlConnection connection = new SqlConnection(_connectionString);
        using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Copies", newCopies);
        command.Parameters.AddWithValue("@Id", bookId);

        connection.Open();
        int rowsAffected = command.ExecuteNonQuery();
        Console.WriteLine($"Update completed. Rows affected: {rowsAffected}");
    }

    // 5b: Delete book by ID and display affected rows
    public void DeleteBook(int bookId)
    {
        const string sql = "DELETE FROM Books WHERE Id = @Id;";

        using SqlConnection connection = new SqlConnection(_connectionString);
        using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", bookId);

        connection.Open();
        int rowsAffected = command.ExecuteNonQuery();
        Console.WriteLine($"Delete completed. Rows affected: {rowsAffected}");
    }

    //6: Scalar COUNT(*)
    public void DisplayTotalBookCount()
    {
        const string sql = "SELECT COUNT(*) FROM Books;";

        using SqlConnection connection = new SqlConnection(_connectionString);
        using SqlCommand command = new SqlCommand(sql, connection);

        connection.Open();
        int totalBooks = (int)command.ExecuteScalar();
        Console.WriteLine($"Total number of books: {totalBooks}");
    }

    // Exercise 7: Transaction (Borrow Book + Rollback on PK error)
    public void BorrowBook(int bookId, string loanCode, string borrower)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);
        connection.Open();

        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            const string checkSql = "SELECT AvailableCopies FROM Books WHERE Id = @BookId;";
            using SqlCommand checkCmd = new SqlCommand(checkSql, connection, transaction);
            checkCmd.Parameters.AddWithValue("@BookId", bookId);

            object? result = checkCmd.ExecuteScalar();
            if (result == null)
            {
                Console.WriteLine($"Book ID {bookId} does not exist. Rolling back.");
                transaction.Rollback();
                return;
            }

            int copies = (int)result;
            if (copies <= 0)
            {
                Console.WriteLine("No copies available to borrow. Rolling back.");
                transaction.Rollback();
                return;
            }

           
            const string updateSql = "UPDATE Books SET AvailableCopies = AvailableCopies - 1 WHERE Id = @BookId;";
            using SqlCommand updateCmd = new SqlCommand(updateSql, connection, transaction);
            updateCmd.Parameters.AddWithValue("@BookId", bookId);
            updateCmd.ExecuteNonQuery();

            const string insertLoanSql = """
                INSERT INTO BookLoans (LoanCode, BookId, Borrower)
                VALUES (@LoanCode, @BookId, @Borrower);
                """;
            using SqlCommand loanCmd = new SqlCommand(insertLoanSql, connection, transaction);
            loanCmd.Parameters.AddWithValue("@LoanCode", loanCode);
            loanCmd.Parameters.AddWithValue("@BookId", bookId);
            loanCmd.Parameters.AddWithValue("@Borrower", borrower);
            loanCmd.ExecuteNonQuery();

            transaction.Commit();
            Console.WriteLine($"SUCCESS: '{borrower}' borrowed Book ID {bookId} (LoanCode: {loanCode}). Transaction committed.");
        }
        catch (SqlException ex)
        {
            transaction.Rollback();
            Console.WriteLine($"FAILED (SQL Error {ex.Number}): {ex.Message}");
            Console.WriteLine("Transaction rolled back! Book stock remains unchanged.");
        }
    }
}