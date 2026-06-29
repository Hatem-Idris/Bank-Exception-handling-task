using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a string: ");
        string s = Console.ReadLine();

        try
        {
            CheckVowels(s);
            Console.WriteLine("The string contains vowels.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void CheckVowels(string str)
    {
        bool found = false;
        string t = str.ToLower();

        for (int i = 0; i < t.Length; i++)
        {
            char c = t[i];
            if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
            {
                found = true;
                break;
            }
        }

        if (found == false)
        {
            throw new Exception("The string does not contain any vowels.");
        }
    }
}