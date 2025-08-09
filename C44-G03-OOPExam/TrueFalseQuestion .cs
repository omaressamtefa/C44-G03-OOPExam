using System;

namespace C44_G03_OOPExam
{
    public class TrueFalseQuestion : Question
{
    public TrueFalseQuestion() { }
    public TrueFalseQuestion(string body, int mark, Answer[] answers, int rightAnswerId)
        : base(body, mark, answers, rightAnswerId) { }

    public override void ShowQuestion()
    {
        Console.WriteLine("True | False Question");
        Console.WriteLine($"{Body}");
        Console.WriteLine($"Mark: {Mark}");
        foreach (var answer in AnswerList)
        {
            Console.WriteLine($"{answer.AnswerId}-{answer.AnswerText}");
        }
    }
}
}