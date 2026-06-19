using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generilist
{
    internal class Program
    {
        static void Main(string[] args)
        {
           List<int> numbers = new List<int>();
            numbers.Add(10);
            numbers.Add(20);
            numbers.Add(30);
            numbers.Add(40);
            numbers.Add(50);
            Console.WriteLine("Numbers in the list:");
            foreach (int i in numbers)
            {
                Console.WriteLine(i);
            }
            numbers.Remove(30);
            Console.WriteLine("after removing an element ");
            foreach (int i in numbers)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("total nuber of elements in the list"+ numbers.Count);
            Console.WriteLine("contains 20: " + numbers.Contains(20));
            numbers.Clear();
            Console.WriteLine("total number of elements in the list after clearing: " + numbers.Count);
        }
}
}
