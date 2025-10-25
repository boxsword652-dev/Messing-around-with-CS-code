using System;
using System.Net.Security;

namespace Calauator
{
    internal class Program
    {
        static char readKey;
        static decimal answer;
        static void Main(string[] arg)
        {
            string[] input = new string[2];
            decimal[] decimalInput = new decimal[2];
            bool foreverLoop = true;
             Console.WriteLine
            (
                "Hello! Welcome to my C# Calauator!\n" +
                "Press any Key to continue!"
            );
            Console.ReadKey(true);

            while(foreverLoop)
            {
                bool input00Loop = true;
                while (input00Loop)
                {
                    Console.WriteLine("Please enter a number!");

                    input[0] = Console.ReadLine() ?? string.Empty;
                    bool isInputANum00 = decimal.TryParse(input[0], out decimalInput[0]);
                    if (isInputANum00)
                    {
                        input00Loop = false;
                    }
                    else
                    {
                        Console.WriteLine("Error: You have not enter a number. please try again");
                        Console.ReadKey(true);
                        Console.WriteLine("________________________________________________________");
                    }
                }
                bool input01Loop = true;
                while (input01Loop)
                {
                    Console.WriteLine("________________________________________________________");
                    Console.WriteLine("Great! Now please enter the second input");
                    input[1] = Console.ReadLine() ?? string.Empty;
                    bool isInputANum01 = decimal.TryParse(input[1], out decimalInput[1]);
                    if (isInputANum01)
                    {
                        input01Loop = false;
                    }
                    else
                    {
                        Console.WriteLine("Error: You have not enter a number. please try again");
                        Console.ReadKey(true);
                        Console.WriteLine("________________________________________________________");
                    }
                }
                bool pickingOperator = true;
                while (pickingOperator)
                {
                    Console.WriteLine("________________________________________________________");
                    Console.WriteLine("Please Choose Which operator you want");
                    Console.WriteLine("Plus(press 1)\nsubtract(press 2)\nmutiply(press 3)\ndivide(press 4)");
                    readKey = Console.ReadKey(true).KeyChar;
                    if (readKey == '1' || readKey == '2' || readKey == '3' || readKey == '4')
                    {
                        answer = Calauate(decimalInput[0], decimalInput[1]);
                        pickingOperator = false;
                    }
                    else
                    {
                        Console.WriteLine("Error: Invalid key, Detected. Please enter the correct input.");
                        Console.WriteLine("________________________________________________________");
                    }
                }
                Console.WriteLine("Then the Answer is: " + answer);
                Console.WriteLine("Click anyKey to try again Or press [E] to exit");
                char finalKey = Console.ReadKey(true).KeyChar;
                char.ToLower(finalKey);
                Console.WriteLine("________________________________________________________");
                if (finalKey == 'e')
                {
                    foreverLoop = false;
                }
            }
        }
        static decimal Calauate(decimal num1, decimal num2)
        {
            decimal calauteAnswer = 0;
            switch (readKey)
            {
                case '1':
                    calauteAnswer = num1 + num2;
                    break;
                case '2':
                    calauteAnswer = num1 - num2;
                    break;
                case '3':
                    calauteAnswer = num1 * num2;
                    break;
                case '4':
                    calauteAnswer = num1 / num2;
                    break;
            }

            return calauteAnswer;
        }
    }
}