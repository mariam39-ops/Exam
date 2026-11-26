

namespace TestExam
{
    internal abstract class Exam
    {
        public TimeOnly Time { get; set; }
        public int NumberOfQ { get; set; }
        public Exam (TimeOnly t,int n)
        {
            Time = t;
            NumberOfQ = n;
        }
        public abstract void ShowExam();
    }
}
