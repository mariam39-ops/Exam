using System;
using System.Collections.Generic;
using System.Text;

namespace TestExam
{
    internal class TrueOrFalseQ:BaseQuestion
    {
        public TrueOrFalseQ(string h,string b,decimal m,Answer r ):base(h,b,m, new Answer[]  {
         new Answer(1, "True"), new Answer(2, "False") }, r)
        {

        }
    }
}
