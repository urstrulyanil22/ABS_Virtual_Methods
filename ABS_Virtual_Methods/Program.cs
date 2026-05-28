using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABS_Virtual_Methods
{
    class myclass
    {
        public void Display()
        {
            Console.WriteLine("Welcome to Oops:");
        }
        public virtual void show()
        {
            Console.WriteLine("Show is callling:");
        }
    }
    class dc : myclass
    {
        public void Message()
        {
            Console.WriteLine("Message Is Calling");
        }
        public override void show()
        {
            Console.WriteLine("This is Overrideen Method");
        }
    }  
    internal class Program
    {
        static void Main(string[] args)
        {

            myclass obj= new myclass();
            obj.Display();
            obj.show();
            dc objdc = new dc();
            objdc.Message();
            objdc.show();
        }
    }
}
