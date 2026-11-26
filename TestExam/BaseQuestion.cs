using System;
using System.Collections.Generic;
using System.Text;

namespace TestExam
{
    internal class BaseQuestion
    {
        public string Header { get; set; }
            public string Body { get; set; }

        public decimal Mark { get; set; }
        public Answer[] AnswerList { get; set; }
        public Answer rigthAnswer { get; set; }

        public BaseQuestion(string h,string b,decimal m,Answer[] a,Answer r)
        {
            Header = h;
            Body = b;
            Mark = m;
            AnswerList = a;
            rigthAnswer = r;
        }
        public override string ToString()
        {
            return $" {Header},{Body},{Mark}";
        }
    }
    



}
