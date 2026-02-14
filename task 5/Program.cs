using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Task5
{
    class ChooseOneQ : Question
    {
        public List<string> Options { get; set; }
        public string CorrectAnswer { get; set; }
        public override void Display()
        {
            Console.WriteLine($"Question: {Header}");
            Console.WriteLine($"Marks: {Marks}");
            Console.WriteLine($"Level: {Level}");
            Console.WriteLine("Options:");
            for (int i = 0; i < Options.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i]}");
            }
        }
        public override bool Checking(string answer)
        {
            return answer == CorrectAnswer;
        }
    }
    class MultCh : Question
    {
        public List<string> Options { get; set; }
        public List<int> CorrectAnswers { get; set; }

        public override void Display()
        {
            Console.WriteLine($"Question: {Header}");
            Console.WriteLine($"Marks: {Marks}");
            Console.WriteLine($"Level: {Level}");
            Console.WriteLine("Options:");

            for (int i = 0; i < Options.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i]}");
            }

            Console.WriteLine("Choose answers (e.g. 1,3)");
        }

        public override bool Checking(string answer)
        {
            string[] inputs = answer.Split(',');
            if (inputs.Length != CorrectAnswers.Count)
                return false;

            foreach (string s in inputs)
            {
                int choice = int.Parse(s.Trim());
                if (!CorrectAnswers.Contains(choice))
                    return false;
            }
            return true;
        }
    }
    enum QuestionLevel
    {
        Easy = 1,
        Medium,
        Hard
    }
    abstract class Question
    {
        public string Header { get; set; }
        public int Marks { get; set; }
        public QuestionLevel Level { get; set; }
        public abstract void Display();
        public abstract bool Checking(string answer);
    }
    class TrFaQuestion : Question
    {
        public bool CorrectAnswer { get; set; }
        public override void Display()
        {
            Console.WriteLine($"Question: {Header}");
            Console.WriteLine($"Marks: {Marks}");
            Console.WriteLine($"Level: {Level}");
            Console.WriteLine("Options: True or False");
        }
        public override bool Checking(string answer)
        {
            bool userAnswer;
            if (bool.TryParse(answer, out userAnswer))
            {
                return userAnswer == CorrectAnswer;
            }
            return false;
        }
    }
    internal class Program
    {
        static List<Question> questionBank = new List<Question>();

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("1) Doctor Mode");
                Console.WriteLine("2) Student Mode");
                Console.WriteLine("3) Exit");

                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                    DoctorMode();
                else if (choice == 2)
                    StudentMode();
                else
                    break;
            }
        }

        static void DoctorMode()
        {
            Console.Write("Enter number of questions: ");
            int num = int.Parse(Console.ReadLine());

            for (int i = 0; i < num; i++)
            {
                Console.WriteLine("Choose Question Type:");
                Console.WriteLine("1) True / False");
                Console.WriteLine("2) Choose One");
                Console.WriteLine("3) Multiple Choice");
                int type = int.Parse(Console.ReadLine());


                Console.Write("Enter Header: ");
                string header = Console.ReadLine();

                Console.Write("Enter Marks: ");
                int marks = int.Parse(Console.ReadLine());

                Console.WriteLine("Choose Level: 1-Easy 2-Medium 3-Hard");
                QuestionLevel level = (QuestionLevel)int.Parse(Console.ReadLine());

                if (type == 1)
                {
                    TrFaQuestion q = new TrFaQuestion();
                    q.Header = header;
                    q.Marks = marks;
                    q.Level = level;

                    Console.Write("Enter Correct Answer (true/false): ");
                    q.CorrectAnswer = bool.Parse(Console.ReadLine());

                    questionBank.Add(q);
                }
                else if (type == 2)
                {
                    ChooseOneQ q = new ChooseOneQ();
                    q.Header = header;
                    q.Marks = marks;
                    q.Level = level;
                    q.Options = new List<string>();

                    for (int j = 0; j < 4; j++)
                    {
                        Console.Write($"Enter option {j + 1}: ");
                        q.Options.Add(Console.ReadLine());
                    }

                    Console.Write("Enter correct option number: ");
                    q.CorrectAnswer = int.Parse(Console.ReadLine()).ToString();

                    questionBank.Add(q);
                }
                else if (type == 3)
                {
                    MultCh q = new MultCh();
                    q.Header = header;
                    q.Marks = marks;
                    q.Level = level;
                    q.Options = new List<string>();
                    q.CorrectAnswers = new List<int>();

                    for (int j = 0; j < 4; j++)
                    {
                        Console.Write($"Enter option {j + 1}: ");
                        q.Options.Add(Console.ReadLine());
                    }

                    Console.Write("Enter correct answers (comma separated): ");
                    string[] correct = Console.ReadLine().Split(',');

                    foreach (string c in correct)
                    {
                        q.CorrectAnswers.Add(int.Parse(c.Trim()));
                    }

                    questionBank.Add(q);
                }

            }

            Console.WriteLine("Questions Added Successfully");
        }
        static void StudentMode()
        {
            int totalMarks = 0;
            int studentMark = 0;

            Console.WriteLine("Choose Exam Type:");
            Console.WriteLine("1) Practical");
            Console.WriteLine("2) Final");
            int examType = int.Parse(Console.ReadLine());

            Console.WriteLine("Choose Level: 1-Easy 2-Medium 3-Hard");
            QuestionLevel level = (QuestionLevel)int.Parse(Console.ReadLine());
            List<Question> examQuestions = new List<Question>();
            foreach (Question q in questionBank)
            {
                if (q.Level == level)
                    examQuestions.Add(q);
            }

            if (examType == 1)
            {
                examQuestions = examQuestions.Take(examQuestions.Count / 2).ToList();
            }

            foreach (Question q in examQuestions)
            {
                q.Display();
                Console.Write("Your Answer: ");
                string ans = Console.ReadLine();

                totalMarks += q.Marks;

                if (q.Checking(ans))
                    studentMark += q.Marks;
            }
            Console.WriteLine($"Your Result: {studentMark} / {totalMarks}");
        }
    }
}