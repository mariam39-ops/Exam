using System;

namespace TestExam
{
    internal class Answer :ICloneable, IComparable
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }
        public Answer(int id,string text)
        {
            AnswerId = id;
            AnswerText = text;
        }
        public override string ToString()
        {
            return $"{AnswerId} ,{AnswerText}";
        }
        public object Clone()
        {
            return MemberwiseClone();
        }
        public int CompareTo(object obj)
        {
            Answer other = (Answer)obj;
            return AnswerId.CompareTo(other.AnswerId);
        }
    }
}
