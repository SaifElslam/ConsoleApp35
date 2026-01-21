using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp35
{
    internal class ChooseOneQuestion: Qusetion
    {
        public string[] Choices { get; set; }
        public int CorrectIndex { get; set; }

        public override bool CheckAnswer(string answer)
        {
            return int.Parse(answer) == CorrectIndex;
        }
    }
}
