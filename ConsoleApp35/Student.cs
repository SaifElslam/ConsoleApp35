using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp35
{
    internal class Student
    {
        public void SolveExam(Exam exam)
        {
            exam.Start();
            Console.WriteLine($"\nYour Final Score = {exam.TotalScore}");
        }
    }
}
