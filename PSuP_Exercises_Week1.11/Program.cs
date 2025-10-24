using System;
using System.Collections.Generic;


namespace PSuP_Exercises_Week1._11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digit to convert: ");


            //int num = int.Parse(Console.ReadLine());

            if (int.TryParse(Console.ReadLine(), out int num))
            {
                // if num is successfully parsed to int

                if (num < 0 || num > 9)
                {
                    Console.WriteLine("Error: enter a value between o and 9");
                    return; // stops the program
                }
                //if num is in valid range then next method converts int to word
                ConvertToWord(num);
            }
            else
            {
                Console.WriteLine("Error: please enter a valid number. ");
            }                            

        }



        static void ConvertToWord(int num)
        {
            Dictionary<int, string> DigitWords = new Dictionary<int, string>()
            {
                {0, "zero"},
                {1, "one"},
                {2, "two"},
                {3, "three"}, 
                {4, "four"},
                {5, "five"},
                {6, "six"},
                {7, "seven"},
                {8, "eight"},
                {9, "nine"}

            };

           //no need to check inside a method
            Console.WriteLine("Result: " + DigitWords[num]);
                       
        }
    }
}
