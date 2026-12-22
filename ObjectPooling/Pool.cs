using System;
using System.Collections.Generic;

namespace Gameplay
{
    // For reference objects on a single game thread. Reset before returning.
    public sealed class Pool<T> where T : class
    {
        private readonly Stack<T> free = new Stack<T>();
        private readonly HashSet<T> rented = new HashSet<T>();
        private readonly Func<T> create;
        public Pool(Func<T> create) => this.create = create;
        public T Rent()
        {
            T item = free.Count == 0 ? create() : free.Pop();
            if (item == null || !rented.Add(item)) throw new InvalidOperationException();
            return item;
        }
        public void Return(T item)
        {
            if (!rented.Remove(item)) throw new InvalidOperationException("Unknown or returned item");
            free.Push(item);
        }
    }
}
