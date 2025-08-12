using System;
using System.Collections;
using System.Collections.Generic;

namespace Conteiners
{
    public class Vector<T> : IEnumerable<T> where T : IComparable<T>
    {
        private T[] arr;
        public int Capacity { get; private set; }// curent size of array 
        public int Size { get; private set; }// curent count of elements in array
        public Vector()//constructor created empty array 
        {
            arr = new T[0];
            Size = 0;
            Capacity = 0;
        }
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < Size; ++i)
            {
                yield return arr[i];
            }
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= Size)
                {
                    throw new IndexOutOfRangeException("Invaled Index");
                }
                return arr[index];
            }
            set
            {
                if (index < 0 || index >= Size)
                {
                    throw new IndexOutOfRangeException("Invaled Index");
                }
                arr[index] = value;
            }
        }

        public void Resize()// when in array have not empty capacity to add new element this function dubled mamory of the array 
        {
            if (Capacity == 0)
            {
                arr = new T[1];
                Capacity = 1;
                return;
            }
            Capacity *= 2;// dubling capacity
            T[] tmp = new T[Capacity];// crating new array for new capacity
            for (int i = 0; i < Size; ++i)
            {
                tmp[i] = arr[i];// doing copy elemen of array to new array 
            }
            arr = tmp;
        }
        public void Resize(T val, int count)// Resized array in conut size and all element add given value
        {
            if (count <= 0)
            {
                arr = new T[0];
                Capacity = 0;
                Size = 0;
                return;
            }
            T[] tmp = new T[count];
            for (int i = 0; i < count; ++i)
            {
                tmp[i] = val;
            }
            arr = tmp;
            Capacity = count;
            Size = count;
        }

        public void PushBack(T val)// adding element to the end if have not capacity calling Resize method 
        {
            if (Size == Capacity)
            {
                Resize();
            }
            arr[Size++] = val;
        }

        public void PushBack(T val, int count)//add count time the given val in array to the end
        {
            if (count <= 0) return;
            while (count + Size < Capacity)
            {
                Resize();
            }
            int end = Size + count;
            while (Size < end)
            {
                arr[Size++] = val;
            }

        }

        public void Insert(T val, int position)// insert the value in the given position 
        {
            if (position < 0) position = 0;
            if (position > Size) position = Size;//for adding element in the end 
            if (Size == Capacity)
            {
                Resize();
            }
            for (int i = Size; i > position; --i)// move the elements  one position to the right for adding new element in given position 
            {
                arr[i] = arr[i - 1];
            }
            arr[position] = val;
            ++Size;

        }

        public void PopBack()// Remove the last element
        {
            if (Size == 0) return;
            --Size;
        }
        public void Erase(int position)// remove the element in the given position and move other elements one position to left
        {
            if (position < 0 || position >= Size)
            {
                throw new IndexOutOfRangeException("Invaled Position");
            }
            for (int i = position; i < Size - 1; ++i)
            {
                arr[i] = arr[i + 1];
            }
            --Size;
        }

        public void Shrink()// cuting the arry to be Capacity == Size
        {
            if (Size == 0)
            {
                arr = new T[0];
                Capacity = 0;
                Size = 0;
                return;
            }
            T[] tmp = new T[Size];
            for (int i = 0; i < Size; ++i)
            {
                tmp[i] = arr[i];
            }
            arr = tmp;
            Capacity = Size;
        }

        public void Clear()// clears all valuse to defult value and Size = 0;
        {
            for (int i = 0; i < Size; ++i)
            {
                arr[i] = default(T);
            }
            Size = 0;
        }
    }
}
