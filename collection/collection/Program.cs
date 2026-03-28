using System;
using System.Collections;
using System.Collections.Generic;

namespace z1
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ServiceType { get; set; }
        public Customer(int id, string name, string serviceType)
        {
            Id = id;
            Name = name;
            ServiceType = serviceType;
        }
        public override string ToString()
        {
            return $"[{Id}] {Name} — {ServiceType}";
        }
    }
    public class BankQueue
    {
        private Queue customers = new Queue();
        public void EnqueueCustomer(Customer customer)
        {
            customers.Enqueue(customer);
        }
        public Customer DequeueCustomer()
        {
            if (customers.Count == 0)
                return null;
            return (Customer)customers.Dequeue();
        }
        public Customer PeekNext()
        {
            if (customers.Count == 0)
                return null;
            return (Customer)customers.Peek();
        }
        public Customer FindById(int id)
        {
            foreach (Customer c in customers)
            {
                if (c.Id == id)
                    return c;
            }
            return null;
        }
        public List<Customer> FilterByService(string serviceType)
        {
            List<Customer> result = new List<Customer>();
            foreach (Customer c in customers)
            {
                if (c.ServiceType == serviceType)
                    result.Add(c);
            }

            return result;
        }
        public List<Customer> GetSortedByName()
        {
            List<Customer> list = new List<Customer>();
            foreach (Customer c in customers)
                list.Add(c);
            list.Sort((a, b) => a.Name.CompareTo(b.Name));
            return list;
        }
        public void PrintAll()
        {
            foreach (Customer c in customers)
                Console.WriteLine(c);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            BankQueue queue = new BankQueue();
            queue.EnqueueCustomer(new Customer(1, "Андрей", "кредит"));
            queue.EnqueueCustomer(new Customer(2, "Мария", "вклад"));
            queue.EnqueueCustomer(new Customer(3, "Сергей", "касса"));
            Console.WriteLine("все клиенты:");
            queue.PrintAll();
            Console.WriteLine("\nследующий клиент:");
            Console.WriteLine(queue.PeekNext());
            Console.WriteLine("\nобслуживаем клиента...");
            queue.DequeueCustomer();
            Console.WriteLine("\nоставшиеся:");
            queue.PrintAll();
            Console.WriteLine("\nфильтрация (вклад):");
            foreach (var c in queue.FilterByService("вклад"))
                Console.WriteLine(c);
            Console.WriteLine("\nсортировка по имени:");
            foreach (var c in queue.GetSortedByName())
                Console.WriteLine(c);
        }
    }
}
