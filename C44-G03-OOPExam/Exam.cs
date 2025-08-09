using System;

namespace C44_G03_OOPExam
{
    public abstract class Exam
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Subject Subject { get; set; }
        public Question[] Questions { get; set; }

        protected Exam() { }
        protected Exam(int time, int numberOfQuestions, Subject subject, Question[] questions)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Subject = subject;
            Questions = questions;
        }

        public abstract void ShowExam();
        public abstract void ConductExam();
    }
}