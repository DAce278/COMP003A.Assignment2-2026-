namespace COMP003A.Assignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter first name: ");
            string firstName = Console.ReadLine();

            Console.Write("Enter last name: ");
            string lastName = Console.ReadLine();

            Console.Write("Enter number 1: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.Write("Enter number 2: ");
            double num2 = double.Parse(Console.ReadLine());


            Console.WriteLine("\n\nName Formats\n--------------------");

            Console.WriteLine("Using concatenation: " + lastName + ", " + firstName);
            Console.WriteLine($"Using interpolation: {lastName}, {firstName}");


            Console.WriteLine("\n\nResults\n------------");

            Console.WriteLine($"Sum: {num1 + num2}");
            Console.WriteLine($"Average: {(num1 + num2) / 2}");
            Console.WriteLine($"Difference: {num1 - num2}");
            Console.WriteLine($"Product: {num1 * num2}");
            Console.WriteLine($"Quotient: {num1 / num2}");


            Console.WriteLine("\n\n Comparisons\n----------------");

            Console.WriteLine($"{num1} > {num2}: {num1 > num2}");
            Console.WriteLine($"{num1} < {num2}: {num1 < num2}");
            Console.WriteLine($"{num1} = {num2}: {num1 == num2}");


        }
    }
}
