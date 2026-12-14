using System;
using BLL.Interfaces;

namespace BLL.Modules
{
    public class Array : IOutput, IMath, ISort
    {
        private int[] array;
        private Action<string> output;

        public Array(int[] array, Action<string> output)
        {
            this.array = array;
            this.output = output;
        }

        #region implementations
        public void Show()
        {
            foreach (int item in array)
            {
                output(item.ToString());
            }
        }

        public void Show(string info)
        {
            output(info);
            Show();
        }
        public int Max()
        {
            int max = array[0];

            foreach (int item in array)
            {
                if (item > max)
                    max = item;
            }

            return max;
        }

        public int Min()
        {
            int min = array[0];

            foreach (int item in array)
            {
                if (item < min)
                    min = item;
            }

            return min;
        }

        public float Avg()
        {
            float sum = 0;

            foreach (int item in array)
            {
                sum += item;
            }

            return sum / array.Length;
        }

        public bool Search(int valueToSearch)
        {
            foreach (int item in array)
            {
                if (item == valueToSearch)
                    return true;
            }

            return false;
        }

        public void SortAsc()
        {
            System.Array.Sort(array);
        }

        public void SortDesc()
        {
            SortAsc();
            System.Array.Reverse(array);
        }

        public void SortByParam(bool isAsc)
        {
            if (isAsc)
                SortAsc();
            else
                SortDesc();
        }

        #endregion
    }
}