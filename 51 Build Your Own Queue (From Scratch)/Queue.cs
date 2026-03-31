using System;
using System.Collections.Generic;
using System.Text;

namespace Queue1
{
    public class Queue
    {

        public string[] items = new string[10];
        public int count = 0;
        public void Enqueue(string item)
        {
            if (count == items.Length)
            {
                Console.WriteLine("Queue is full");
                return;
            }

            items[count] = item;
            count++;
        }
        public string Dequeue()
        {
            if (count == 0)
            {
                Console.WriteLine("Queue is empty");
                return null ;
            }

            string removed = items[0];
            for (int i = 0; i < count - 1; i++)
            {
                items[i] = items[i + 1];
            }
            count--;
            return removed;
        }
    }
}



