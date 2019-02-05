using EW.Duenna;
using EW.Duenna.Enums;
using EW.Duenna.Interfaces;
using EW.FlightSimulator.Common;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using RestSharp;
using RestSharp.Deserializers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Duenna.WPF.Trackers
{
    public class FSDuennaSoftwareTracker : ITracker, IVersionChecker
    {
        private const string API_URL = "https://fsduenna.software";
        private const string SERVER_URL = "http://api.fsduenna.software";
        private const int TRACKING_INTERVAL = 60;

        private int syncObject;
        private bool trackingStarted;
        private ILogger logger = NullLogger.Instance;
        private int numErrors;
        private DateTime trackingtime;
        private string startingICAO;
        private DateTime startingTime;

        public string Username { get; set; }
        public string EventName { get; set; }
        public bool TrackingEnabled { get; set; }
        public string TeamName { get; set; }
        public bool HasBaton { get; set; }
        public string Flight_ID { get; private set; }

        public void AddLogger(ILogger log)
            => logger = log;

        public Version CheckVersion()
        {
            var client = new RestClient(API_URL);
            var request = new RestRequest("version.html", Method.GET);
            var response = client.Execute(request);

            var ver = response.Content.Trim(new char[] { '\uFEFF', '\u200B' });

            if (response.ErrorException != null)
                throw response.ErrorException;


           return new Version(ver);
        }

        public async Task SendTrackingPointAsync(FSData data)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");

            int sync = Interlocked.CompareExchange(ref syncObject, 1, 0);
            if (sync != 0)
                return;

            try
            {
                if (string.IsNullOrWhiteSpace(Flight_ID) || !trackingStarted)
                    return;

                var dateDiff = DateTime.UtcNow - trackingtime;
                if ((dateDiff).TotalSeconds < TRACKING_INTERVAL)
                    return;

                trackingtime = DateTime.UtcNow;

                var url = SERVER_URL + "/submit_tracking";

                logger.Log("URL : " + url, true);

                var client = new RestClient(url);
                var request = new RestRequest(Method.POST);
                request.AddParameter("fid", Flight_ID);
                request.AddParameter("lo", data.Aircraft.Position.Long.DecimalDegrees.ToString("0.000000"));
                request.AddParameter("la", data.Aircraft.Position.Lat.DecimalDegrees.ToString("0.000000"));
                request.AddParameter("a", data.Aircraft.TrueAltitude.TotalFeet.ToString("0.000000"));
                request.AddParameter("h", data.Aircraft.Heading.ToString("0.0"));
                request.AddParameter("gs", data.Aircraft.GroundSpeed.TotalKnots.ToString("0.0"));
                request.AddParameter("m", data.Aircraft.Mach.TotalMACH.ToString("0.000"));
                request.AddParameter("n", Username);
                request.AddParameter("t", TeamName);
                request.AddParameter("e", EventName);
                request.AddParameter("ac", data.Aircraft.Name);
                request.AddParameter("i", startingICAO);
                request.AddParameter("b", HasBaton ? "True" : "False");
                request.AddParameter("s", startingTime.ToString("yyyy-MM-dd HH:mm:ss"));

                var response = await client.ExecuteTaskAsync(request);
                if (response.ErrorException != null)
                    throw response.ErrorException;

                var deSerial = new JsonDeserializer();

                var retVal = deSerial.Deserialize<Dictionary<string, string>>(response);

                var status = retVal["status"];
                var msg = retVal["msg"];

                if (status != "Success")
                    throw new TrackingException("Error with flight tracking");


                logger.Log("fsduenna.software 1 Minute Tracking Sent", true);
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

                if (string.IsNullOrWhiteSpace(Username) ||
                    string.IsNullOrWhiteSpace(TeamName) ||
                    string.IsNullOrWhiteSpace(EventName))
                    return string.Empty;

                if (!TrackingEnabled)
                    return string.Empty;

                if (data == null)
                    throw new ArgumentNullException("data");

                var flightID = string.Empty;

                var url = SERVER_URL + "/tracking_start";

                logger.Log("URL : " + url, true);

                var client = new RestClient(url);
                var request = new RestRequest(Method.POST);
                request.AddParameter("lo", data.Aircraft.Position.Long.DecimalDegrees.ToString("0.000000"));
                request.AddParameter("la", data.Aircraft.Position.Lat.DecimalDegrees.ToString("0.000000"));
                request.AddParameter("a", data.Aircraft.TrueAltitude.TotalFeet.ToString("0.000000"));
                request.AddParameter("h", data.Aircraft.Heading.ToString("0.0") );
                request.AddParameter("gs", data.Aircraft.GroundSpeed.TotalKnots.ToString("0.0") );
                request.AddParameter("m", data.Aircraft.Mach.TotalMACH.ToString("0.000") );
                request.AddParameter("n", Username );
                request.AddParameter("t", TeamName );
                request.AddParameter("e", EventName );
                request.AddParameter("ac", data.Aircraft.Name );
                request.AddParameter("i", closest.ICAO );
                request.AddParameter("b", HasBaton ? "True" : "False" );

                startingICAO = closest.ICAO;
                startingTime = DateTime.UtcNow;

                var response = await client.ExecuteTaskAsync(request);
                if (response.ErrorException != null)
                    throw response.ErrorException;

                var deSerial = new JsonDeserializer();

                var retVal = deSerial.Deserialize<Dictionary<string, string>>(response);

                var status = retVal["status"];
                var msg = retVal["msg"];

                if (status == "Success")
                    flightID = retVal["fid"];
                else
                    throw new TrackingException("Unable to start flight tracking, server response : " + msg);

                Flight_ID = flightID;

                logger.Log("Starting fsduenna.software Tracking : " + Flight_ID, true);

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
            if (string.IsNullOrWhiteSpace(Flight_ID) || !trackingStarted)
                return;

            trackingStarted = false;

            try
            {
                var counter = 0;

                while (Interlocked.CompareExchange(ref syncObject, 1, 0) != 0)
                {
                    await Task.Delay(1);
                    if (counter++ >= 10000)
                        return;
                }

                var url = SERVER_URL + "/tracking_stop";

                logger.Log("URL : " + url, true);

                var client = new RestClient(url);
                var request = new RestRequest(Method.POST);
                request.AddParameter("fid", Flight_ID);

                var response = await client.ExecuteTaskAsync(request);
                if (response.ErrorException != null)
                    throw response.ErrorException;

                var deSerial = new JsonDeserializer();

                var retVal = deSerial.Deserialize<Dictionary<string, string>>(response);

                var retStatus = retVal["status"];
                var msg = retVal["msg"];

                if (retStatus != "Success")
                    throw new TrackingException("Unable to stop flight tracking, server response : " + msg);

                logger.Log("Ending fsduenna.software Tracking", true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex);
            }
        }

    }
}
