from decimal import Decimal, DecimalException, InvalidOperation


def calculate(left: Decimal, operator: str, right: Decimal) -> Decimal:
    if operator == "/" and right == 0:
        raise ZeroDivisionError("Cannot divide by zero.")

    try:
        if operator == "+":
            return left + right
        if operator == "-":
            return left - right
        if operator == "*":
            return left * right
        if operator == "/":
            return left / right
    except DecimalException as error:
        raise ArithmeticError("Result is outside the supported numeric range.") from error

    raise ValueError("Unsupported operator. Use +, -, *, or /.")


def main() -> None:
    print("Simple Calculator")
    print("Enter an expression such as 12 + 5. Use +, -, *, or /. Type q to quit.")

    while True:
        try:
            expression = input("> ")
        except EOFError:
            break

        if expression.strip().lower() == "q":
            break

        parts = expression.split()
        if len(parts) != 3:
            print("Enter two numbers and one operator, for example: 12 + 5")
            continue

        try:
            left = Decimal(parts[0])
            right = Decimal(parts[2])
            if not left.is_finite() or not right.is_finite():
                raise ValueError("Enter finite numbers.")
            result = calculate(left, parts[1], right)
        except InvalidOperation:
            print("Enter valid numbers.")
        except (ArithmeticError, ValueError) as error:
            print(error)
        else:
            print(result.normalize())


if __name__ == "__main__":
    main()
