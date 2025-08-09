using C44_G03_OOPExam;
using System;

namespace C44_G03_OOPExam
{
    class Program
    {
        static void Main(string[] args)
        {
            #region ExamSetup
            Subject subject = new Subject(1, "C# Basics", null);

            Console.WriteLine("Please Enter the type of Exam (1 for Practical | 2 for Final)");
            int examType = int.Parse(Console.ReadLine());

            Console.WriteLine("Please Enter the Time For Exam From (30 min to 180 min)");
            int time = int.Parse(Console.ReadLine());

            Console.WriteLine("Please Enter the Number of questions");
            int numberOfQuestions = int.Parse(Console.ReadLine());
            #endregion

            #region QuestionInput
            Console.Clear();
            Question[] questions = new Question[numberOfQuestions];
            for (int i = 0; i < numberOfQuestions; i++)
            {
                if (examType == 1)
                {
                    Console.WriteLine($"MCQ Question {i + 1}");
                    Console.WriteLine("Please Enter Body");
                    string body = Console.ReadLine();
                    Console.WriteLine("Please Enter Question Mark");
                    int mark = int.Parse(Console.ReadLine());

                    Console.WriteLine("Choices OF Question");
                    Console.WriteLine("Please Enter Choice number 1");
                    string choice1 = Console.ReadLine();
                    Console.WriteLine("Please Enter Choice number 2");
                    string choice2 = Console.ReadLine();
                    Console.WriteLine("Please Enter Choice number 3");
                    string choice3 = Console.ReadLine();

                    Answer[] answers = new Answer[]
                    {
                        new Answer(1, choice1),
                        new Answer(2, choice2),
                        new Answer(3, choice3)
                    };

                    Console.WriteLine("Please Enter the right answer id");
                    int rightAnswerId = int.Parse(Console.ReadLine());

                    questions[i] = new MCQQuestion(body, mark, answers, rightAnswerId);
                }
                else
                {
                    Console.WriteLine($"Enter the type of Question {i + 1} (1 for MCQ | 2 for True | False)");
                    int questionType = int.Parse(Console.ReadLine());

                    if (questionType == 1)
                    {
                        Console.WriteLine("MCQ Question");
                        Console.WriteLine("Please Enter Body");
                        string body = Console.ReadLine();
                        Console.WriteLine("Please Enter Question Mark");
                        int mark = int.Parse(Console.ReadLine());

                        Console.WriteLine("Choices OF Question");
                        Console.WriteLine("Please Enter Choice number 1");
                        string choice1 = Console.ReadLine();
                        Console.WriteLine("Please Enter Choice number 2");
                        string choice2 = Console.ReadLine();
                        Console.WriteLine("Please Enter Choice number 3");
                        string choice3 = Console.ReadLine();

                        Answer[] answers = new Answer[]
                        {
                            new Answer(1, choice1),
                            new Answer(2, choice2),
                            new Answer(3, choice3)
                        };

                        Console.WriteLine("Please Enter the right answer id");
                        int rightAnswerId = int.Parse(Console.ReadLine());

                        questions[i] = new MCQQuestion(body, mark, answers, rightAnswerId);
                    }
                    else
                    {
                        Console.WriteLine("True | False Question");
                        Console.WriteLine("Please Enter Body");
                        string body = Console.ReadLine();
                        Console.WriteLine("Please Enter Question Mark");
                        int mark = int.Parse(Console.ReadLine());

                        Console.WriteLine("Choices OF Question");
                        Console.WriteLine("Please Enter Choice number 1");
                        string choice1 = Console.ReadLine();
                        Console.WriteLine("Please Enter Choice number 2");
                        string choice2 = Console.ReadLine();

                        Answer[] answers = new Answer[]
                        {
                            new Answer(1, choice1),
                            new Answer(2, choice2)
                        };

                        Console.WriteLine("Please Enter the right answer id");
                        int rightAnswerId = int.Parse(Console.ReadLine());

                        questions[i] = new TrueFalseQuestion(body, mark, answers, rightAnswerId);
                    }
                }
            }
            #endregion

            #region ExamCreation
            Console.Clear();
            Exam exam = examType == 1 ? (Exam)new PracticalExam(time, numberOfQuestions, subject, questions) :
                                   new FinalExam(time, numberOfQuestions, subject, questions);
            subject.CreateExam(exam);

            Console.WriteLine("--- Exam Ready ---");
            Console.WriteLine("Do you want to Start Exam (Y/N)");
            string start = Console.ReadLine().ToUpper();
            if (start == "Y")
            {
                Console.Clear();
                exam.ConductExam();
            }
            else
            {
                Console.WriteLine("Exam not started. Press any key to exit...");
            }
            #endregion

            Console.ReadLine();
        }
    }
}