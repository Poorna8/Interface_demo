using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_demo
{
    public interface Interface1
    {
        void drive();
    }
    public class Car : Interface1
    {
        public void drive()
        {
            Console.WriteLine("Car is driving");
        }
    }
}
