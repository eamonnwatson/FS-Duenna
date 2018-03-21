using EW.Duenna.Enums;
using EW.Duenna.Interfaces;
using EW.FlightSimulator.Common.Data;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using EW.Duenna;

namespace Duenna.WPF.Trackers
{
    public class FSDuennaComTracker : ITracker
    {
        private const string SERVER_URL = "http://fs-duenna.com/flights/";
        private const int REALTIMEPOSITION_INTERVAL = 2500;
        private const int TRACKING_INTERVAL = 120;

        private DateTime realtimeposition;
        private DateTime trackingtime;
        private int positionCounter;

        public string Username { get; set; }
        public string Password { get; set; }
        public string EventName { get; set; }
        public string TeamName { get; set; }
        public string EventHash { get; set; }
        public bool RealTimeTracking { get; set; }
        public bool TrackingEnabled { get; set; }
        public Version DuennaVersion { get; set; }
        public bool HasBaton { get; set; }
        public bool ServerPrivate { get; set; }
        public bool DisableAutopilot { get; set; }
        public string Flight_ID { get; private set; }

        public FSDuennaComTracker()
        { }

        public async Task SendTrackingPointAsync(FSData data)
        {
            if (!TrackingEnabled)
                return;

            if (string.IsNullOrWhiteSpace(Flight_ID) || !RealTimeTracking)
                return;
            
            await RealTimePosition(data);

            var dateDiff = DateTime.UtcNow - trackingtime;
            if ((dateDiff).TotalSeconds < TRACKING_INTERVAL)
                return;

            positionCounter++;

            var urlParams = new Dictionary<string, string>()
            {
                { "id", Flight_ID },
                { "loc", data.Aircraft.Position.Long.DecimalDegrees.ToString("0.000000")
                            + "," + data.Aircraft.Position.Lat.DecimalDegrees.ToString("0.000000")
                            + "," + data.Aircraft.TrueAltitude.TotalFeet.ToString("0.000000")
                            + "," + data.Aircraft.Heading.ToString("0.000000")
                            + "," + data.Aircraft.VerticalSpeed.TotalFPM.ToString("0.000000")
                            + "," + data.Aircraft.IndicatedAirspeed.TotalKnots.ToString("0.000000")
                            + "," + data.Aircraft.GroundSpeed.TotalKnots.ToString("0.000000")
                            + "," + (data.Aircraft.OnGround ? "1" : "0")
                            + "," + data.Aircraft.FuelWeight.TotalPounds.ToString("0.000000")
                            + "," + data.Aircraft.FuelFlow.TotalPounds.ToString("0.000000") },
                { "c", positionCounter.ToString() },
                { "wx", data.Weather.WindSpeed.TotalKnots.ToString("0.000000")
                            + "," + data.Weather.WindDirection.ToString("0.000000") }
            };

            var url = SERVER_URL + "DataFlightTrack.php?";
            url += GetURL(urlParams);

            using (var http = new HttpClient())
            {
                var retVal = await http.GetStringAsync(url);

                if (string.IsNullOrWhiteSpace(retVal))
                    throw new TrackingException("Error with flight tracking");
            }

            trackingtime = DateTime.UtcNow;
        }

