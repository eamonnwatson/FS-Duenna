using Duenna.Connector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DuennaConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            var fs = new FlightSimulator();

            fs.Open();

            Console.ReadLine();

        }
    }
}
