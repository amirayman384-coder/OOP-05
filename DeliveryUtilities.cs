using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05
{
    internal static class DeliveryUtilities
    {
        // 7) Static Class: cannot be instantiated.

        public static void PrintSeparator(char symbol = '=')
        {
            Console.WriteLine(new string(symbol, 42));
        }

        public static void PrintSystemTitle(string title = "Smart Delivery Management System")
        {
            PrintSeparator();
            Console.WriteLine(title);
            PrintSeparator();
        }
    }
}