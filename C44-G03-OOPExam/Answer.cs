using System;

namespace C44_G03_OOPExam
{
    public class Answer : IComparable<Answer>
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }

        public Answer() { }
        public Answer(int answerId, string answerText)
        {
            AnswerId = answerId;
            AnswerText = answerText;
        }

        public int CompareTo(Answer other)
        {
            return AnswerId.CompareTo(other.AnswerId);
        }

        public override string ToString()
        {
            return $"AnswerId: {AnswerId}, AnswerText: {AnswerText}";
        }
    }
}