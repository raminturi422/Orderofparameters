using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orderofparameters
{
    class Myclass
    {
        internal void Print(string s, int i)
        {
            Console.WriteLine("String: {0}, Int: {1}", s, i);
        }
        internal void Print(int i, string s)
        {
            Console.WriteLine("Int: {0}, String: {1}", i, s);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Myclass obj = new Myclass();
            obj.Print("Hello", 10);
            obj.Print(20, "world");
        }
    }
}