        public async Task<string> StartTrackingAsync(FSData data, Airport closest)
        {
            if (!TrackingEnabled)
                return string.Empty;

            if (string.IsNullOrWhiteSpace(Username))
                throw new InvalidOperationException("Username has not been set");

            if (string.IsNullOrWhiteSpace(Password))
                throw new InvalidOperationException("Password has not been set");

            if (string.IsNullOrWhiteSpace(EventName))
                throw new InvalidOperationException("Event Name has not been set");

            if (string.IsNullOrWhiteSpace(TeamName))
                throw new InvalidOperationException("Team Name has not been set");

            if (string.IsNullOrWhiteSpace(EventHash))
                throw new InvalidOperationException("Event Hash has not been set");

            if (DuennaVersion == null)
                throw new InvalidOperationException("Duenna version has not been set");

            if (data == null)
                throw new ArgumentNullException("data");

            var flightID = string.Empty;

            var urlParams = new Dictionary<string, string>()
            {
                { "user", Username },
                { "pass", Password },
                { "t1",  EventName },
                { "t2", TeamName },
                { "event", EventHash },
                { "ac", data.Aircraft.Name },
                { "ver", DuennaVersion.ToString() },
                { "live", RealTimeTracking.ToString() },
                { "loc", data.Aircraft.Position.Long.DecimalDegrees.ToString("0.000000")
                            + "," + data.Aircraft.Position.Lat.DecimalDegrees.ToString("0.000000")
                            + "," + data.Aircraft.TrueAltitude.TotalFeet.ToString("0.000000")
                            + "," + closest.ICAO 
                            + "," + data.Aircraft.Position.DistanceTo(closest.Position).TotalNauticalMiles.ToString("0.000000")
                            + "," + data.Aircraft.FuelWeight.TotalPounds.ToString("0.000000")
                            + "," + data.Aircraft.FuelFlow.TotalPounds.ToString("0.000000") },
                { "info", (ServerPrivate ? "1" : "0") + "," + (DisableAutopilot ? "1" : "0") + "," + (HasBaton ? "1" : "0") },
            };

            var url = SERVER_URL + "DataFlightStart.php?";
            url += GetURL(urlParams);

            using (var http = new HttpClient())
            {
                var retVal = await http.GetStringAsync(url);

                if (!retVal.Contains("<ok>"))
                    throw new TrackingException("Unable to start flight tracking, server response : " + retVal);

                flightID = retVal.Substring(retVal.IndexOf("<ok>") + 4);
                flightID = flightID.Substring(0, flightID.IndexOf("</ok>"));

                Flight_ID = flightID;
            }

            return flightID;
        }

        public async Task StopTrackingAsync(FSData data, Airport closest, FlightStatus status)
        {
            if (!TrackingEnabled)
                return;

            if (string.IsNullOrWhiteSpace(Flight_ID))
                return;

            var urlParams = new Dictionary<string, string>()
            {
                { "id", Flight_ID },
                { "loc", data.Aircraft.Position.Long.DecimalDegrees.ToString("0.000000")
                            + "," + data.Aircraft.Position.Lat.DecimalDegrees.ToString("0.000000")
                            + "," + data.Aircraft.TrueAltitude.TotalFeet.ToString("0.000000")
                            + "," + closest.ICAO
                            + "," + data.Aircraft.Position.DistanceTo(closest.Position).TotalNauticalMiles.ToString("0.000000")
                            + "," + data.Aircraft.FuelWeight.TotalPounds.ToString("0.000000")
                            + "," + data.Aircraft.FuelFlow.TotalPounds.ToString("0.000000") },
            };

            if (data.Simulator.IsCrashed)
                urlParams.Add("state", "crash");
            else
            {
                switch (status)
                {
                    case FlightStatus.VALID:
                        urlParams.Add("state", "ok");
                        break;
                    case FlightStatus.CAUTION:
                    case FlightStatus.INVALID:
                        urlParams.Add("state", "ok/errors");
                        break;
                    case FlightStatus.ABORTED:
                        urlParams.Add("state", "abort");
                        break;
                    default:
                        break;
                }
            }

            var url = SERVER_URL + "DataFlightStop.php?";
            url += GetURL(urlParams);

            using (var http = new HttpClient())
            {
                var retVal = await http.GetStringAsync(url);

                if (!retVal.Contains("<ok>"))
                    throw new TrackingException("Unable to stop flight tracking, server response : " + retVal);

                Flight_ID = string.Empty;
            }

        }

        public async Task<IReadOnlyDictionary<string, string>> GetEvents()
        {
            var events = new Dictionary<string, string>();

            using (var http = new HttpClient())
            {
                var data = await http.GetStringAsync(SERVER_URL + "DataEventList.php");

                var lines = data.Split('\n');
                foreach (var item in lines)
                {
                    item.Replace('\r', '\0');
                    if (item.Contains("EOF"))
                    {
                        var @event = item.Split('\t');
                        if (@event.Count() > 1)
                        {
                            events.Add(@event[0], @event[1]);
                        }
                    }
                }
            }

            return events;
        }

        public async Task<IEnumerable<string>> GetTeams()
        {
            var teams = new List<string>();

            using (var http = new HttpClient())
            {
                var data = await http.GetStringAsync(SERVER_URL + "DataTeamList.php");

                var lines = data.Split('\n');
                foreach (var item in lines)
                {
                    item.Replace('\r', '\0');
                    if (item.Contains("EOF"))
                    {
                        var team = item.Split('\t');
                        if (team.Count() > 1)
                        {
                            teams.Add(team[1]);
                        }
                    }
                }
            }

            return teams;
        }

