namespace Ch06Ex02
{
    class Program
    {
        static int MaxValue(int[] intArray)
        {
            int max = intArray[0];
            for (int i = 1; i < intArray.Length; i++)
            {
                if (intArray[i] > max)
                {
                    max = intArray[i];
                }
            }
            return max;
        }

        static void Main(string[] args)
        {
            int[] numbers = { 5, 10, 3, 8, 15 };
            int maximum = MaxValue(numbers);
            Console.WriteLine("The maximum value is: {0}", maximum);
            Console.ReadKey();
        }
    }
}