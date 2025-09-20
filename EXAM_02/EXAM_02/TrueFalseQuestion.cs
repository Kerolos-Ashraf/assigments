//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace EXAM_02
//{
//    public class TrueFalseQuestion : Question
//    {
//        public TrueFalseQuestion(string body, int mark, bool correct)
//        : base("True/False Question", body, mark)
//        {
//            AnswerList.Add(new Answer(1, "True"));
//            AnswerList.Add(new Answer(2, "False"));
//            RightAnswer = correct ? AnswerList[0] : AnswerList[1];
//        }
//        public override void ShowQuestion()
//        {
//            Console.WriteLine($"{Header}: {Body} (Marks: {Mark})");
//            foreach (var ans in AnswerList)
//                Console.WriteLine(ans);
//        }
//    }
//}