        public async Task<Tuple<string, string>> CreateEvent(string eventName, bool eventPrivate)
        {
            if (string.IsNullOrWhiteSpace(Username))
                throw new InvalidOperationException("Username has not been set");

            if (string.IsNullOrWhiteSpace(Password))
                throw new InvalidOperationException("Password has not been set");

            var urlParams = new Dictionary<string, string>()
            {
                { "user", Username },
                { "pass", Password },
                { "name", eventName },
                { "private", eventPrivate ? "1" : "0" },
            };

            var url = SERVER_URL + "DataEventCreate.php?";
            url += GetURL(urlParams);

            using (var http = new HttpClient())
            {
                var retVal = await http.GetStringAsync(url);

                if (!retVal.Contains("<loginok>"))
                    throw new TrackingException("Invalid username / password");

                if (!retVal.Contains("<eventok>"))
                    throw new TrackingException("Invalid Event Name");

                var eventURL = retVal.Substring(retVal.IndexOf("<eventurl>") + 10);
                eventURL = eventURL.Substring(0, eventURL.IndexOf("</eventurl>"));

                var eventhash = retVal.Substring(retVal.IndexOf("<eventhash>") + 11);
                eventhash = eventhash.Substring(0, eventhash.IndexOf("</eventhash>"));

                return Tuple.Create(eventhash, eventURL);
            }

        }

        public async Task CreateUser(string username, string password, string email)
        {

            if (string.IsNullOrWhiteSpace(username))
                throw new InvalidOperationException("Username has not been set");

            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("Password has not been set");

            if (string.IsNullOrWhiteSpace(email))
                throw new InvalidOperationException("Email Address has not been set");

            var urlParams = new Dictionary<string, string>()
            {
                { "user", username },
                { "pass", password },
                { "email", email },
            };

            var url = SERVER_URL + "DataUserAdd.php?";
            url += GetURL(urlParams);

            using (var http = new HttpClient())
            {
                var retVal = await http.GetStringAsync(url);

                if (!retVal.Contains("<ok>"))
                    throw new TrackingException("Error Creating User : " + retVal);

                if (string.IsNullOrWhiteSpace(retVal))
                    throw new TrackingException("Error Creating User. No Server Response");

                Username = username;
                Password = password;
            }
        }

        private async Task RealTimePosition(FSData data)
        {
            if ((DateTime.UtcNow - realtimeposition).TotalMilliseconds < REALTIMEPOSITION_INTERVAL)
                return;

            var urlParams = new Dictionary<string, string>()
            {
                { "id", Flight_ID },
                { "loc", data.Aircraft.Position.Long.DecimalDegrees.ToString("0.000000")
                            + "," + data.Aircraft.Position.Lat.DecimalDegrees.ToString("0.000000")
                            + "," + data.Aircraft.TrueAltitude.TotalFeet.ToString("0.000000")
                            + "," + data.Aircraft.Heading.ToString("0.000000")
                            + "," + data.Aircraft.VerticalSpeed.TotalFPM.ToString("0.000000")
                            + "," + data.Aircraft.IndicatedAirspeed.TotalKnots.ToString("0.000000")
                            + "," + data.Aircraft.GroundSpeed.TotalKnots.ToString("0.000000")
                            + "," + (data.Aircraft.OnGround ? "1" : "0")
                            + "," + data.Aircraft.Pitch
                            + "," + data.Aircraft.Bank }
            };

            var url = "http://live.fs-duenna.com/track/PositionUpdate.php?";

            url += GetURL(urlParams);

            using (var http = new HttpClient())
            {
                var retVal = await http.GetStringAsync(url);

                if (string.IsNullOrWhiteSpace(retVal))
                    throw new TrackingException("Error Logging RealTime Position");

            }

            realtimeposition = DateTime.UtcNow;
        }

        private string GetURL(IDictionary<string, string> parameters)
        {
            var url = string.Empty;

            foreach (var item in parameters)
            {
                url += item.Key + "=" + WebUtility.UrlEncode(item.Value) + "&";
            }

            return url.TrimEnd('&');
        }
    }
}
