using System;

namespace C44_G03_OOPExam
{
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] AnswerList { get; set; }
        public int RightAnswerId { get; set; }

        protected Question() { }
        protected Question(string body, int mark, Answer[] answers, int rightAnswerId)
        {
            Body = body;
            Mark = mark;
            AnswerList = answers;
            RightAnswerId = rightAnswerId;
        }

        public object Clone()
        {
            return MemberwiseClone();
        }

        public int CompareTo(Question other)
        {
            return Mark.CompareTo(other.Mark);
        }

        public abstract void ShowQuestion();
    }
}