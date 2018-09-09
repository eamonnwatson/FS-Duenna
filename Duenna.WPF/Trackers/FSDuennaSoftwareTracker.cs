using EW.Duenna.Enums;
using EW.Duenna.Interfaces;
using EW.FlightSimulator.Common.Data;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Trackers
{
    class FSDuennaSoftwareTracker : ITracker, IVersionChecker
    {
        private const string API_URL = "https://fsduenna.software";
        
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


        public Task SendTrackingPointAsync(FSData data)
        {
            throw new NotImplementedException();
        }

        public Task<string> StartTrackingAsync(FSData data, Airport closest)
        {
            throw new NotImplementedException();
        }

        public Task StopTrackingAsync(FSData data, Airport closest, FlightStatus status)
        {
            throw new NotImplementedException();
        }
    }
}
