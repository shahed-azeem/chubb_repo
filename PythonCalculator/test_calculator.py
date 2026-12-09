import unittest
from decimal import Decimal

from calculator import calculate


class CalculateTests(unittest.TestCase):
    def test_basic_operations(self) -> None:
        cases = [
            (Decimal("12"), "+", Decimal("5"), Decimal("17")),
            (Decimal("12"), "-", Decimal("5"), Decimal("7")),
            (Decimal("1.5"), "*", Decimal("2"), Decimal("3.0")),
            (Decimal("9"), "/", Decimal("4"), Decimal("2.25")),
        ]

        for left, operator, right, expected in cases:
            with self.subTest(operator=operator):
                self.assertEqual(calculate(left, operator, right), expected)

    def test_division_by_zero(self) -> None:
        with self.assertRaisesRegex(ZeroDivisionError, "Cannot divide by zero"):
            calculate(Decimal("9"), "/", Decimal("0"))

    def test_unsupported_operator(self) -> None:
        with self.assertRaisesRegex(ValueError, "Unsupported operator"):
            calculate(Decimal("9"), "^", Decimal("2"))


if __name__ == "__main__":
    unittest.main()
