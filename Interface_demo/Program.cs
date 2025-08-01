using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Interface1 car = new Car();
            car.drive();
        }
    }
}
