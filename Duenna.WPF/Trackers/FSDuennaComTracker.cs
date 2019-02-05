using EW.Duenna;
using EW.Duenna.Enums;
using EW.Duenna.Interfaces;
using EW.FlightSimulator.Common;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Duenna.WPF.Trackers
{
    public class FSDuennaComTracker : ITracker
    {
        public class DuennaEvent
        {
            public string Hash { get; set; }
            public string Name { get; set; }
            public string URL { get; set; }
        }

        private const string SERVER_URL = "http://fs-duenna.com/flights/";
        private const int REALTIMEPOSITION_INTERVAL = 4500;
        private const int TRACKING_INTERVAL = 120;

        private DateTime realtimeposition;
        private DateTime trackingtime;
        private int positionCounter;
        private ILogger logger = NullLogger.Instance;
        private int syncObject;
        private bool trackingStarted;
        private int numErrors;

        public string Username { get; set; }
        public string Password { get; set; }
        public string EventName { get; set; }
        public string TeamName { get; set; }
        public string EventHash { get; set; }
        public bool TrackingEnabled { get; set; }
        public Version DuennaVersion { get; set; }
        public bool HasBaton { get; set; }
        public bool ServerPrivate { get; set; }
        public bool DisableAutopilot { get; set; }
        public string Flight_ID { get; private set; }

        public FSDuennaComTracker()
        { }

        public void AddLogger(ILogger log)
            => logger = log;

        public async Task SendTrackingPointAsync(FSData data)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");

            int sync = Interlocked.CompareExchange(ref syncObject, 1, 0);
            if (sync != 0)
                return;

            try
            {
                if (string.IsNullOrWhiteSpace(Flight_ID) || !TrackingEnabled || !trackingStarted)
                    return;

                await RealTimePosition(data);

                var dateDiff = DateTime.UtcNow - trackingtime;
                if ((dateDiff).TotalSeconds < TRACKING_INTERVAL)
                    return;

                trackingtime = DateTime.UtcNow;

                positionCounter++;

                var rnd = new Random();
                var rndNum = rnd.Next(10);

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

                logger.Log("URL : " + url, true);

                using (var http = new HttpClient())
                {
                    var retVal = await http.GetStringAsync(url);

                    if (string.IsNullOrWhiteSpace(retVal))
                        throw new TrackingException("Error with flight tracking");
                }

                logger.Log("FS-Duenna.Com 2 Minute Tracking Sent", true);
                numErrors = 0;
            }
            catch (Exception ex)
            {
                if (numErrors == 0)
                    logger.LogError(ex);

                numErrors++;
                if (numErrors >= 25)
                {
                    logger.Log(">= 25 Tracking Errors, ending tracking");
                    trackingStarted = false;
                }
            }
            finally
            {
                syncObject = 0;
            }

        }

        public async Task<string> StartTrackingAsync(FSData data, Airport closest)
        {
            syncObject = 1;

            try
            {
                Flight_ID = string.Empty;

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
                    { "ver", GetVersion(DuennaVersion) },
                    { "live", "true" },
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

                logger.Log("URL : " + url, true);

                using (var http = new HttpClient())
                {
                    var retVal = await http.GetStringAsync(url);

                    if (!retVal.Contains("<ok>"))
                        throw new TrackingException("Unable to start flight tracking, server response : " + retVal);

                    flightID = retVal.Substring(retVal.IndexOf("<ok>") + 4);
                    flightID = flightID.Substring(0, flightID.IndexOf("</ok>"));

                    Flight_ID = flightID;
                }

                logger.Log("Starting FS-Duenna.Com Tracking : " + Flight_ID, true);

                trackingStarted = true;
                return flightID;

            }
            catch (Exception ex)
            {
                logger.LogError(ex);
                Flight_ID = string.Empty;
                return string.Empty;
            }
            finally
            {
                syncObject = 0;
            }
            
        }

        public async Task StopTrackingAsync(FSData data, Airport closest, FlightStatus status)
        {

            if (string.IsNullOrWhiteSpace(Flight_ID) || !TrackingEnabled || !trackingStarted)
                return;

            trackingStarted = false;

            try
            {
                trackingtime = DateTime.UtcNow.AddSeconds(-(TRACKING_INTERVAL + 5));

                await SendTrackingPointAsync(data);

                var counter = 0;

                while (Interlocked.CompareExchange(ref syncObject, 1, 0) != 0)
                {
                    await Task.Delay(1);
                    if (counter++ >= 10000)
                        return;
                }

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

                logger.Log("URL : " + url, true);

                using (var http = new HttpClient())
                {
                    var retVal = await http.GetStringAsync(url);

                    if (!retVal.Contains("<ok>"))
                        throw new TrackingException("Unable to stop flight tracking, server response : " + retVal);

                }

                logger.Log("Ending FS-Duenna.Com Tracking", true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex);
            }
        }

        public async Task<IReadOnlyCollection<DuennaEvent>> GetEvents()
        {
            logger.Log("Getting fs-duenna.com events", true);

            var events = new List<DuennaEvent>();

            using (var http = new HttpClient())
            {
                var data = await http.GetStringAsync(SERVER_URL + "DataEventList.php");

                var lines = data.Split('\n');
                foreach (var item in lines)
                {
                    item.Replace('\r', '\0');
                    if (!item.Contains("EOF"))
                    {
                        var @event = item.Split('\t');
                        if (@event.Count() > 1)
                        {
                            events.Add(new DuennaEvent() { Hash = @event[0], Name = @event[1] });
                        }
                    }
                }
            }

            return events;
        }

        public async Task<IEnumerable<string>> GetTeams()
        {
            logger.Log("Getting fs-duenna.com teams", true);

            var teams = new List<string>();

            using (var http = new HttpClient())
            {
                var data = await http.GetStringAsync(SERVER_URL + "DataTeamList.php");

                var lines = data.Split('\n');
                foreach (var item in lines)
                {
                    item.Replace('\r', '\0');
                    if (!item.Contains("EOF"))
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

        public async Task<DuennaEvent> CreateEvent(string eventName, bool eventPrivate)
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

                EventHash = eventhash;
                EventName = eventName;

                return new DuennaEvent() { Hash = eventhash, Name = eventName, URL = eventURL };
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

            logger.Log("URL : " + url, true);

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

        public async Task<bool> ValidateSettings(string username, string password, string eventhash, Version version)
        {
            logger.Log("Sending fs-duenna.com validation", true);
            var urlParams = new Dictionary<string, string>()
            {
                { "user", username },
                { "pass", password },
                { "event", eventhash },
                { "version", GetVersion(version) },
            };

            var url = SERVER_URL + "DataValidateAll.php?";
            url += GetURL(urlParams);

            logger.Log("URL : " + url, true);

            using (var http = new HttpClient())
            {
                var retVal = await http.GetStringAsync(url);

                if (string.IsNullOrEmpty(retVal))
                    throw new TrackingException("Error Validating Data, No Server Response");

                if (retVal.Contains("<loginfail>"))
                    throw new TrackingException("Login information invalid");

                if (!retVal.Contains("<eventok>"))
                    throw new TrackingException("Selected Event is no longer valid");

                if (!retVal.Contains("<clientok>"))
                    throw new TrackingException("Duenna version is invalid for tracking");

                return true;
            }
        }

        public string UpdateTextOutput(string output)
        {
            if (string.IsNullOrWhiteSpace(Flight_ID) || !TrackingEnabled)
                return output.Replace("@TRACKINGDATA@", string.Empty);

            var sb = new StringBuilder();
            sb.AppendLine("");
            sb.AppendLine("Online Tracking Data:");
            sb.AppendLine($"  User :       {Username}");
            sb.AppendLine($"  Team :       {TeamName}");
            sb.AppendLine($"  Event :      {EventName}");
            sb.AppendLine($"  Flight URL : http://fs-duenna.com/flights/ShowFlight.php?flight={Flight_ID}" );

            return output.Replace("@TRACKINGDATA@", sb.ToString());
        }

        public Image UpdateImageOutput(Image image)
        {
            if (string.IsNullOrWhiteSpace(Flight_ID) || !TrackingEnabled)
                return image;

            var valueFont = new Font("Microsoft Sans Serif", 11, FontStyle.Regular, GraphicsUnit.Pixel);
            var foreground = Brushes.Black;

            using (var graphics = Graphics.FromImage(image))
            {
                graphics.DrawString("User:", valueFont, foreground, 266, 399);
                graphics.DrawString("Event:", valueFont, foreground, 266, 411);
                graphics.DrawString($"{Username} / {TeamName}", valueFont, foreground, 350, 399);
                graphics.DrawString(EventName, valueFont, foreground, 350, 411);
            }

            return image;

        }

        public async Task SendTextOutput(string output)
        {
            if (string.IsNullOrWhiteSpace(Flight_ID) || !TrackingEnabled)
                return;

            try
            {
                var url = SERVER_URL + "DataUpload.php?type=txt&id=" + Flight_ID;
                await TrackerUpload.Upload(url, new UploadFile(GenerateStreamFromString(output), null, $"flightlog_{DateTime.UtcNow:yyyyMMddHHmmss}.txt", "text/plain"));
                logger.Log("Tracking Text has been sent", true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex);
            }
        }

        public async Task SendImageOutput(Image image)
        {
            if (string.IsNullOrWhiteSpace(Flight_ID) || !TrackingEnabled)
                return;

            try
            {
                var url = SERVER_URL + "DataUpload.php?type=jpg&id=" + Flight_ID;
                await TrackerUpload.Upload(url, new UploadFile(GenerateStreamFromImage(image), null, $"flightlog_{DateTime.UtcNow:yyyyMMddHHmmss}.png", "image/png"));
                logger.Log("Tracking Image has been sent", true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex);
            }
        }

        private string GetVersion(Version version)
            => $"v.{version.Major}.{version.Minor}.{version.Build} R{(version.Revision < 130 ? 130 : version.Revision)}";
        
        private async Task RealTimePosition(FSData data)
        {
            if ((DateTime.UtcNow - realtimeposition).TotalMilliseconds < REALTIMEPOSITION_INTERVAL)
                return;

            realtimeposition = DateTime.UtcNow;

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

            logger.Log("FS-Duenna.Com Realtime Position Sent", true);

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

        private Stream GenerateStreamFromString(string s)
        {
            var stream = new MemoryStream();
            var writer = new StreamWriter(stream);
            writer.Write(s);
            writer.Flush();
            stream.Position = 0;
            return stream;
        }
        
        private Stream GenerateStreamFromImage(Image image)
        {
            var stream = new MemoryStream();
            image.Save(stream, ImageFormat.Png);
            stream.Position = 0;
            return stream;
        }
    }
}
