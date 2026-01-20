using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Examn
{
    internal abstract class Question
    {
        public string? Text { get; set; }
        public string? Answer { get; set; }
        public double Greed { get; set; }

        public abstract void Display();
    }

    class TextQuestion : Question
    {
        public override void Display()
        {
            Console.WriteLine("TextQuestion: " + Text);

        }
    }
    class TrueFalseQuestion : Question
    {
        public override void Display()
        {
            Console.WriteLine("True/False: " + Text );
        }

    }
    class Optionalquestion : Question
    {
        public string? ChoiceA {get;set;}
        public string? ChoiceB {get;set;}
        public string? ChoiceC { get; set;}

        public override void Display()
        {
            Console.WriteLine("Optionalquestion: " + Text);
            Console.WriteLine("A) " + ChoiceA);
            Console.WriteLine("B) " + ChoiceB);
            Console.WriteLine("C) " + ChoiceC);
        }
    }

    class Doctor
    {
        public List<Question> Questions { get; set; }

        public Doctor()
        {
            Questions = new List<Question>();
        }

        public void AddQuestion(Question q)
        {
            Questions.Add(q);
        }
    }
    class Student
    {
        public string? Name { get; set; }
        public double TotalGrade { get; set; }

        public void SolveQuestion(Question q, string studentAnswer)
        {
            if ( q.Answer== studentAnswer)
            {
                TotalGrade += q.Greed;
                Console.WriteLine("Correct");
            }
            else
            {
                Console.WriteLine("Not Correct ");
            }
        }
    }
}
