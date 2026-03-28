namespace z2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double A1 = 1, B1 = 2, C1 = 3;
            double A2 = 4, B2 = 5, C2 = 6;
            ShiftLeft3(ref A1, ref B1, ref C1);
            ShiftLeft3(ref A2, ref B2, ref C2);
            Console.WriteLine($"результат 1: A1 = {A1}, B1 = {B1}, C1 = {C1}");
            Console.WriteLine($"результат 2: A2 = {A2}, B2 = {B2}, C2 = {C2}");
        }
        static void ShiftLeft3(ref double A, ref double B, ref double C)
        {
            double temp = A; 
            A = B;           
            B = C;           
            C = temp;        
        }
    }
}
