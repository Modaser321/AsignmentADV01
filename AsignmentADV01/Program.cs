using System.Collections;

namespace AsignmentADV01
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Range<int> intRange = new Range<int>(5, 15);

            //Console.WriteLine(intRange.IsInRange(10));

            //Console.WriteLine(intRange.IsInRange(20));

            //Console.WriteLine(intRange.Length());

            //Range<double> doubleRange = new Range<double>(1.5, 3.5);

            //Console.WriteLine(doubleRange.IsInRange(2.5));

            //Console.WriteLine(doubleRange.Length());
            #endregion

            #region Question 2
            //ArrayList Numbers = new ArrayList() 
            //{
            //    1, 2, 3, 4, 5, 6, 7, 8, 9, 10
            //};

            //ReverseArrayList(Numbers);

            //Console.WriteLine("Reversed ArrayList:");

            //foreach (var number in Numbers)
            //{
            //    Console.WriteLine(number);
            //}
            #endregion

            #region Question 3

            //List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //List<int> evenNumbers = GetEvenNumbers(numbers);
            //Console.WriteLine("Even Numbers:");

            //foreach (int number in evenNumbers)
            //{
            //    Console.WriteLine(number);
            //}
            #endregion

            #region Question 4
            FixedSizeList<string> fixedSizeList = new FixedSizeList<string>(3);
            fixedSizeList.Add("Apple");
            fixedSizeList.Add("Banana");
            fixedSizeList.Add("Cherry");
            Console.WriteLine(fixedSizeList.Get(2));
            try
            {
                fixedSizeList.Add("Date"); 
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            #endregion



        }
        #region Question 2


        //static void ReverseArrayList(ArrayList list)
        //{
        //  int Left = 0;

        //  int Right = list.Count - 1;

        //    while (Left < Right)
        //    {
        //        object temp = list[Left];

        //        list[Left] = list[Right];

        //        list[Right] = temp;

        //        Left++;

        //        Right--;
        //    }

        //}
        #endregion

        #region Question 3
        //static List<int> GetEvenNumbers(List<int> numbers)
        //{
        //    List<int> evenNumbers = new List<int>();
        //    foreach (int number in numbers)
        //    {
        //        if (number % 2 == 0)
        //        {
        //            evenNumbers.Add(number);
        //        }
        //    }
        //    return evenNumbers;
        //}


        #endregion

    }
}
