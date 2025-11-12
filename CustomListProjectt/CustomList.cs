using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomListProjectt
{
    public class CustomList<T>
    {
        public T[] arr;
        public int Count;
        public CustomList()
        {
            arr = new T[0];
            Count = 0;
        }

        private void Resize()
        {
            int newCapacity = arr.Length == 0 ? 4 : arr.Length * 2;
            T[] newArr = new T[newCapacity];
            Array.Copy(arr, newArr, arr.Length);
            arr = newArr;
        }

        public void Add(T item)
        {
            if (Count == arr.Length)
            {
                Resize();
            }

            arr[Count] = item;
            Count++;
        }

        public void AddRange(params T[] array)
        {
            foreach (T item in array)
            {
                Add(item);
            }
        }

        public void Insert(int index, T item)
        {
            if (Count == arr.Length)
            {
                Resize();
            }

            for (int i = Count; i > index; i--)
            {
                arr[i] = arr[i - 1];
            }
            arr[index] = item;
            Count++;
        }
        public void InsertRange(int index, params T[] array)
        {
            foreach (T item in array)
            {
                Insert(index, item);
                index++;
            }
        }

        public void Remove(T item)
        {
            int index = Array.IndexOf(arr, item, 0, Count);
            if (index >= 0)
            {
                for (int i = index; i < Count - 1; i++)
                {
                    arr[i] = arr[i + 1];
                }
                arr[Count - 1] = default(T);
                Count--;
            }
        }
        public void RemoveAt(int index)
        {
            if (index > 0 && index < Count)
            {
                for (int i = index; i < Count - 1; i++)
                {
                    arr[i] = arr[i + 1];
                }
                arr[Count - 1] = default(T);
                Count--;
            }
        }
        public void Clear()
        {
            Count = 0;
        }
    }
}
