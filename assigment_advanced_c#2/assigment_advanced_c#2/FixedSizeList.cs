using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment_advanced_c_2
{
    internal class FixedSizeList<T> 
    {
        private T[] items;
        private int count = 0;
        private int Capacity;
        public FixedSizeList(int capacity)
        {
            Capacity = capacity;
            items = new T[capacity];
        }
        public void add(T item)
        {
            if (count >= Capacity)
                throw new InvalidOperationException("can not add more elements so the list is full");
            items[count] = item;
            count++;
        }

        public T Get(int index) 
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException("Invalid index out of range");
            
            return items[index];
        }
    }
}
