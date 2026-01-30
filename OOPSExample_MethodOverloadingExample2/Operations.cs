using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSExample_MethodOverloadingExample2
{
    //childclass:parentclass
    internal class Operations: MainOpertions
    {
        //Here return types are diffrent.
        /*
 overloading always depends on methodname is same  and paramers combination should be diffrent.
 same parameters combination should not repreat.it doesnot depend on return type always check methodname and parameters.
        parameters always fallow 3 rules
        1.Type of parameter
        2.ordee of parameter
        3.no.of parameter  
        should be diffrent in overloading.
        
        in the below example 
         public int Add(int num1, int num2)
         public string Add(int value1, int value2)

        Here methodnames are same and same combination of parameturs are repeated.
(eventhough return types are diffrent or same return type if you used always parameters combination should be diffrent)
        beacause of it is throwing compiletime error.
         */
        public int Add(int num1, int num2)//this is int return type method
        {
            return (num1 + num2);
        }
        public string Add(float value1, int value2)//this is string return type method.
        {
            return (value1 + " " + value2);
        }
        public int Add(int num1, int num2, int num3)//this is int return type method
        {
            return (num1 + num2 + num3);
        }
        public float Add(float num1, float num2)//this is float return type method
        {
            return (num1 + num2);
        }
        public string Add(string value11, string value22)//this is string return type method.
        {
            return (value11 + " " + value22);
        }
      
        public string Add(int value1, string value2)//this is string return type method.
        {
            return (value1 + " " + value2);
        }
        public string Add(string value1)//this is string return type method.
        {
            return (value1);
        }
        //public int Add(int num1, int num2, int num3)//same combination should not reapeat
        //{
        //    return (num1 + num2 + num3);
        //}
    }
}
