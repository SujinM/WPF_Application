using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeedCodeProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            #region 1_AddTwo
            /*
            AddTwo obj = new AddTwo();
            int[] p;
            int[] numbers = new int[] { 3, 4, 1, 5, 6, 4, 9 };
            int target = 14;
            p = obj.TwoSum(numbers, target);
            Console.WriteLine("Position : [{0},{1}]", p[0], p[1]);
            Console.ReadKey(); */

            #endregion

            #region 2_Add_Two_Numbers
            /*
            Add_Two_Numbers obj = new Add_Two_Numbers();
            int[] arr1 = { 2, 4, 3 };
            int[] arr2 = { 5, 6, 4 };
            int siz1 = 3;
            int siz2 = 3;

            int i;

            for (i = siz1 - 1; i >= 0; --i)
            {
                obj.push1(arr1[i]);
            }

            for (i = siz2 - 1; i >= 0; --i)
            {
                obj.push2(arr2[i]);
            }

            obj.result = obj.addTwoNumbers();
            obj.printList();

            Console.ReadLine(); */

            #endregion

            #region 3_Longest_Substring
            Longest_Substring obj = new Longest_Substring();
            string s = "abcabcbb";
            Console.WriteLine("The input string is " + s);
            int len = obj.longsetUniqueSubstr(s);
            Console.WriteLine("The length of the longest non-repeating character substing is : " + len);
            Console.ReadLine();
            #endregion

            #region 12_Numbers_to_Integer
            /*
            Numbers_to_Roman obj = new Numbers_to_Roman();
            int num = 1994;
            string res = obj.IntToRoman1(num);
            Console.WriteLine("{0}:{1}", num, res);
            Console.ReadLine(); */
            #endregion

            #region 13_Roman_to_Integer
            /*
            Roman_to_Integer obj = new Roman_to_Integer();
            string s = "MCMXCIV";
            int res = obj.RomanToInt(s);
            Console.WriteLine("{0}:{1}", s, res);
            Console.ReadLine(); */
            #endregion
        }
    }
}
