using System;
using System.Text; 

namespace StringAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            string start = "Hello, ";
            string middle = "welcome to the ";
            string end = "C# course.";
            string combined = start + middle + end;
            Console.WriteLine("Concatenated String: " + combined);
            string upperMessage = combined.ToUpper();
            Console.WriteLine("Uppercase version: " + upperMessage);
            StringBuilder sb = new StringBuilder();
            sb.Append("This is the first sentence of my paragraph. ");
            sb.Append("I am learning how strings work in the Visual Studio environment. ");
            sb.Append("By using StringBuilder, I am efficiently managing memory. ");
            sb.Append("This is the final sentence of the paragraph.");
            Console.WriteLine("\nStringBuilder Paragraph:");
            Console.WriteLine(sb.ToString());
            Console.ReadLine();
        }
    }
}