using System;
namespace z3
{
    public class ListManager<T>
    {
        private IListManager<T> storage;
        public ListManager(IListManager<T> storage)
        {
            this.storage = storage;
        }
        public void PrintAll()
        {
            foreach (var item in storage.GetAll())
            {
                Console.WriteLine(item);
            }
        }
        public bool Contains(T item)
        {
            foreach (var x in storage.GetAll())
            {
                if (x.Equals(item))
                    return true;
            }
            return false;
        }
        public void Add(T item)
        {
            storage.Add(item);
        }
        public void Remove(T item)
        {
            storage.Remove(item);
        }
    }
}
