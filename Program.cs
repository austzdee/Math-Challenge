using System;
namespace MathChalleng {
     class Program 
       {
        static void Main(string[] args)
        {

            // simple Additional Maths 
            Console.WriteLine("Add two numbers that display the output in the console!");
            Console.WriteLine("Enter first number: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter second number: ");
            int num2 = int.Parse(Console.ReadLine());
            int sum = num1 + num2;
            Console.WriteLine("The sum is:" + sum);


            // simple Subtraction Maths
            Console.WriteLine("Subtract two numbers that display the output in the console!");
            Console.WriteLine("Enter first number: ");
            int num3 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter second number: ");
            int num4 = int.Parse(Console.ReadLine());
            int Total = num3 - num4;
            Console.WriteLine("The total is:" + Total);

            // simple Multiplication Maths
            Console.WriteLine("Multiply two numbers that display the output in the console!");
            Console.WriteLine("Enter first number: ");
            int num5 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter second number: ");
            int num6 = int.Parse(Console.ReadLine());
            int Product = num5 * num6;
            Console.WriteLine("The product is:" + Product);

            // simple Division Maths
            Console.WriteLine("Divide two numbers that display the output in the console!");
            Console.WriteLine("Enter first number: ");
                int num7 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter second number: ");
           int num8 = int.Parse(Console.ReadLine());
                int Quotient = num7 / num8;
            Console.WriteLine("The quotient is:" + Quotient);
            Console.WriteLine("Thank You! Press any key to exit.");
            Console.ReadLine();

        }
    }
}