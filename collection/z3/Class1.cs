using System.Collections.Generic;
namespace z3
{
    public class SimpleListManager<T> : IListManager<T>
    {
        private List<T> items = new List<T>();
        public void Add(T item)
        {
            items.Add(item);
        }
        public void Remove(T item)
        {
            items.Remove(item);
        }
        public T GetAt(int index)
        {
            return items[index];
        }
        public IEnumerable<T> GetAll()
        {
            return items;
        }
    }
}
