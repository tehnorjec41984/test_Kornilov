//version 2.0
while (true)
{
    string s = Console.ReadLine();
    bool IsPalindrom = true;
    int Length = s.Length;

    if (s != "")
    {
        for (int i = 0; i < Length; i++)
        {
            if (s[i] != s[Length - i - 1])
            {
                IsPalindrom = false;
            }
        }

        if (IsPalindrom)
        {
            Console.WriteLine("Строка - палиндром");
        }
        else
        {
            Console.WriteLine("Строка не палиндром");
        }
    }
    else
    {
        Console.WriteLine("Строка пуста");
    }
}