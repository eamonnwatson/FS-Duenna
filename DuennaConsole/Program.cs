using EW.Duenna;
using EW.FlightSimulator.Common.Connector;
using FSDuennaTracker;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EW.DuennaConsole
{
    class Program
    {
        static DateTime lastPoint;
        static void Main(string[] args)
        {
            //StartFS();
            Console.ReadLine();
        }
        
        static void StartFS()
        {
            var fs = new FSUIPCConnector();
            var duennaMonitor = new Duenna.Monitor(fs, new Version(3,0,0,0));
            //duennaMonitor.AddTracker(tracker);

            lastPoint = DateTime.UtcNow;

            duennaMonitor.DataReceived += DuennaMonitor_DataReceived;
            duennaMonitor.ValidationReceived += DuennaMonitor_ValidationReceived;
            duennaMonitor.Start();
            duennaMonitor.SetAutoBaton(true);

        }

        private static void DuennaMonitor_ValidationReceived(object sender, ValidationEventArgs e)
        {
            File.WriteAllText($@"c:\users\Eamonn\Desktop\TEXT{DateTime.UtcNow.ToString("yyyyMMddHHmmss")}.txt", e.ValidationText);
            e.ValidationImage.Save($@"c:\users\Eamonn\Desktop\Graphics{DateTime.UtcNow.ToString("yyyyMMddHHmmss")}.jpg", ImageFormat.Jpeg);
        }

        private static void DuennaMonitor_DataReceived(object sender, MonitorEventArgs e)
        {
            var diff = (DateTime.UtcNow - lastPoint).TotalMilliseconds;
            lastPoint = DateTime.UtcNow;

            var data = e.Data;
            Console.Clear();
            //Console.SetCursorPosition(0, 0);
            Console.WriteLine("FSUIPC : " + data.FSUIPCConnected);
            Console.WriteLine("FlightSimulator : " + data.FlightSimulator);
            Console.WriteLine("Location : " + data.Position.ToString() + " at " + data.Altitude.ToString() + " - " + data.GroundSpeed.ToString());
            Console.WriteLine("Speeds : " + data.TrueAirSpeed.ToString() + " - " + data.GroundSpeed.ToString());
            Console.WriteLine("Airport : " + data.ClosestAirport.Position.DistanceTo(data.Position).TotalNauticalMiles.ToString("N1") + " nm " + data.Position.DirectionFrom(data.ClosestAirport.Position).ToString() + " of " + data.ClosestAirport.ToString());
            Console.WriteLine("Airport Bearing : " + data.Position.BearingTo(data.ClosestAirport.Position).ToString("N1") + " - " + data.Position.DirectionFrom(data.ClosestAirport.Position).ToString());
            Console.WriteLine("Aircraft : " + data.AircraftName + " (" + data.AircraftEngineCount + " " + data.AircraftEngineType.ToString() + ")");
            Console.WriteLine("Winds : " + data.WindDirection + " - " + data.WindSpeed);
            Console.WriteLine("Time/Date UTC : " + data.FlightSimDateTime.ToString());
            Console.WriteLine("Watchdog : " + data.WatchDog);
            Console.WriteLine("Total Turnaround Time : " + diff + " - " + (diff - data.WatchDog));
            Console.WriteLine("Status : " + data.FlightStatus);
            Console.WriteLine("State : " + data.State);
            if (data.Messages.Count > 0)
            {
                foreach (var item in data.Messages)
                {
                    Console.WriteLine("Message : " + item);
                }
            }


        }
    }
}
