using EW.Duenna;
using EW.FlightSimulator.Common.Connector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EW.DuennaConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            //var fs = new FSUIPCConnector();
            //var duennaMonitor = new Monitor(fs);

            //duennaMonitor.DataReceived += DuennaMonitor_DataReceived;

            //duennaMonitor.Start();

            

            Console.ReadLine();
        }

        private static void DuennaMonitor_DataReceived(object sender, EventArgs e)
        {

        }
    }
}
