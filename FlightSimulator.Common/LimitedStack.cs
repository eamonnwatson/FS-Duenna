using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common
{
    /// <summary>
    /// Represents a variable size last-in-first-out (LIFO) collection of instance of the same type specified limited to a specific capacity.
    /// Old values are removed once capacity is reached
    /// </summary>
    /// <typeparam name="T">Specifies the type of elements in the stack.</typeparam>
    public sealed class LimitedStack<T> : IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
    {
        private int limit;
        private LinkedList<T> linkedList;

        /// <summary>
        /// Gets the number of elements contained in the LimitedStack<T>.
        /// </summary>
        public int Count
            => linkedList.Count;

        /// <summary>
        /// Initializes a new instance of the LimitedStack<T> class that is empty.
        /// </summary>
        /// <param name="capacity">The maximum capacity that the stack will hold.</param>
        public LimitedStack(int capacity)
        {
            limit = capacity;
            linkedList = new LinkedList<T>();
        }

        /// <summary>
        /// Removes all objects from the LimitedStack<T>.
        /// </summary>
        public void Clear()
            => linkedList.Clear();

        /// <summary>
        /// Determines whether an element is in the LimitedStack<T>.
        /// </summary>
        /// <param name="item">The object to locate in the LimitedStack<T>. The value can be null for reference types.</param>
        /// <returns>true if item is found in the LimitedStack<T>; otherwise, false.</returns>
        public bool Contains(T item)
            => linkedList.Contains(item);

        /// <summary>
        /// Returns the object at the top of the LimitedStack<T> without removing it.
        /// </summary>
        /// <returns>The object at the top of the LimitedStack<T>.</returns>       
        public T Peek()
        {
            if (linkedList.Count == 0)
                throw new InvalidOperationException("The LimitedStack is Empty");

            return linkedList.First.Value;
        }

        /// <summary>
        /// Removes and returns the object at the top of the LimitedStack<T>.
        /// </summary>
        /// <returns>The object removed from the top of the LimitedStack<T>.</returns>
        public T Pop()
        {
            if (linkedList.Count == 0)
                throw new InvalidOperationException("The LimitedStack is Empty");

            var value = linkedList.First.Value;
            linkedList.RemoveFirst();

            return value;
        }

        /// <summary>
        /// Inserts an object at the top of the LimitedStack<T>.
        /// </summary>
        /// <param name="item">The object to push onto the LimitedStack<T>. The value can be null for reference types.</param>
        public void Push(T item)
        {
            if (linkedList.Count == limit)
                linkedList.RemoveLast();

            linkedList.AddFirst(item);
        }

        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>An IEnumerator<T> that can be used to iterate through the collection.</returns>
        public IEnumerator<T> GetEnumerator()
            => linkedList.GetEnumerator();

        /// <summary>
        /// Returns an enumerator that iterates through a collection.
        /// </summary>
        /// <returns>An IEnumerator that can be used to iterate through the collection.</returns>
        IEnumerator IEnumerable.GetEnumerator()
            => linkedList.GetEnumerator();
    }
}
