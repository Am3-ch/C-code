// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        int num1 = 5;
        int num2 = 10;
        Console.WriteLine("Hello, World! {0} + {1} = ?", num1, num2);
        int sum = num1 + num2;
        int ans = int.Parse(Console.ReadLine());
        if (ans == sum)
        {
            Console.WriteLine("{0} is Correct!", ans);
        }
        else
        {
            Console.WriteLine("{0} is Incorrect.", ans);
        }

    }
}
