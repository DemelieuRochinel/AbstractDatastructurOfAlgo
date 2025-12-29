using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace Interfaces
{
    public class Program
    {
        public static void Main()
        {

            CustomerArrayList<string> shoppingList = new CustomerArrayList<string>();

            shoppingList.Add("Cameroon Mayo");
            shoppingList.Add("World CuP mayo");
            shoppingList.Add("Algerie mayo");
            var elem = shoppingList.Contains("Cameroon ");
            System.Console.WriteLine(elem);


        }

    //    part 1
        public class CustomerArrayList<T>
        {
            private T[] arr;
            private int count;

            public int Count
            //this method will allow us to get the current count for the arrayList customer of e
            {
                get {
                    return this.count;
                    }
            }

            //part 2 cereate a new file to size the array in the list 
            private const int Initial_Capacity = 4;

            public CustomerArrayList(int capacity = Initial_Capacity)
            {
                this.arr = new T[capacity]; // the initialization of the size of the arrayList
                this.count = 0; // here at the moment if you try to get the count element it will be zero
                //because an element have not yet be insert
            }

            // part 3 the method that allow us to add an element in the list
            public void Add(T item)
            {
                GrowIfArrIsFull();
                this.arr[this.count] = item;
                this.count++;
            }                         
            private void Insert(int index, T item)
            {
                 if(index > this.Count || index < 0)
                {
                    throw new InvalidOperationException(
                        "Invalid index: "+ index
                    );
                }
                  GrowIfArrIsFull();
                  Array.Copy(this.arr, index, this.arr, index + 1, this.count - index);
                  this.arr[index] = item;
                  this.count++;
            }

            //part 4
            private void GrowIfArrIsFull()
            {
                if(this.count + 1 > this.arr.Length)
                {
                    T[] ExtedArrSize = new T[this.arr.Length * 2];
                    Array.Copy(this.arr, ExtedArrSize, this.count);
                    this.arr = ExtedArrSize;
                }
            }


            public void Clear()
            {
                this.arr = new T[Initial_Capacity];
                this.count = 0;
            }

            public int IndexOf(T item)
            {
                // for(int i = 0; i < this.arr.Length; i++)
                // {
                //     if(object.Equals(item, this.arr[i]))
                //     {
                //         return i;
                //     }
                // }

                // return -1;

                int i = 0;
                while(i < this.arr.Length)
                {
                    if(object.Equals(item, this.arr[i]))
                        return i;
                    i++;
                }

                return -1;
            }

            public bool Contains(T item)
            {
                int index = IndexOf(item);
                bool found = (index != -1);
                return found;
            }

            // public bool Exsite(T item)
            // {
            //     foreach(var element in this.arr)
            //     {
            //         if (element == item)
            //         {
            //             return true;
            //         }
            //     }
            //     return false;
            // }

            public T this[int index]
            {
                get
                {
                    if(index >=  this.count || index < 0)
                    {
                        throw new ArgumentOutOfRangeException("Invalide index "+ index);
                    }
                    return this.arr[index];
                }
                set
                {
                    if(index >= this.count || index < 0)
                    {
                        throw new ArgumentOutOfRangeException("Invalide index "+ index);
                    }
                    this.arr[index] = value;
                }
            }
            // public int RemoveElemt(T item)
            // {
            //     int index = IndexOf(item);

            //     if(index != -1)
            //         this.RemoveAt(index);
            //     return index;
            // }

            public void ListAllElemen()
            {
                List<string> AllItem = new List<string>();
                // var myArray = new string[4];q
                foreach (var item in arr)
                {
                    
                }
            }

        }
    }
}