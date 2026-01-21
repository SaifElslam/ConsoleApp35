using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp35
{
    internal abstract class Qusetion
    {
        public string Body { get; set; }
        public string Level { get; set; }
        public int Mark { get; set; }

        public abstract bool CheckAnswer(string answer);
    }
}
