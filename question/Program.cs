
namespace BasicCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== BASIC CALCULATOR ===");
                Console.WriteLine("1. Addition");
                Console.WriteLine("2. Subtraction");
                Console.WriteLine("3. Multiplication");
                Console.WriteLine("4. Division");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option: ");

                int choice;

                // Validate menu input
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input! Please enter a number.");
                    continue;
                }

                if (choice == 5)
                {
                    Console.WriteLine("Exiting calculator...");
                    break;
                }

                // Get numbers from user
                double num1 = GetNumber("Enter first number: ");
                double num2 = GetNumber("Enter second number: ");

                double result = 0;

                switch (choice)
                {
                    case 1:
                        result = Add(num1, num2);
                        Console.WriteLine($"Result: {result}");
                        break;

                    case 2:
                        result = Subtract(num1, num2);
                        Console.WriteLine($"Result: {result}");
                        break;

                    case 3:
                        result = Multiply(num1, num2);
                        Console.WriteLine($"Result: {result}");
                        break;

                    case 4:
                        if (num2 == 0)
                        {
                            Console.WriteLine("Error: Cannot divide by zero!");
                        }
                        else
                        {
                            result = Divide(num1, num2);
                            Console.WriteLine($"Result: {result}");
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }

        // Method to get valid number input
        static double GetNumber(string message)
        {
            double number;
            Console.Write(message);

            while (!double.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Invalid input! Enter a valid number: ");
            }

            return number;
        }

        // Arithmetic Methods
        static double Add(double a, double b)
        {
            return a + b;
        }

        static double Subtract(double a, double b)
        {
            return a - b;
        }

        static double Multiply(double a, double b)
        {
            return a * b;
        }

        static double Divide(double a, double b)
        {
            return a / b;
        }
    }
}
