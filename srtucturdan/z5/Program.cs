namespace z5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[][] arr = {
            new int[] { 5, 10, 15 },
            new int[] { 1, 2 },
            new int[] { 20, 30, 40, 50 }
        };
            Console.WriteLine("исходный массив:");
            Print(arr);
            double[] averages = new double[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                double sum = 0;
                for (int j = 0; j < arr[i].Length; j++)
                    sum += arr[i][j];

                averages[i] = sum / arr[i].Length;
            }
            Array.Sort(averages, arr);

            Console.WriteLine("\nотсортированный массив:");
            Print(arr);
        }
        static void Print(int[][] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                    Console.Write(arr[i][j] + " ");
                Console.WriteLine();
            }
        }
    }
}
