using System;

public static class LevenshteinAlgorithm
{
    public static int Distance(string str1Param, string str2Param)
    {
        if ((str1Param == null) || (str2Param == null))
            return -1;

        int str1Len = str1Param.Length;
        int str2Len = str2Param.Length;

        if ((str1Len == 0) && (str2Len == 0))
            return 0;
        if (str1Len == 0)
            return str2Len;
        if (str2Len == 0)
            return str1Len;

        string str1 = str1Param.ToUpper();
        string str2 = str2Param.ToUpper();

        int[,] matrix = new int[str1Len + 1, str2Len + 1];

        for (int i = 0; i <= str1Len; i++)
            matrix[i, 0] = i;
        for (int j = 0; j <= str2Len; j++)
            matrix[0, j] = j;

        for (int i = 1; i <= str1Len; i++)
        {
            for (int j = 1; j <= str2Len; j++)
            {
                int cost = (str1[i - 1] == str2[j - 1]) ? 0 : 1;

                int insert = matrix[i, j - 1] + 1;
                int delete = matrix[i - 1, j] + 1;
                int substitution = matrix[i - 1, j - 1] + cost;

                matrix[i, j] = Math.Min(Math.Min(insert, delete), substitution);                
            }
        }

        return matrix[str1Len, str2Len];
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Для выхода введите 'exit' в качестве первой строки.\n");

        while (true)
        {
            Console.Write("Введите первую строку: ");
            string input1 = Console.ReadLine();

            if (input1 == null || input1.ToLower() == "exit")
            {
                Console.WriteLine("Выход из программы.");
                break;
            }

            Console.Write("Введите вторую строку: ");
            string input2 = Console.ReadLine();
            if (input2 == null) input2 = "";

            int distance = LevenshteinAlgorithm.Distance(input1, input2);

            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("Строка 1: '" + input1 + "'");
            Console.WriteLine("Строка 2: '" + input2 + "'");
            Console.WriteLine("Расстояние Левенштейна: " + distance);
            Console.WriteLine("--------------------------------------------------\n");
        }
    }
}