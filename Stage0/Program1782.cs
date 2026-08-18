using System;

namespace Stage0
{
    partial class Program
    {
       static partial void welcome1782()
         {
             Console.WriteLine("Enter your name: ");
             string? name = Console.ReadLine();
             Console.WriteLine("{0}, welcome you too", name);
         }
       
    }
}
