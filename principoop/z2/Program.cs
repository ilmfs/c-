namespace z2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int chislo = 124;
            int sot = chislo / 100;
            int des = (chislo / 10) % 10;
            int ed = chislo % 10;
            if (des * des == sot * ed)
            Console.WriteLine("Цифры данного трехзначного числа образуют геометрическую прогрессию");
            else
            Console.WriteLine("Цифры данного трехзначного числа не образуют геометрическую прогрессию");
        }
    }
}
