using System;
using System.ComponentModel.Design;
using System.Data.SqlTypes;
using System.Net.NetworkInformation;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters;
using System.Security.Cryptography;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace С_Metods
{
    class Program
    {
        static List<int> MergeSort(List<List<int>> arrays)
        {
            var result = new List<int>();
            var p = new int[arrays.Count];
            while (true)
            {
                int min = int.MaxValue;
                int minIndex = -1;
                for (int i = 0; i < arrays.Count; i++)
                {
                    if (p[i] < arrays[i].Count && arrays[i][p[i]] < min)
                    {
                        min = arrays[i][p[i]];
                        minIndex = i;
                    }
                }
                if (minIndex == -1)
                    break;
                result.Add(min);
                p[minIndex]++;
            }
            return result;
        }
        static string Lnumb(int[] nums)
        {
            var strs = nums.Select(x => x.ToString()).ToList();
            strs.Sort((a, b) => (b + a).CompareTo(a + b));
            if (strs[0] == "0")
            {
                return "0";
            }
            return string.Concat(strs);
        }
        static string llmb(List<int> nums)
        {
            nums.Sort((a, b) => (b + a).CompareTo(a + b));
            nums.Reverse();
            string s = string.Join("", nums);
            return s;
        }

        static void Main()
        {
            var arrays = new List<List<int>>
            {
                new List<int> { 1, 2, 6, 13, 23 },
                new List<int> { 1, 6, 6, 7, 9, 10 },
                new List<int> { 8, 12, 13 },
                new List<int> { 9, 10 }
            };

            Console.WriteLine("Исходные массивы:");
            for (int i = 0; i < arrays.Count; i++)
            {
                Console.WriteLine($"Массив {i + 1}: [{string.Join(", ", arrays[i])}]");
            }
            var merged = MergeSort(arrays);
            Console.WriteLine($"Результат слияния: [{string.Join(", ", merged)}]");

            var numbers = new List<int> { 3, 30, 34, 5, 9 };
            string lnumb = llmb(numbers);
            Console.WriteLine($"Наибольшее число: {lnumb}");
        }
    }
}