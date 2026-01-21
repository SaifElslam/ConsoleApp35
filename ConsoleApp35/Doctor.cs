using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp35
{
    internal class Doctor 
    {

        public Qusetion CreateQuestion()
        {
            Console.WriteLine("Choose Question Type:");
            Console.WriteLine("1. True / False");
            Console.WriteLine("2. Choose One");
            Console.WriteLine("3. Multiple Choice");

            int type = int.Parse(Console.ReadLine());

            Console.Write("Enter Question Level: ");
            string level = Console.ReadLine();

            Console.Write("Enter Question Body: ");
            string body = Console.ReadLine();

            Console.Write("Enter Question Mark: ");
            int mark = int.Parse(Console.ReadLine());

            if (type == 1)
            {
                Console.Write("Correct Answer (true/false): ");
                bool answer = bool.Parse(Console.ReadLine());

                return new TrueFalseQuestion
                {
                    Body = body,
                    Level = level,
                    Mark = mark,
                    CorrectAnswer = answer
                };
            }

            if (type == 2)
            {
                string[] choices = new string[3];
                for (int i = 0; i < 3; i++)
                {
                    Console.Write($"Choice {i}: ");
                    choices[i] = Console.ReadLine();
                }

                Console.Write("Correct Choice Index: ");
                int correct = int.Parse(Console.ReadLine());

                return new ChooseOneQuestion
                {
                    Body = body,
                    Level = level,
                    Mark = mark,
                    Choices = choices,
                    CorrectIndex = correct
                };
            }

            if (type == 3)
            {
                string[] choices = new string[4];
                for (int i = 0; i < 4; i++)
                {
                    Console.Write($"Choice {i}: ");
                    choices[i] = Console.ReadLine();
                }

                Console.Write("Correct Answers (ex: 0,2): ");
                int[] corrects = Console.ReadLine()
                                        .Split(',')
                                        .Select(int.Parse)
                                        .OrderBy(x => x)
                                        .ToArray();

                return new MultipleChoiceQuestion
                {
                    Body = body,
                    Level = level,
                    Mark = mark,
                    Choices = choices,
                    CorrectIndexes = corrects
                };
            }

            return null;
        }
    }
}
