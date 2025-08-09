using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARRAY_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = new string[3];

            Console.WriteLine("Enter 3 names");

            for (int i = 0; i < 3; i++)
            {
                Console.Write($"Name {i + 1}: ");
                names[i] = Console.ReadLine();
            }
            Console.WriteLine("\nResults:");
            foreach (string name in names)
            {
                if (!string.IsNullOrEmpty(name))
                {
                    char firstChar = name[0];
                    char lastChar = name[name.Length - 1];

                    Console.WriteLine($"Original Name: {name}");
                    Console.WriteLine($"First Character: {firstChar} (Uppercase: {char.ToUpper(firstChar)})");
                    Console.WriteLine($"Last Character: {lastChar} (Uppercase: {char.ToUpper(lastChar)})");
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("Name cannot be empty.");
                }
            }
        }
    }
}
                    

                    
                
            

