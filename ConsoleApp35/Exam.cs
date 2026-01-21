using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp35
{
    internal class Exam
    {
        public List<Qusetion> Questions { get; set; } = new List<Qusetion>();
        public int TotalScore { get; private set; }

        public void Start()
        {
            TotalScore = 0;

            foreach (var q in Questions)
            {
                Console.WriteLine("\n" + q.Body);
                Console.Write("Answer: ");
                string answer = Console.ReadLine();

                if (q.CheckAnswer(answer))
                    TotalScore += q.Mark;
            }
        }
    }
}
