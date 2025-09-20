//namespace EXAM_02
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            // ------------------ Example 1: Practical Exam ------------------
//            PracticalExam practicalExam = new PracticalExam(30, 2);

//            //  MCQ
//            List<Answer> mcqAnswers = new List<Answer>
//            {
//                new Answer(1, "Cairo"),
//                new Answer(2, "Paris"),
//                new Answer(3, "London")
//            };
//            MCQQuestion mcq = new MCQQuestion("What is the capital of Egypt?", 5, mcqAnswers, mcqAnswers[0]);
//            practicalExam.Questions.Add(mcq);

//            //  True/False
//            TrueFalseQuestion tf = new TrueFalseQuestion("The sun rises from the east?", 5, true);
//            practicalExam.Questions.Add(tf);

//            Subject subject1 = new Subject(1, "Geography", practicalExam);
//            Console.WriteLine(subject1);
//            subject1.CreateExam();   


//            Console.WriteLine("\n----------------------------------\n");

//            // ------------------ Example 2: Final Exam ------------------
//            FinalExam finalExam = new FinalExam(60, 2);

//            // MCQ Question
//            List<Answer> finalAnswers = new List<Answer>
//            {
//                new Answer(1, "Encapsulation"),
//                new Answer(2, "Polymorphism"),
//                new Answer(3, "Inheritance")
//            };
//            MCQQuestion oopQ = new MCQQuestion("Which OOP concept allows reusing code?", 10, finalAnswers, finalAnswers[2]);
//            finalExam.Questions.Add(oopQ);

//            // True/False Question
//            TrueFalseQuestion tf2 = new TrueFalseQuestion("C# is a compiled language?", 10, true);
//            finalExam.Questions.Add(tf2);

//            Subject subject2 = new Subject(2, "Programming", finalExam);
//            Console.WriteLine(subject2);
//            subject2.CreateExam();   

//            Console.ReadLine();
//        }
//    }
//}
