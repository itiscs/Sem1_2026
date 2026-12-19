using System;
using System.Collections.Generic;
using System.Text;

namespace SortApp
{
    internal class SortArray
    {
        public int[] arr;
        public int Length { get { return arr.Length; } }

        public SortArray(int length)
        {
            arr = new int[length];
            FillArray();
        }

        public bool ArrayIsSorted()
        {
            for (int i = 1; i < Length; i++)
                if (arr[i - 1] > arr[i])
                    return false;
            return true;
        }

        public void FillArray()
        {
            Random r = new Random();
            for (int i = 0; i < Length; i++)
                arr[i] = r.Next(-100, 100);
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < Length; i++)
                sb.Append($"{arr[i]} ");
            return sb.ToString();
        }


        public void SelectionSort()
        {
            for(int k = Length-1; k > 0; k--)
            {
                int imax = 0;
                for (int i = 1; i <= k; i++)
                    if (arr[i] > arr[imax])
                        imax = i;
                int t = arr[k];
                arr[k] = arr[imax];
                arr[imax] = t;
            }
        }

        public void BubbleSort()
        {
            bool fl = true;
            while (fl)
            {
                fl = false;
                for (int i = 0; i < Length - 1; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        int t = arr[i];
                        arr[i] = arr[i + 1];
                        arr[i + 1] = t;
                        fl = true;
                    }
                }
            }
        }

        public void InsertionSort()
        {
            throw new NotImplementedException();
        }

        public int BinarySearch(int target)
        {
            int left = 0;
            int right = Length - 1;

            while (left <= right)
            {
                int mid = (right + left) / 2;
                if (arr[mid] == target)
                    return mid;

                if (arr[mid] < target)
                    left = mid + 1;
                else
                    right = mid - 1;
             //   Console.WriteLine($"({left} {mid} {right})");
            }
            return -1;
        }
    }
}
