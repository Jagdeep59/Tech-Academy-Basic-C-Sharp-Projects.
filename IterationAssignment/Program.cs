using System;

namespace IterationAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            int count = 0; 
            do
            {
                Console.WriteLine("Inside the do-while loop. Count is: " + count);
                count++; 
            }
            while (count < 5);
            int counting = 0;
            while (counting < 3) 
            {
                Console.WriteLine("Counting numbers in while loop: " + counting);
                counting++;
            }
            Console.ReadLine();
        }
    }
}