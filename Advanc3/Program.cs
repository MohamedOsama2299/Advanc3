namespace Advanc3
{
    #region EX01 Delegate

    //class
    // interface
    // struct
    // enum
    // delegate//step 01 create a new DataType(delegate)
    //public delegate int StringFuncDelegate(string s);
    //new Delegate (class)  :Reference (Pointer) Can Refer to function or more (pointer of function)
    //this function must be have the same signature of the delegate
    //regardless function name ,parameters name, Aceess modifier 
    #endregion

    internal class Program
    {

        #region EX03
        //public static List<int> FindOddNumbers(List<int> list)
        //{
        //    List<int> Result = new List<int>();
        //    for (int i = 0; i < list.Count; i++)
        //    {
        //        if (list[i] % 2 != 0)
        //        {
        //            Result.Add(list[i]);
        //        }
        //    }
        //    return Result;
        //}
        //public static List<int> FindEvenNumbers(List<int> list)
        //{
        //    List<int> Result = new List<int>();
        //    for (int i = 0; i < list.Count; i++)
        //    {
        //        if (list[i] % 2 == 0)
        //        {
        //            Result.Add(list[i]);
        //        }
        //    }
        //    return Result;
        //}
        //public static List<int> DivideBy4(List<int> list)
        //{
        //    List<int> Result = new List<int>();
        //    for (int i = 0; i < list.Count; i++)
        //    {
        //        if (list[i] % 4== 0)
        //        {
        //            Result.Add(list[i]);
        //        }
        //    }
        //    return Result;
        //}






        //public static List<int> FindOddNumbers(List<int> list)
        //{
        //    List<int> Result = new List<int>();
        //    for (int i = 0; i < list.Count; i++)
        //    {
        //        if (ConditionFunctions.CheckOdd(list[i]))
        //        {
        //            Result.Add(list[i]);
        //        }
        //    }
        //    return Result;
        //}
        //public static List<int> FindEvenNumbers(List<int> list)
        //{
        //    List<int> Result = new List<int>();
        //    for (int i = 0; i < list.Count; i++)
        //    {
        //        if (ConditionFunctions.CheckEven(list[i]))
        //        {
        //            Result.Add(list[i]);
        //        }
        //    }
        //    return Result;
        //}
        //public static List<int> DivideBy4(List<int> list)
        //{
        //    List<int> Result = new List<int>();
        //    for (int i = 0; i < list.Count; i++)
        //    {
        //        if (ConditionFunctions.CheckDividedBy4(list[i]))
        //        {
        //            Result.Add(list[i]);
        //        }
        //    }
        //    return Result;
        //}


        public static List<T> FindElemnts<T>(List<T> list,Predicate <T> refernce)
        {
            List<T> Result = new List<T>();
            for (int i = 0; i < list.Count; i++)
            {
                if (refernce.Invoke(list[i]))
                {
                    Result.Add(list[i]);
                }
            }
            return Result;
        }



        public static void PrintList<T>(List<T> values)
        {
            Console.WriteLine();
            foreach (T value in values)
            {
                Console.WriteLine($"{value}");
            }
            Console.WriteLine();
        } 
        #endregion
        #region EX02
        public static void PrintArray<T>(T[] values)
        {
            Console.WriteLine();
            foreach (T value in values)
            {
                Console.Write(value);
            }
            Console.WriteLine();
        }
        #endregion
        static void Main(string[] args)
        {
            #region EX01 Delegate
            //StringFuncDelegate x = StringFunctions.GetCountOfUpperCaseChars;
            //x += StringFunctions.GetCountOflowerCaseChars;
            //int count = x("Hello World");
            //Console.WriteLine(count);
            #endregion

            #region EX02
            ////int[] numbers = { 9, 8, 7, 6, 5, 4, 3, 2, 1 };
            ////PrintArray(numbers);
            ////SortingAlgorithms.BubbleSortAccending(numbers);
            ////PrintArray(numbers);
            //int[] numbers = { 9, 8, 7, 6, 5, 4, 3, 2, 1 };
            //PrintArray(numbers);
            //SortingFunctionDelegate x = sortingCondition.CompareGTR;
            //SortingAlgorithms.BubbleSort(numbers,x);
            //PrintArray(numbers);

            //string[] Names = { "Ali", "Ahmed", "Mohamed", "Salah", "Hassan" };
            //PrintArray(Names);
            //SortingAlgorithms.BubbleSort(Names, sortingCondition.CompareGTR); 
            #endregion


            #region EX03

            ////List<int> Numbers = Enumerable.Range(1, 100).ToList();
            ////////List<int> OddNumbers = FindOddNumbers(Numbers);
            //////List<int> EvenNumbers = FindEvenNumbers(Numbers);
            ////////PrintList(OddNumbers);
            //////PrintList(EvenNumbers);
            ////List<int> DivideBy4s= FindElemnts(Numbers,ConditionFunctions.CheckDividedBy4);
            ////PrintList(DivideBy4s);
            //List<string>Names= new List<string> { "Ali", "Ahmed", "Mohamed", "Salah", "Hassan" };
            //List<string>result= FindElemnts(Names, ConditionFunctions.CheckLengthGreaterThan4);
            //PrintList(result); 
            #endregion

            #region built in delegate

            //Predicate<int> predicate = ConditionFunctions.CheckEven;
            //bool result = predicate.Invoke(4);
            //Console.WriteLine(result);
            #endregion

            List<int> Numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //Func<int, bool> func = ConditionFunctions.CheckEven;
            //func(1);

            //anonmus Method 
            Func<int, bool> func = delegate (int x) { return x % 2 == 0; };
            FindElemnts(Numbers,delegate (int x) { return x % 2 == 0; });
            //Lambda Expression
            Func<int, bool> func2 = y=> y % 2==0;
            FindElemnts(Numbers, y => y % 2 == 0);
                

        }
    }
}
