using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp35
{
    internal class TrueFalseQuestion : Qusetion
    {
        public bool CorrectAnswer { get; set; }

        public override bool CheckAnswer(string answer)
        {
            return bool.Parse(answer) == CorrectAnswer;
        }
    }
}