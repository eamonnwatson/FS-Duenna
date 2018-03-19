using EW.FlightSimulator.Common.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Export
{
    public class FSExport : IFSExport
    {
        private string logFile;
        private bool started;
        private IList<string> output;

        public FSExport(string path)
        {
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            started = false;
            output = new List<string>();

            logFile = Path.Combine(path, "duenna_" + DateTime.UtcNow.ToString("yyyyMMddHHmm") + ".csv");
        }

        public void LogData(FSData data)
        {
            if (!started)
            {
                output.Add(OutputHeader());
                started = true;
            }

            var outData = new List<string>();

            outData.Add(data.DataDateTime.ToLongString());
            outData.Add(data.Simulator.DateTimeZulu.ToLongString());
            outData.Add(data.Simulator.DateTimeLocal.ToLongString());
            outData.Add(data.Simulator.Season.ToString());
            outData.Add(data.Simulator.TOD.ToString());
            outData.Add(data.Simulator.SimulationRate.ToString());
            outData.Add(data.Simulator.AirportNameDisplayCount.ToString());
            outData.Add(data.Simulator.IsCrashed.ToString());
            outData.Add(data.Simulator.IsPaused.ToString());
            outData.Add(data.Simulator.IsReady.ToString());
            outData.Add(data.Simulator.IsSlew.ToString());

            outData.Add(data.Aircraft.Position.ToString(true, "s", 2));
            outData.Add(data.Aircraft.GroundAltitude.TotalFeet.ToString());
            outData.Add(data.Aircraft.TrueAltitude.TotalFeet.ToString());
            outData.Add(data.Aircraft.PressureAltitude.TotalFeet.ToString());
            outData.Add(data.Aircraft.TrueAirspeed.TotalKnots.ToString());
            outData.Add(data.Aircraft.GroundSpeed.TotalKnots.ToString());
            outData.Add(data.Aircraft.IndicatedAirspeed.TotalKnots.ToString());
            outData.Add(data.Aircraft.BarberPoleAirspeed.TotalKnots.ToString());
            outData.Add(data.Aircraft.VerticalSpeed.TotalKnots.ToString());
            outData.Add(data.Aircraft.Mach.TotalMACH.ToString());
            outData.Add(data.Aircraft.Bank.ToString());
            outData.Add(data.Aircraft.Pitch.ToString());
            outData.Add(data.Aircraft.FuelFlow.TotalKilograms.ToString());
            outData.Add(data.Aircraft.FuelWeight.TotalKilograms.ToString());
            outData.Add(data.Aircraft.Weight.TotalKilograms.ToString());
            outData.Add(data.Aircraft.Heading.ToString());
            outData.Add(data.Aircraft.HasAutopilot.ToString());
            outData.Add(data.Aircraft.AutopilotMaster.ToString());
            outData.Add(data.Aircraft.AutoThrottleMaster.ToString());
            outData.Add(data.Aircraft.GForce.ToString());
            outData.Add(data.Aircraft.IsOverspeed.ToString());
            outData.Add(data.Aircraft.IsStall.ToString());
            outData.Add(data.Aircraft.OnGround.ToString());
            outData.Add(data.Aircraft.BoostActive.ToString());

            outData.Add(data.Weather.WindDirection.ToString());
            outData.Add(data.Weather.WindSpeed.TotalKnots.ToString());
            outData.Add(data.Weather.OAT.Centigrade.ToString());
            outData.Add(data.Weather.DewPoint.Centigrade.ToString());
            outData.Add(data.Weather.CurrentPressure.TotalHectopascals.ToString());
            outData.Add(data.Weather.Visibility.TotalNauticalMiles.ToString());
            outData.Add(data.Weather.CloudBase.TotalFeet.ToString());
            outData.Add(data.Weather.CloudCoverOkta.ToString());
            outData.Add(data.Weather.Headwind.TotalKnots.ToString());
            outData.Add(data.Weather.SurfaceGusts.TotalKnots.ToString());
            outData.Add(data.Weather.SurfaceTurbulence.ToString());

            output.Add(string.Join(",", outData.ToArray()));

        }

        public void SaveLog()
        {
            File.WriteAllLines(logFile, output.ToArray());
        }

        private string OutputHeader()
            => "Date/Time (UTC),Sim Date/Time (UTC),Sim Date/Time (Local),Season,TimeOfDay,SimRate,AirportNameDisplayCount,IsCrashed,IsPaused,IsReady," +
                "IsSlew,Latitude,Longitude,GroundAlt,TrueAlt,PressureAlt,TAS,Groundspeed,IAS,Barber Pole Speed,VS,Mach,Bank,Pitch,FuelFlow(kgs),FuelWeight(kgs)," +
                "GrossWeight(kgs),Heading(True),HasAP,APMaster,ATMaster,GForce,Overspeed,Stall,OnGround,BoostActive,WindDirection,WindSpeed,OAT,DewPoint,Pressure(hPa)," +
                "Visibility,CloudBase,CloudCoverOkta,Headwind,SurfaceGusts,SurfaceTurb";
        
    }
}
