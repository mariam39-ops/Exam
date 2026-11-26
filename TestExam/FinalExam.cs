using System;
using System.Collections.Generic;
using System.Text;

namespace TestExam
{
    internal class FinalExam : Exam
    {

        public BaseQuestion[] Questions { get; set; }

        public FinalExam(TimeOnly t, int n, BaseQuestion[] q) : base(t, n)
        {
            Questions = q;
        }
        public override void ShowExam()

        {
            decimal total = 0;
            foreach (BaseQuestion q in Questions)
            {
                Console.WriteLine(q);

                foreach (Answer a in q.AnswerList)
                {
                    Console.WriteLine(a);
                }
                Console.WriteLine("Enter your answer ID:");
                int studentAnswer = int.Parse(Console.ReadLine());
                total += q.Mark;

            }
            Console.WriteLine($" grad is : {total}");
            
        }

    }
}
