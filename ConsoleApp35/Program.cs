namespace ConsoleApp35
{
    internal class Program
    {

        
         
        static void Main(string[] args)
        {

            Doctor doctor = new Doctor();
            Student student = new Student();
            Exam exam = new Exam();

            Console.Write("Enter Number of Questions: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                exam.Questions.Add(doctor.CreateQuestion());
            }

            Console.WriteLine("\n--- Student Mode ---");
            student.SolveExam(exam);

        }
    }
}
