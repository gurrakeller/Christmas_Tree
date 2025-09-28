namespace ChristmasTree;

class Program
{
    static void Main(string[] args)
    {
        int height = 5;
        for (int i = 1; i <= height; i++)
        {
            for (int j = 1; j <= height - i; j++)
                Console.Write(" ");
            for (int k = 1; k <= 2 * i - 1; k++)
                Console.Write("*");
            Console.WriteLine();
        }
        for (int i = 1; i < height; i++)
            Console.Write(" ");
        Console.WriteLine("|");
    }
}