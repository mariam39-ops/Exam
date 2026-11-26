using System;
using System.Collections.Generic;
using System.Text;

namespace TestExam
{
    internal class ParticalExam:Exam
    {
        public McqQ[] Questions { get; set; }
        public ParticalExam(TimeOnly t, int n, McqQ[] q) : base(t, n)
        {
            Questions = q;
        }
        public override void ShowExam()
        {
        
            foreach (McqQ q in Questions)
            {
                Console.WriteLine(q);

                foreach (Answer a in q.AnswerList)
                {
                    Console.WriteLine(a);
                }
            }

            Console.WriteLine("Right Answers:");

            foreach (McqQ q in Questions)
            {
                Console.WriteLine(q.rigthAnswer);
            }
        }
    }
    }

