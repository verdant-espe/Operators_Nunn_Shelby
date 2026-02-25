using System.Numerics;

namespace Operators_Nunn_Shelby
{
    internal class Program
    {
        static void Main(string[] args)
        {
        // Declares the names of both variables
            int num1;
            int num2;

            // Assigns num1 and num2 a number
            num1 = 45;
            num2 = 88;

            // Adds num1 and num2
            int numsAdd = num1 + num2;

            // Subtracts num1 and num2
            int numsSub = num1 - num2;

            // Multiplies num1 and num2
            int numsMult = num1 + num2;

            // Divides num1 and num2
            int numsDiv = num1 / num2;

            // Returns the remainder of num1 and num2
            int numsMod = num1 % num2;

            // Asks if the number is greater than 10
            bool isNum1Greater = num1 > num2;

            // Prints all of the variables out
            Console.WriteLine($"Number 1: {num1}");
            Console.WriteLine($"Number 2: {num2}");
            Console.WriteLine($"Addition: {numsAdd}");
            Console.WriteLine($"Subtraction: {numsSub}");
            Console.WriteLine($"Multiplication: {numsMult}");
            Console.WriteLine($"Division: {numsDiv}");
            Console.WriteLine($"Remainder: {numsMod}");
            Console.WriteLine($"Is num1 greater than num2? {isNum1Greater}");

        }
    }
}
