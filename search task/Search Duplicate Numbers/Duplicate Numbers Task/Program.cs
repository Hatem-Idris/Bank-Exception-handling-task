using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter numbers separated by spaces:");
        string s = Console.ReadLine();
        string[] arr = s.Split(' ');

        try
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == "") continue;

                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        throw new Exception("Duplicate number found: " + arr[i]);
                    }
                }
            }
            Console.WriteLine("All numbers are unique!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}