class Library
{
    private int availableBooks=50;

    public int AvailableBooks
    {
        get
        {
            return availableBooks;
        }
    }

    public void AddBooks(int quantity)
    {
        if (quantity > 0)
        {
            availableBooks+=quantity;
        }
        else
        {
            Console.WriteLine("Invalid Quantity");
        }
    }

    public void BorrowBooks(int quantity)
    {
        if (quantity <= availableBooks)
        {
            availableBooks-=quantity;
        }
        else
        {
            Console.WriteLine("Exceeded the available books.");
        }
    }
}