using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Services;
using System.Text;
using System.Threading.Tasks;

namespace IdbExam
{
    
    internal class Program
    {
        static void Calculator()
        {
            Console.WriteLine("entr your first value : ");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("entr your second value : ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Select an operation (+, -, *, /): ");
            char operation = Convert.ToChar(Console.ReadLine());

            switch (operation)
            {
                case '+':
                    Console.WriteLine("Result: " + (num1 + num2));
                    break;
                case '-':
                    Console.WriteLine("Result: " + (num1 - num2));
                    break;
                case '*':
                    Console.WriteLine("Result: " + (num1 * num2));
                    break;
                case '/':
                    if (num2 != 0)
                    {
                        Console.WriteLine("Result: " + (num1 / num2));
                    }
                    else
                    {
                        Console.WriteLine("Error: Division by zero");
                    }
                    break;
                default:
                    Console.WriteLine("Invalid operation");
                    break;
            }

        }

        static void CalculatorExample()
        {
            Console.WriteLine("enter your 1st number");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter your 2nd number");
            int num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Select an operation (+, -, *, /): ");
            string operation = Console.ReadLine();

            if(operation == "+")
            {
               Console.WriteLine("sun of Result: " + (num1 + num2));
            }
            else if (operation == "-")
            {
                Console.WriteLine("sub of Result: " + (num1 - num2));
            }
            else if (operation == "*")
            {
                Console.WriteLine("mul of Result: " + (num1 * num2));
            }
            else if (operation == "/")
            {
                if (num2 != 0)
                {
                    Console.WriteLine("div of Result: " + (num1 / num2));
                }
                else
                {
                    Console.WriteLine("Error: Division by zero");
                }
            }
            else
            {
                Console.WriteLine("Invalid operation");
            }


        }
        static void IfElseExample()
        {
            // This is a static method example
            Console.WriteLine("This is a static method example.");
            Console.WriteLine("Enter Your Age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age < 18)
            {
                Console.WriteLine("You are underage");
            }
            else if (age >= 18 && age <= 60)
            {
                Console.WriteLine("You are an adult");
            }
            else
            {
                Console.WriteLine("You are a senior citizen");
            }
        }
        static void Main(string[] args)
        {
            CalculatorExample();
            Calculator();
            //a.All decision and iteration statements(if-else, switch, while, for, foreach, do)
            //if-else statement example

            Console.WriteLine("Enter Your Age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age < 18)
            {
                Console.WriteLine("You are underage");
            }
            else if (age >= 18 && age <= 60)
            {
                Console.WriteLine("You are an adult");
            }
            else
            {
                Console.WriteLine("You are a senior citizen");
            }

            //switch statement example
            Console.WriteLine("Enter a number between 1 and 7: ");
            int day = Convert.ToInt32(Console.ReadLine());

            switch (day)
            {
                case 1:
                    Console.WriteLine("Sunday");
                    break;
                case 2:
                    Console.WriteLine("Monday");
                    break;
                case 3:
                    Console.WriteLine("Tuesday");
                    break;
                case 4:
                    Console.WriteLine("Wednesday");
                    break;
                case 5:
                    Console.WriteLine("Thursday");
                    break;
                case 6:
                    Console.WriteLine("Friday");
                    break;
                case 7:
                    Console.WriteLine("Saturday");
                    break;
                default:
                    Console.WriteLine("Invalid input");
                    break;

            }

            //While loop example
            int i = 1;
            while (i <= 10)
            {
                Console.WriteLine(i);
                i++;
            }

            //For loop example
            for (int j = 1; j <= 5; j++)
            {
                Console.WriteLine("Iteration: " + j);
            }

            Console.WriteLine("Enter a number : ");
            int num = Convert.ToInt32(Console.ReadLine());
            for (int l = 1; l <= 10; l++)
            {
                Console.WriteLine(num + " x " + l + " = " + (num * l));
            }


            //do-while loop example
            int k = 1;
            do
            {
                Console.WriteLine("Do-While Iteration: " + k);
                k++;
            }
            while (k <= 5);

            int pin = 0;
            do
            {
                Console.WriteLine("Enter your pin code (0 to exit): ");
                pin = Convert.ToInt32(Console.ReadLine());

                if (pin == 0)
                {
                    Console.WriteLine("Exiting...");
                    break;
                }
                else if (pin == 1234)
                {
                    Console.WriteLine("Access Granted");
                    break;
                }
                else
                {
                    Console.WriteLine("Access Denied. Try Again.");
                }
            } while (true);


            Console.ReadLine();

            Console.WriteLine("Enter your first value : ");
            int value1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter your second value : ");
            int value2 = Convert.ToInt32(Console.ReadLine());

            try
            {
                Console.WriteLine("divide result " + value1 / value2);

            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
            }

            finally
            {
                Console.WriteLine("this is finally block and it will always execute");


            }
        }
    }
}
