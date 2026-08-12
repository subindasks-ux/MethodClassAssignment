using System;

namespace MethodClassAssignment
{
    // This class contains a method that takes two integers.
    class MathOperation
    {
        // This method takes two integer parameters.
        public void Calculate(int firstNumber, int secondNumber)
        {
            // Perform a math operation on the first integer.
            int result = firstNumber * 2;

            // Display the result.
            Console.WriteLine("Result of the math operation: " + result);

            // Display the second integer.
            Console.WriteLine("Second integer: " + secondNumber);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create an object of the MathOperation class.
            MathOperation mathObject = new MathOperation();

            // Call the method with two numbers.
            mathObject.Calculate(5, 10);

            // Call the method again using named parameters.
            mathObject.Calculate(firstNumber: 7, secondNumber: 20);

            Console.ReadLine();
        }
    }
}