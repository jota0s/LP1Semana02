using System;
using System.Diagnostics.Contracts;
using System.Security.Cryptography;

namespace TempConvert
{
    public class Program
    {
        private static void Main(string[] args)
        {   
            
            Console.Write("temperature :");
            string temperature = Console.ReadLine();
            double d =double.Parse(temperature);

            Console.Write("Unit(C/F) :");
            string r = Console.ReadLine();
            

            switch (conversão)
            {
                case valor1:
                     r = C x 1.8 +32;
                     break;

                case valor2:   
                     C = (F - 32)/1.8;
                     break  
                     
            }


        }
    }
}
