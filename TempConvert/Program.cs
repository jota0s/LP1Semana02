using System;
using System.Diagnostics.Contracts;
using System.Security.Cryptography;
using System.Globalization;

namespace TempConvert
{
    public class Program
    {
        private static void Main(string[] args)
        {   
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            Console.Write("temperature :");
            string temperature = Console.ReadLine();
            double d =double.Parse(temperature);

            Console.Write("Unit(C/F) :");
            string r = Console.ReadLine();

       


        }
    }
}
