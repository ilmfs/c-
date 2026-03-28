using System;

namespace z1
{
    class A
    {
        public int a;
        public int b;

        public A(int a, int b)
        {
            this.a = a;
            this.b = b;
        }
        public double metod1()
        {
            return 4.0 / (a + 2) * b;
        }
        public void metod2()
        {
            double power = Math.Pow(b, 10);   
            double root = Math.Pow(a, 0.1);   
            Console.WriteLine("b^10 = " + power);
            Console.WriteLine("корень 10-й степени из a = " + root);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            A n = new A(3, 5);
            Console.WriteLine("метод 1: " + n.metod1());
            n.metod2();
        }
    }
}
