namespace assigment_advanced_c_3
{
    internal class Program
    {
        #region Q1
        // implement a function to reverse the elements of a queue using a stack.Given a Queue,

        //static void ReverseQueue<T>(Queue<T> queue)
        //{
        //    Stack<T> stack = new Stack<T>();

        //    // Step 1: Move all elements from queue to stack
        //    while (queue.Count > 0)
        //    {
        //        stack.Push(queue.Dequeue());
        //    }

        //    // Step 2: Move all elements back from stack to queue
        //    while (stack.Count > 0)
        //    {
        //        queue.Enqueue(stack.Pop());
        //    }
        //}

        #endregion


        #region Q2
        //Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.
        

        static bool IsBalanced(string str)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char ch in str)
            {
                // Step 1: Push opening brackets
                if (ch == '(' || ch == '[' || ch == '{')
                {
                    stack.Push(ch);
                }
                // Step 2: For closing brackets, check matching
                else if (ch == ')' || ch == ']' || ch == '}')
                {
                    if (stack.Count == 0) // no matching opening
                        return false;

                    char top = stack.Pop();

                    if ((ch == ')' && top != '(') ||
                        (ch == ']' && top != '[') ||
                        (ch == '}' && top != '{'))
                    {
                        return false;
                    }
                }
            }

            // Step 3: At the end, stack must be empty
            return stack.Count == 0;
        }


        #endregion
        static void Main(string[] args)
        {
            #region Q1
            // implement a function to reverse the elements of a queue using a stack.Given a Queue,
            //Queue<int> q = new Queue<int>();

            //q.Enqueue(1);
            //q.Enqueue(2);
            //q.Enqueue(3);
            //q.Enqueue(4);

            //Console.WriteLine("Original Queue: " + string.Join(", ", q));

            //ReverseQueue(q);

            //Console.WriteLine("Reversed Queue: " + string.Join(", ", q));

            #endregion


            #region Q2
            //Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.


            string input = "[()]{ }".Replace(" ", ""); // remove spaces just in case
            Console.WriteLine(IsBalanced(input) ? "Balanced" : "Not Balanced");



            #endregion
        }
    }
}
