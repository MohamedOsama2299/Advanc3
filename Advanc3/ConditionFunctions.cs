using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanc3
{
    public delegate bool ConditionFuncDelegate<T>(T A);
    internal class ConditionFunctions
    {
        #region EX3
        public static bool CheckOdd(int x) { return x % 2 != 0; }
        //public static bool CheckEven(int x) { return x % 2 == 0; }
        public static bool CheckDividedBy4(int x) { return x % 4 == 0; }
        public static bool CheckLengthGreaterThan4(string x) { return x.Length > 4; }
        public static bool CheckLengthLessThan4(string x) { return x.Length < 4; }
        public static bool CheckLengthEqualThan4(string x) { return x.Length == 4; }
        #endregion
    }
}
