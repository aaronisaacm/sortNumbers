public class Program
{
    public static void Main()
    {
        int[] numbers = new int[] { 9,  8, 6 ,7, 1, 2, 3, 4, 5 };
        int temp = 0;

        for (int i = 0; i < numbers.Length; i++) 
        {
            for (int j = i + 1; j < numbers.Length; j++)
            {
                if (numbers[i] > numbers[j])
                {
                    temp = numbers[i];
                    numbers[i] = numbers[j];
                    numbers[j] = temp;
                }
            }
        }


        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }

    }
}