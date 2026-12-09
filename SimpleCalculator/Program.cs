using System.Globalization;

Console.WriteLine("Simple Calculator");
Console.WriteLine("Enter an expression such as 12 + 5. Use +, -, *, or /. Type q to quit.");

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();

    if (input is null || input.Trim().Equals("q", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    var parts = input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length != 3 ||
        !decimal.TryParse(parts[0], NumberStyles.Number, CultureInfo.InvariantCulture, out var left) ||
        !decimal.TryParse(parts[2], NumberStyles.Number, CultureInfo.InvariantCulture, out var right))
    {
        Console.WriteLine("Enter two numbers and one operator, for example: 12 + 5");
        continue;
    }

    if (!TryCalculate(left, parts[1], right, out var result, out var error))
    {
        Console.WriteLine(error);
        continue;
    }

    Console.WriteLine(result.ToString("G", CultureInfo.InvariantCulture));
}

static bool TryCalculate(decimal left, string operation, decimal right, out decimal result, out string error)
{
    result = 0;
    error = string.Empty;

    if (operation == "/" && right == 0)
    {
        error = "Cannot divide by zero.";
        return false;
    }

    try
    {
        switch (operation)
        {
            case "+":
                result = left + right;
                break;
            case "-":
                result = left - right;
                break;
            case "*":
                result = left * right;
                break;
            case "/":
                result = left / right;
                break;
            default:
                error = "Unsupported operator. Use +, -, *, or /.";
                return false;
        }
    }
    catch (OverflowException)
    {
        error = "The result is outside the supported numeric range.";
        return false;
    }

    return true;
}
