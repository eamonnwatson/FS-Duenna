using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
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
    sealed class BatonRunningState : State
    {

        private const int BANK_LIMIT = 145;
        
        private bool tookFlight = false;
        private FlightStatus status = FlightStatus.VALID;

        private double maxGs;
        private double minGs;
        private Velocity maxGS;
        private Velocity maxIAS;
        private Altitude maxAlt;
        private Velocity maxMach;
        private Distance flightDistance;
        private GeoPosition lastPosition;
        private Stopwatch flightTimer;
        private Stopwatch invertedTimer;
        private Stopwatch osTimer;
        private Stopwatch machTimer;

        private int osCount;
        private int invertedCount;


        private IRule[] rules = new IRule[]
        {
            new AircraftChangedRule(),
            new AirportNameDisplayRule(),
            new FSINIChangedRule(),
            new JumpedRule(),
            new OverspeedRule(),
            new RefuelledRule(),
            new SlewRule(),
            new SimRateRule(),
        };

        public BatonRunningState(StateConstructorData data) : base(data)
        {
            flightDistance = new Distance(0);
            flightTimer = new Stopwatch();
            invertedTimer = new Stopwatch();
            osTimer = new Stopwatch();
            machTimer = new Stopwatch();
        }

        protected override State GetState(FSData data)
        {
            // Updates Maximum values
            maxGS = FSMath.Max(data.Aircraft.GroundSpeed, maxGS);
            maxIAS = FSMath.Max(data.Aircraft.IndicatedAirspeed, maxIAS);
            maxAlt = FSMath.Max(data.Aircraft.TrueAltitude, maxAlt);
            maxMach = FSMath.Max(data.Aircraft.Mach, maxMach);
            maxGs = Math.Max(data.Aircraft.GForce, maxGs);
            minGs = Math.Min(data.Aircraft.GForce, minGs);

            // updates distance flown (baton moved)
            if (lastPosition != default(GeoPosition))
                flightDistance += lastPosition.DistanceTo(data.Aircraft.Position);

            // updates last position for next go around
            lastPosition = data.Aircraft.Position;

            // flag to determine if plane ever left the ground
            // used for automatic baton drop
            if (!data.Aircraft.OnGround && !tookFlight)
                tookFlight = true;

            // Flight timer triggers only while plane is in the air
            if (!data.Aircraft.OnGround && !flightTimer.IsRunning)
                flightTimer.Start();
            else if (data.Aircraft.OnGround && flightTimer.IsRunning)
                flightTimer.Stop();

            // Overspeed timer and counter if airplane exceeds Vmo
            if (data.Aircraft.IsOverspeed && !osTimer.IsRunning)
            {
                osTimer.Start();
                osCount++;
            }
            else if (!data.Aircraft.IsOverspeed && osTimer.IsRunning)
                osTimer.Stop();

            // MachTimer when airplane exceeds M1.00
            if (data.Aircraft.Mach.TotalMACH >= 1 && !machTimer.IsRunning)
                machTimer.Start();
            else if (data.Aircraft.Mach.TotalMACH < 1 && machTimer.IsRunning)
                machTimer.Stop();

            // Inverted timer and counter if airplane exceeds bank limit
            if (Math.Abs(data.Aircraft.Bank) > BANK_LIMIT && !invertedTimer.IsRunning)
            {
                invertedTimer.Start();
                invertedCount++;
            }
            else if (Math.Abs(data.Aircraft.Bank) <= BANK_LIMIT && invertedTimer.IsRunning)
                invertedTimer.Stop();
            
            // process rules
            foreach (var item in rules)
            {
                var result = item.ProcessRule(data);
                if (!string.IsNullOrWhiteSpace(result.Message))
                    outputMonitorData.Messages.Add(result.Message);

                // will only change status if the new status is worse than previous
                if (result.Status > status)
                    status = result.Status;

                if (!string.IsNullOrEmpty(result.BatonMessage))
                    baton.LogError(data, result.BatonMessage);
            }

            if (configuration.DisableAutopilot && data.Aircraft.AutopilotMaster)
            {
                data.SimConnector.SetAutopilot(false);
                baton.LogError(data, "Autopilot Switched On");
            }
                

            if (configuration.DisableAutopilot && data.Aircraft.AutoThrottleMaster)
            {
                data.SimConnector.SetAutopilot(false);
                baton.LogError(data, "AutoThrottle Switched On");
            }

            // update monitor data
            outputMonitorData.MaxAltitude = maxAlt;
            outputMonitorData.MaxGroundSpeed = maxGS;
            outputMonitorData.MaxIndicatedAirSpeed = maxIAS;
            outputMonitorData.MaxMach = maxMach;
            outputMonitorData.OverSpeed = osTimer.Elapsed;
            outputMonitorData.Inverted = invertedTimer.Elapsed;
            outputMonitorData.NumOverspeed = osCount;
            outputMonitorData.NumInverted = invertedCount;
            outputMonitorData.Mach = machTimer.Elapsed;
            
            outputMonitorData.FlightStatus = status;
            outputMonitorData.State = DuennaState.BATON_RUNNING;

            // Log Point
            baton.LogPoint(data);

            // airplane has crashed (end baton and change state)
            if (data.Simulator.IsCrashed)
            {
                EndBaton(data);
                return new CrashedState(new StateConstructorData() { Baton = baton, DuennaConfiguration = configuration, ValidationMethod = triggerValidation });
            }

            // autobaton is armed, airplane is on the ground, it did take flight and it no longer moving, baton can be safely dropped
            if (configuration.AutoBaton && data.Aircraft.OnGround && tookFlight && data.Aircraft.GroundSpeed.TotalKnots == 0)
            {
                EndBaton(data);
                return new EndState(new StateConstructorData() { Baton = baton, DuennaConfiguration = configuration, ValidationMethod = triggerValidation });
            }

            //Drop baton based on Drop baton button press
            if (stop)
            {
                stop = false;

                // if airplane is on the ground and not moving this hasn't been aborted otherwise its an aborted flight (Fails)
                if (data.Aircraft.OnGround && data.Aircraft.GroundSpeed.TotalKnots == 0)
                    EndBaton(data);
                else
                    EndBaton(data, true);

                return new EndState(new StateConstructorData() { Baton = baton, DuennaConfiguration = configuration, ValidationMethod = triggerValidation });
            }

            return this;
        }

        private void EndBaton(FSData data, bool aborted = false)
        {
            // force a current closest airport
            var airport = Finder.FindClosestAirport(data.Aircraft.Position, data.Simulator.SimulatorVersion, true);

            if (data.Simulator.IsCrashed)
                baton.LogError(data, $"Aircraft Crashed {data.Aircraft.Position.DistanceTo(airport.Position).TotalNauticalMiles:N1}nm {data.Aircraft.Position.DirectionFrom(airport.Position)} of {airport.ICAO}");

            // updates the baton's enroute data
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
                FlightTime = flightTimer.Elapsed,
                MachTime = machTimer.Elapsed,
                MaxGs = maxGs,
                MinGs = minGs,
            };

            // end the baton
            baton.EndBaton(data, airport, status, data.Simulator.IsCrashed, aborted, eData);
            data.SimConnector.DisplayMessage("Baton Dropped", 5);

            CreateValidationImages();
           
        }

        public void SimCrashed()
        {
            status = FlightStatus.INVALID;
            EndBaton(lastFSData);
        }
    }
}
