namespace z1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 2, 3, 4, 4, 5 };
            int[] unique = GetUnique(numbers);
            Console.WriteLine("уникальные элементы:");
            foreach (int n in unique)
                Console.Write(n + " ");
        }
        static int[] GetUnique(int[] inputArray)
        {
            int[] tempArray = new int[inputArray.Length];
            int uniqueCount = 0;
            for (int i = 0; i < inputArray.Length; i++)
            {
                bool alreadyExists = false;
                for (int j = 0; j < uniqueCount; j++)
                {
                    if (tempArray[j] == inputArray[i])
                    {
                        alreadyExists = true;
                        break;
                    }
                }
                if (!alreadyExists)
                {
                    tempArray[uniqueCount] = inputArray[i];
                    uniqueCount++;
                }
            }
            int[] finalArray = new int[uniqueCount];
            for (int i = 0; i < uniqueCount; i++)
                finalArray[i] = tempArray[i];
            return finalArray;
        }
    }
}
