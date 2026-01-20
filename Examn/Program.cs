using static System.Net.Mime.MediaTypeNames;

namespace Examn
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Doctor d = new Doctor();
            bool flag = true;

            do
            {
                Console.WriteLine("=======================");
                Console.WriteLine("welcome in the Examn");
                Console.WriteLine("=======================");
                Console.WriteLine("The Doctor Mood =>(Dr))");
                Console.WriteLine("=======================");
                Console.WriteLine("The Studint Mood=>(St)");
                Console.WriteLine("=======================");
                Console.WriteLine("(Ext)");
                Console.WriteLine("=======================");
                Console.WriteLine("Enter the mood");
                Console.WriteLine("=======================");
                string? Mood = Console.ReadLine();
                switch(Mood)
                {
                    case "Dr":
                        {
                            Console.Clear();
                            Console.WriteLine("Question Type");
                            Console.WriteLine("=======================");
                            Console.WriteLine("TextQuestion=>(Text)");
                            Console.WriteLine("========================");
                            Console.WriteLine("TrueFalseQuestion=>(TF)");
                            Console.WriteLine("========================");
                            Console.WriteLine("Optionalquestion=>(Op)");
                            Console.WriteLine("========================");
                            Console.WriteLine("Enter type Question");
                            Console.WriteLine("========================");
                            string? Type = Console.ReadLine();
                            if (Type == "Text")
                            {
                                Console.Clear();
                                Console.Write("Enter the Question Number: ");
                            int Cuont = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine($" the Question {Type}");
                            Console.WriteLine("========================");
                            
                            
                                for (int i = 0; i < Cuont; i++)
                                {
                                    Console.Write("Enter the Question Text: ");
                                    string? Text = Console.ReadLine();
                                    Console.WriteLine("========================");
                                    Console.Write("Enter the Question Answer: ");
                                    string? Answer = Console.ReadLine();
                                    Console.WriteLine("========================");
                                    Console.Write("Enter the Question Greed: ");
                                    double Greed = Convert.ToDouble(Console.ReadLine());
                                    Console.WriteLine("========================");

                                    d.AddQuestion(new TextQuestion {
                                    Text = Text, 
                                    Answer = Answer,
                                    Greed = Greed});
                                }
                            }
                            else if(Type =="TF")
                            {
                                Console.Clear();
                                Console.Write("Enter the Question Number: ");
                                int Cuont = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine($"the Question :{Type}");
                                Console.WriteLine("=====================");
                                
                                for (int i = 0; i < Cuont; i++)
                                {
                                    Console.Write("Enter the Question Text:");
                                    string? Text = Console.ReadLine();
                                    Console.WriteLine("=====================");
                                    Console.Write("Enter the Question Answer: ");
                                    string? Answer = Console.ReadLine();
                                    Console.WriteLine("=====================");
                                    Console.Write("Enter the Question Greed: ");
                                    double Greed = Convert.ToDouble(Console.ReadLine());
                                    Console.WriteLine("=====================");
                                    d.AddQuestion(new TrueFalseQuestion {
                                        Text = Text, 
                                        Answer = Answer,
                                        Greed = Greed});
                                }
                            }
                            else if(Type=="Op")
                            {
                                Console.Clear();
                                Console.Write("Enter the Question Number:");
                                int Cuont = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine($"the Question: {Type}");
                                Console.WriteLine("=====================");
                             
                                for (int i = 0; i < Cuont; i++)
                                {
                                    Console.Write("Enter the Question Text:");
                                    string? Text = Console.ReadLine();
                                    Console.WriteLine("=====================");
                                    Console.Write("Enter the Question ChoiceA:");
                                    string? ChoiceA = Console.ReadLine();
                                    Console.WriteLine("=====================");
                                    Console.Write("Enter the Question ChoiceB:");
                                    string? ChoiceB = Console.ReadLine();
                                    Console.WriteLine("=====================");
                                    Console.Write("Enter the Question ChoiceC:");
                                    string? ChoiceC = Console.ReadLine();
                                    Console.WriteLine("=====================");
                                    Console.Write("Enter the Question Answer: ");
                                    string? Answer = Console.ReadLine();
                                    Console.WriteLine("=====================");
                                    Console.Write("Enter the Question Greed: ");
                                    double Greed = Convert.ToDouble(Console.ReadLine());
                                    Console.WriteLine("=====================");
                                    d.AddQuestion(new Optionalquestion
                                    {
                                        Text =Text,
                                        ChoiceA = ChoiceA,
                                        ChoiceB = ChoiceB,
                                        ChoiceC = ChoiceC,
                                        Answer =Answer,
                                        Greed = Greed
                                    });
                                }
                            }
                            else
                            {
                                Console.Clear();
                                Console.Write("Not the Question !");
                            }
                        }
                        break;
                    case "St":
                        {
                            Console.Clear();
                            Console.WriteLine("Enter the Studint Name");
                            string? Name = Console.ReadLine();
                            Student s = new Student { Name = Name };
                            Console.WriteLine("student Examn: " + s.Name);
                            Console.WriteLine("=============================");
                            foreach (var q in d.Questions)
                            {
                                q.Display();
                                Console.Write("Answer: ");
                                string studentAnswer = Console.ReadLine() ??"";
                                s.SolveQuestion(q, studentAnswer);
                                Console.WriteLine();
                            }
                            Console.WriteLine("=============================");
                            Console.WriteLine($"Student examn{s.Name} = {s.TotalGrade}");
                            
                        }
                        break;
                    case "Ext":
                        {
                            flag = false;
                        }
                        break;
                }
            } while (flag);
            
        }
    }
}
              
