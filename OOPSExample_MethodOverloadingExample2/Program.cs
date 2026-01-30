using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSExample_MethodOverloadingExample2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Operations obj=new Operations();
            string result = obj.Add("jntu");
            Console.WriteLine(result);
            float flaotresult= obj.Add(10, 10);
            Console.WriteLine(flaotresult);

          int intresult=obj.Add(10, 10);
           Console.WriteLine(obj.Add(10, 10));
          float floatresult= obj.Add(10.1f, 10.2f);
           Console.WriteLine(floatresult);

            //callinng the inheritence methods by using dervied/child class object.
           int result4=obj.Add(10, 20, 30, 40);
            Console.WriteLine(result4);
           string result5= obj.Add(10.5, 10, 20, 30);
            Console.WriteLine(result5);
            obj.Add("abc");
        }
    }
}
