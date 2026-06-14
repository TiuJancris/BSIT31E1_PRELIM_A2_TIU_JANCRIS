using System;

class Program
{
    static void Main()
    {
        while(true)
        {
            Console.Write("Enter a number (or 'exit' to quit): ");
            string input = Console.ReadLine();
            if (input.ToLower() == "exit")
            { 
                Console.WriteLine("Goodbye!");
                break;
            }

            double a = Convert.ToDouble(input);
            Console.Write("operation? (+, -, *, /): ");
            string op = Console.ReadLine();

            Console.Write("Enter another number: ");
            string input2 = Console.ReadLine();
            double b = Convert.ToDouble(input2);

            if (op == "+")
            {
                Console.WriteLine($"Result: {a + b}");
            }
            else if (op == "-")
            {
                Console.WriteLine($"Result: {a - b}");
            }
            else if (op == "*")
            {
                Console.WriteLine($"Result: {a * b}");
            }
            else if (op == "/")
            {
                if (b != 0)
                {
                    Console.WriteLine($"Result: {a / b}");
                }
                else
                {
                    Console.WriteLine("Cannot divide by zero.");
                }
            }
            else
            {
                Console.WriteLine("Invalid operation.");
            }
        }
    }
}
