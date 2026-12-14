using BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Modules
{
    public class Array : ICalc, ICalc2, IOutput2
    {
        private int[] array;
        public Array(int[] array)
        {
            this.array = array;
        }
        #region Implementation
        public int CountDistinct()
        {
            int count = 0;
            for (int i = 0; i < array.Length; i++)
            {
                bool isDistinct = true;
                for (int j = 0; j < i; j++)
                {
                    if (array[i] == array[j])
                    {
                        isDistinct = false;
                        break;
                    }
                }
                if (isDistinct)
                {
                    count++;
                }
            }
            return count;
        }

        public int EqualToValue(int valueToCompare)
        {
            int count = 0;
            foreach (var item in array)
            {
                if (item == valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }

        public int Greater(int valueToCompare)
        {
            int count = 0;
            foreach (var item in array)
            {
                if (item > valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }

        public int Less(int valueToCompare)
        {
            int count = 0;
            foreach (var item in array)
            {
                if (item < valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }

        public void ShowEven()
        {
            foreach (var item in array)
            {
                if (item % 2 == 0)
                {
                    Console.WriteLine(item);
                }
            }
        }

        public void ShowOdd()
        {
            foreach (var item in array)
            {
                if (item % 2 != 0)
                {
                    Console.WriteLine(item);
                }
            } 
        }
        #endregion
    }
}
