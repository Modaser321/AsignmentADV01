using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsignmentADV01
{
    public class FixedSizeList<T>
    {
        private List<T> items;

        private int Capacity;
    

        public FixedSizeList(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentException("Capacity must be greater than zero.");
            }
            Capacity = capacity;
            items = new List<T>(capacity);
        }
        public void Add(T item)
        {
            if (items.Count >= Capacity)
            {
                throw new InvalidOperationException("List is full.");
            }
            items.Add(item);
        }
        public T Get(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
            }
            return items[index];
        }
        public int Count => items.Count;
        
    }
}
