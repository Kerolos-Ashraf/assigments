using System.Collections;

namespace assigment_advanced_c_2
{
    internal class Program
    {
        #region Q1
        //public static void ReverseArrayList(ArrayList r)
        //{
        //    int left = 0;
        //    int right = r.Count - 1;
        //    while (left < right)
        //    {
        //        int temp = (int)r[left];
        //        r[left] = r[right];
        //        r[right] = temp;

        //        left++;
        //        right--;
        //    }
        //}

        #endregion


        #region Q7

        //Given an array list , implement a function to remove all odd numbers from it

        //static void RemoveOddNumbers(ArrayList list)
        //{
        //    for (int i = list.Count - 1; i >= 0; i--) // loop backwards to avoid index issues
        //    {
        //        int num = (int)list[i];
        //        if (num % 2 != 0) // if odd
        //        {
        //            list.RemoveAt(i);
        //        }
        //    }
        //}

        #endregion
        static void Main(string[] args)
        {
            #region Q1
            //You are given an ArrayList containing a sequence of elements. try to reverse the order of elements
            //in the ArrayList in-place(in the same arrayList) without using the built-in Reverse.
            //Implement a function that takes the ArrayList as input and modifies it to have the reversed order of elements.


            //ArrayList arrayList = new ArrayList() {1, 2, 3, 4, 5 };
            //ReverseArrayList(arrayList);
            //foreach (var item in arrayList)
            //{
            //    Console.Write($"\t{item}");  
            //}
            #endregion

            #region Q2
            //You are given a list of integers.
            //Your task is to find and return a new list containing
            //only the even numbers from the given list.


            //List<int> list = new List<int>() {1, 2, 3, 4 };
            //List<int> list2 = new List<int>();
            //for (int i = 0; i < list.Count; i++)
            //{
            //   if(list[i] % 2 == 0)
            //        list2.Add(list[i]);
            //}

            //foreach (int i in list2)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Q3
            //implement a custom list called FixedSizeList<T> with a predetermined capacity. This list should not allow more elements than its capacity
            //and should provide clear messages if one tries to exceed it or access invalid indices.


            //FixedSizeList<int> nums = new FixedSizeList<int>(3);
            //nums.add(1);
            //nums.add(2);
            //nums.add(3);

            //Console.WriteLine($"Item at index 1 is : {nums.Get(1)}");

            #endregion

            #region Q4
            //Given an array  consists of  numbers with size N and number of queries,
            //in each query you will be given an integer X, and you should print
            //how many numbers in array that is greater than  X.

            //string[] firstLine = Console.ReadLine().Split();
            //int N = int.Parse(firstLine[0]);
            //int Q = int.Parse(firstLine[1]);

            //int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            //Array.Sort(arr);

            //for (int i = 0; i < Q; i++)
            //{
            //    int X = int.Parse(Console.ReadLine());

            //    int index = Array.BinarySearch(arr, X + 1);

            //    if (index < 0)
            //    {
            //        index = ~index; 
            //    }


            //    Console.WriteLine(N - index);
            //}

            #endregion

            #region Q5

            //Given a number N and an array of N numbers. Determine if it's palindrome or not.

            //int n = int.Parse(Console.ReadLine());

            //int[] arr = Array.ConvertAll(Console.ReadLine().Split() , int.Parse);


            //bool isPalindrom = true;

            //for (int i = 0; i < n/2; i++)
            //{
            //    if (arr[i] != arr[n - 1 - i])
            //    {
            //        isPalindrom = false;
            //        break;
            //    }
            //}
            //if (isPalindrom)
            //    Console.WriteLine("Yes");
            //else
            //    Console.WriteLine("No");

            #endregion


            #region Q6
            //Given an array, implement a function to remove duplicate elements from an array.

            //int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            //HashSet<int> unique = new HashSet<int>();

            //foreach (int num in arr)
            //{
            //    unique.Add(num);

            //}
            //Console.WriteLine(string.Join(" ", unique));

            #endregion


            #region Q7

            //Given an array list , implement a function to remove all odd numbers from it

            //ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5, 6, 7 };
            //RemoveOddNumbers(numbers);

            //foreach (int i in numbers)
            //{
            //    Console.WriteLine(i);
            //}

            #endregion
        }
    }
    
}
    

