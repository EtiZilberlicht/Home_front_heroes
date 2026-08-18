using System;
namespace Stage0
{
    partial class Program
    {
        static void Main(string[] args)
        {
            welcome6769();
            welcome1782();
            Console.ReadKey();
        }

        static partial void welcome1782();
        private static void welcome6769()
        {
            Console.WriteLine("Enter your name: ");
            string? name = Console.ReadLine();
            Console.WriteLine("{0}, welcome to my first consule application", name);
        }
    }
}