using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.Duenna.Rules;
using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Units;

namespace EW.Duenna.States
{
    internal class BatonRunningState : State
    {

        private const int BANK_LIMIT = 145;
        
        private bool tookFlight = false;
        private FlightStatus status = FlightStatus.VALID;

        private Velocity maxGS;
        private Velocity maxIAS;
        private Altitude maxAlt;
        private Velocity maxMach;
        private Distance flightDistance;
        private GeoPosition lastPosition;
        private Stopwatch flightTimer;
        private Stopwatch invertedTimer;
        private Stopwatch osTimer;
        private int osCount;
        private int invertedCount;


        private IRule[] rules = new IRule[]
        {
            new AircraftChangedRule(),
            new AircraftConfigRule(),
            new AirportNameDisplayRule(),
            new JumpedRule(),
            new OverspeedRule(),
            new RefuelledRule(),
            new SlewRule(),
            new SimRateRule(),
            new FSINIRule(),
        };


        public BatonRunningState(Baton baton, DuennaConfiguration duennaConfiguration) : base(baton, duennaConfiguration)
        {
            flightDistance = new Distance(0);
            flightTimer = new Stopwatch();
            invertedTimer = new Stopwatch();
            osTimer = new Stopwatch();
        }

        protected override State GetState(SimulatorData data)
        {
            maxGS = FSMath.Max(data.Aircraft.GroundSpeed, maxGS);
            maxIAS = FSMath.Max(data.Aircraft.IndicatedAirspeed, maxIAS);
            maxAlt = FSMath.Max(data.Aircraft.TrueAltitude, maxAlt);
            maxMach = FSMath.Max(data.Aircraft.Mach, maxMach);

            if (lastPosition == null)
                lastPosition = data.Aircraft.Position;

            flightDistance += lastPosition.DistanceTo(data.Aircraft.Position);

            if (!data.Aircraft.OnGround && !tookFlight)
                tookFlight = true;

            if (!data.Aircraft.OnGround && !flightTimer.IsRunning)
                flightTimer.Start();
            else if (data.Aircraft.OnGround && flightTimer.IsRunning)
                flightTimer.Stop();

            if (data.Aircraft.IsOverspeed && !osTimer.IsRunning)
            {
                osTimer.Start();
                osCount++;
            }
            else if (!data.Aircraft.IsOverspeed && osTimer.IsRunning)
                osTimer.Stop();

            if (Math.Abs(data.Aircraft.Bank) > BANK_LIMIT && !invertedTimer.IsRunning)
            {
                invertedTimer.Start();
                invertedCount++;
            }
            else if (Math.Abs(data.Aircraft.Bank) <= BANK_LIMIT && invertedTimer.IsRunning)
                invertedTimer.Stop();

            baton.LogPoint(data);

            foreach (var item in rules)
            {
                var result = item.ProcessRule(data);
                if (!string.IsNullOrWhiteSpace(result.Message))
                    mData.Messages.Add(result.Message);

                if (result.Status > status)
                    status = result.Status;
            }

            mData.MaxAltitude = maxAlt;
            mData.MaxGroundSpeed = maxGS;
            mData.MaxIndicatedAirSpeed = maxIAS;
            mData.MaxMach = maxMach;
            mData.OverSpeed = osTimer.Elapsed;
            mData.Inverted = invertedTimer.Elapsed;
            mData.NumOverspeed = osCount;
            mData.NumInverted = invertedCount;
            
            mData.FlightStatus = status;
            mData.State = DuennaState.BATON_RUNNING;

            if (data.Simulator.IsCrashed)
            {
                EndBaton(data);
                return new CrashedState(baton, configuration);
            }

            if (configuration.AutoBaton && data.Aircraft.OnGround && tookFlight && Convert.ToInt32(data.Aircraft.GroundSpeed.TotalKnots) == 0)
            {
                EndBaton(data);
                return new EndState(baton, configuration);
            }

            return this;
        }

        private void EndBaton(SimulatorData data)
        {
            var airport = Finder.FindClosestAirport(data.Aircraft.Position, data.Simulator.SimulatorVersion, true);

            var eData = new EnrouteData()
            {
                FlightDistance = flightDistance,
                InvertedCount = invertedCount,
                InvertedTime = invertedTimer.Elapsed,
                MaxAlt = maxAlt,
                MaxGS = maxGS,
                MaxIAS = maxIAS,
                MaxMach = maxMach,
                OverspeedCount = osCount,
                OverspeedTime = osTimer.Elapsed,
            };

            baton.EndBaton(data, airport, status, data.Simulator.IsCrashed, eData);

            configuration.ImageBuilder.Build(baton);
            configuration.TextBuilder.Build(baton);
        }
    }
}
