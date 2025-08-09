using System;

namespace C44_G03_OOPExam
{
    public class FinalExam : Exam
    {
        public FinalExam() { }
        public FinalExam(int time, int numberOfQuestions, Subject subject, Question[] questions)
            : base(time, numberOfQuestions, subject, questions) { }

        public override void ShowExam()
        {
            Console.WriteLine($"Exam Type: Final");
            Console.WriteLine($"Time: {Time} minutes");
            Console.WriteLine($"Number of Questions: {NumberOfQuestions}");
            Console.WriteLine($"Subject: {Subject.SubjectName}");
        }

        public override void ConductExam()
        {
            DateTime startTime = DateTime.Now;
            int totalGrade = 0;
            int correctAnswers = 0;
            int[] userAnswers = new int[Questions.Length];

            for (int i = 0; i < Questions.Length; i++)
            {
                bool validInput = false;
                int userAnswer;
                do
                {
                    Console.Clear();
                    Console.WriteLine($"Question {i + 1}");
                    Questions[i].ShowQuestion();
                    Console.WriteLine("Please Enter The answer Id");
                    if (int.TryParse(Console.ReadLine(), out userAnswer))
                    {
                        if (userAnswer >= 1 && userAnswer <= 3) // Validate against 3 choices
                        {
                            validInput = true;
                        }
                        else
                        {
                            Console.WriteLine("Please choose between the choices I have");
                            Console.WriteLine("Press any key to try again...");
                            Console.ReadKey();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Please choose between the choices I have");
                        Console.WriteLine("Press any key to try again...");
                        Console.ReadKey();
                    }
                } while (!validInput);

                userAnswers[i] = userAnswer;
                if (userAnswers[i] == Questions[i].RightAnswerId) correctAnswers++;
            }

            Console.Clear();
            Console.WriteLine("--- Exam Results ---");
            for (int i = 0; i < Questions.Length; i++)
            {
                Console.WriteLine($"\nQuestion {i + 1}");
                Questions[i].ShowQuestion();
                Console.WriteLine($"Your Answer => {userAnswers[i]}");
                if (userAnswers[i] == Questions[i].RightAnswerId)
                {
                    totalGrade += Questions[i].Mark;
                }
            }
            TimeSpan examDuration = DateTime.Now - startTime;
            Console.WriteLine($"\nnumber of right answers: {correctAnswers}");
            Console.WriteLine($"total grades: {totalGrade}");
            Console.WriteLine($"time: {examDuration.TotalMinutes:F2}");
        }
    }
}