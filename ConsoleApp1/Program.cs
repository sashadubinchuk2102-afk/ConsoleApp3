namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(@"It's easy to win forgiveness for being wrong;
being right is what gets you into real trouble.
Bjarne Stroustrup");

            Console.Write("Enter number 1: ");
            int a = int.Parse(Console.ReadLine()!);

            Console.Write("Enter number 2: ");
            int b = int.Parse(Console.ReadLine()!);

            Console.Write("Enter number 3: ");
            int c = int.Parse(Console.ReadLine()!);

            Console.Write("Enter number 4: ");
            int d = int.Parse(Console.ReadLine()!);

            Console.Write("Enter number 5: ");
            int e = int.Parse(Console.ReadLine()!);

            int sum = a + b + c + d + e;
            int product = a * b * c * d * e;

            int max = a;
            if (b > max) max = b;
            if (c > max) max = c;
            if (d > max) max = d;
            if (e > max) max = e;

            int min = a;
            if (b < min) min = b;
            if (c < min) min = c;
            if (d < min) min = d;
            if (e < min) min = e;

            Console.WriteLine("Sum = " + sum);
            Console.WriteLine("Product = " + product);
            Console.WriteLine("Max = " + max);
            Console.WriteLine("Min = " + min);


        }
    }
}
