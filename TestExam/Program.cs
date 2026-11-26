namespace TestExam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject(1, "C# Advanced");

            Answer[] answers =
            {
                new Answer(1, "array"),
                new Answer(2, "class"),
                new Answer(3, "interface"),
                new Answer(4, "object")
            };

            McqQ q1 = new McqQ(
                "Choose the correct answer",
                "Which one is used to create an object?",
                5,
                answers,
                answers[1]
            );

            TrueOrFalseQ q2 = new TrueOrFalseQ(
                "True or False",
                "C# supports inheritance",
                5,
                new Answer(1, "True")
            );

            BaseQuestion[] questions = { q1, q2 };

            FinalExam finalExam = new FinalExam(
                TimeOnly.Parse("01:00"),
                questions.Length,
                questions
            );

            subject.CreateExam(finalExam);

            Console.WriteLine("Final Exam");
            Console.WriteLine(subject);
            subject.Exam.ShowExam();

            McqQ[] practicalQuestions = { q1 };

            ParticalExam practicalExam = new ParticalExam(
                TimeOnly.Parse("00:30"),
                practicalQuestions.Length,
                practicalQuestions
            );

            subject.CreateExam(practicalExam);

            Console.WriteLine("Practical Exam");
            subject.Exam.ShowExam();


        }
    }
    }



    

