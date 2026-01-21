using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp35
{
    internal class MultipleChoiceQuestion
    {
        public string[] Choices { get; set; }
        public int[] CorrectIndexes { get; set; }

        public override bool CheckAnswer(string answer)
        {
            int[] userAnswers = answer.Split(',')
                                      .Select(int.Parse)
                                      .OrderBy(x => x)
                                      .ToArray();

            return userAnswers.SequenceEqual(CorrectIndexes);
           
        }
    }
}
