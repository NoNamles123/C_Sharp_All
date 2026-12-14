using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //WorkWithOldCollection();
            WorkWithCollection();
        }
        #region WorkWithCollection
        private static void WorkWithCollection()
        {
            Console.WriteLine("----------List----------");
            List<string> listString = new List<string>();
            listString.Add("Hello");
            listString.Remove("Hello");

            List<int> list = new List<int>();
            list.Add(1);
            list.Add(2);
            list.Add(3);
            list.Add(4);
            Convert.ToInt32(list[0]);
            Console.WriteLine($"Count: {list.Count}, Capacity: {list.Capacity}");
            list.AddRange(new int[] { 5, 6, 7 });
            foreach (int i in list)
            {
                Console.Write(i + " ");
            }
            list.Sort();
            foreach (int i in list)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
            list.Reverse();
            foreach (int i in list)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine($"Count: {list.Count}, Capacity: {list.Capacity}");  
            int index = list.IndexOf(5);
            Console.WriteLine($"Index of 5: {index}");
            list[0] = 0;
            list.RemoveAt(index);
            list.Remove(4);
            list.RemoveRange(1, 3);
            list.Clear();
            Console.WriteLine("------------Stack-------------");
            Stack<string> stack = new Stack<string>();
            stack.Push("one");
            stack.Push("Two");
            stack.Push("Tree");
            Console.WriteLine($"Peek: {stack.Peek()} Count: {stack.Count}");
            Console.WriteLine($"Pop: {stack.Pop()} Count: {stack.Count}");
            Console.WriteLine($"Peek: {stack.Peek()} Count: {stack.Count}");
            Console.WriteLine($"Pop: {stack.Pop()} Count: {stack.Count}");
            Console.WriteLine("------------Queue-------------");
            Queue<string> queue = new Queue<string>();
            queue.Enqueue("one");
            queue.Enqueue("Two");
            queue.Enqueue("Tree");
            Console.WriteLine($"Peek: {queue.Peek()} Count: {queue.Count}");
            Console.WriteLine($"Dequeue: {queue.Dequeue()} Count: {queue.Count}");
            Console.WriteLine($"Peek: {queue.Peek()} Count: {queue.Count}");
            Console.WriteLine($"Dequeue: {queue.Dequeue()} Count: {queue.Count}");
            Console.WriteLine("------------Dictionary-------------");
            Dictionary<int, string> dictionary = new Dictionary<int, string>();
            dictionary[1] = "one";
            dictionary[2] = "Two";
            dictionary[3] = "Tree";
            foreach (var kvp in dictionary)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
            }
        }
        #endregion

        #region WorkWithOldCollection
        private static void WorkWithOldCollection()
        {
            Console.WriteLine("----------ArrayList----------");
            ArrayList arrayList1 = new ArrayList();
            ArrayList arrayList2 = new ArrayList(5);
            ArrayList arrayList3 = new ArrayList(new int[] { 1, 2, 3 });
            ArrayList arrayList = new ArrayList();
            Console.WriteLine($"Count: {arrayList.Count}, Capacity: {arrayList.Capacity}");
            arrayList.Add(1);
            Console.WriteLine($"Count: {arrayList.Count}, Capacity: {arrayList.Capacity}");
            arrayList.Add("1");
            Console.WriteLine($"Count: {arrayList.Count}, Capacity: {arrayList.Capacity}");
            arrayList.Add(1);
            Console.WriteLine($"Count: {arrayList.Count}, Capacity: {arrayList.Capacity}");
            arrayList.Add(1);
            Console.WriteLine($"Count: {arrayList.Count}, Capacity: {arrayList.Capacity}");
            arrayList.Add(1);
            Console.WriteLine($"Count: {arrayList.Count}, Capacity: {arrayList.Capacity}");
            arrayList.Add(1);
            Console.WriteLine($"Count: {arrayList.Count}, Capacity: {arrayList.Capacity}");
            arrayList.Add(1);
            Console.WriteLine($"Count: {arrayList.Count}, Capacity: {arrayList.Capacity}");
            arrayList.Add(1);
            Console.WriteLine($"Count: {arrayList.Count}, Capacity: {arrayList.Capacity}");
            arrayList.Add(1);
            Console.WriteLine($"Count: {arrayList.Count}, Capacity: {arrayList.Capacity}");
            arrayList.Capacity = 10;
            Console.WriteLine($"Count: {arrayList.Count}, Capacity: {arrayList.Capacity}");
            arrayList.Add(1);
            Console.WriteLine($"Count: {arrayList.Count}, Capacity: {arrayList.Capacity}");
            arrayList.Add(1);
            Console.WriteLine($"Count: {arrayList.Count}, Capacity: {arrayList.Capacity}");
            arrayList.Add(1);
            Console.WriteLine($"Count: {arrayList.Count}, Capacity: {arrayList.Capacity}");
            Console.WriteLine($"-----------------Stack-----------------");
            Stack stack = new Stack();
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);
            Console.WriteLine($"Peek: {stack.Peek()} Count: {stack.Count}");
            Console.WriteLine($"pop: {stack.Pop()} Count: {stack.Count}");
            Console.WriteLine($"Peek: {stack.Peek()} Count: {stack.Count}");
            Console.WriteLine($"pop: {stack.Pop()} Count: {stack.Count}");
            Console.WriteLine("Queue");
            Queue queue = new Queue();
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);
            Console.WriteLine($"Peek: {queue.Peek()} Count: {queue.Count}");
            Console.WriteLine($"Dequeue: {queue.Dequeue()} Count: {queue.Count}");
            Console.WriteLine($"Peek: {queue.Peek()} Count: {queue.Count}");
            Console.WriteLine($"Dequeue: {queue.Dequeue()} Count: {queue.Count}");
            Hashtable table = new Hashtable();
            table.Add(1, "Hello");
            table.Add("Test", 100);
            table.Add(3, true);
        #endregion
        }

    }

}
