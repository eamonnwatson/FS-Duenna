using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace EW.Duenna
{
    sealed class InternetDateTime
    {
        public enum DateTimeType
        {
            SYSTEM,
            INTERNET
        }
        public DateTime NetDateTime { get; private set; }
        public DateTime SystemDateTime { get; private set; }
        public DateTimeType Type { get; private set; }
        public string Status { get; private set; }

        public static InternetDateTime GetNTPTime()
        {
            return GetNTPTimeAsync().Result;
        }

        public static async Task<InternetDateTime> GetNTPTimeAsync()
        {
            const string myNTPServer = "pool.ntp.org";
            InternetDateTime networkTime = new InternetDateTime();

            // NTP message size - 16 bytes of the digest (RFC 2030)
            var myNTPDataArray = new byte[48];

            //Setting the Leap Indicator, Version Number and Mode values
            myNTPDataArray[0] = 0x1B; //LI = 0 (no warning), VN = 3 (IPv4 only), Mode = 3 (Client Mode)

            try
            {
                var myAddresses = Dns.GetHostEntry(myNTPServer).AddressList;

                //The UDP port number assigned to NTP is 123
                var myIPEndPoint = new IPEndPoint(myAddresses[0], 123);
                //NTP uses UDP
                using (var mySocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
                {
                    await Task.Run(() =>
                    {
                        mySocket.Connect(myIPEndPoint);

                        //Stops code hang if NTP is blocked
                        mySocket.ReceiveTimeout = 3000;
                        
                        mySocket.Send(myNTPDataArray);
                        mySocket.Receive(myNTPDataArray);
                    });

                    mySocket.Close();
                }

                networkTime = ParseNetworkTime(myNTPDataArray);
            }
            catch (Exception ex)
            {
                networkTime = GetSystemTime();
                networkTime.SystemDateTime = DateTime.UtcNow;
                networkTime.Status = "An Error Occured while communicating with ntp.org. Error: " + ex.Message;
            }

            return networkTime;
        }

        // Private Methods

        private static InternetDateTime ParseNetworkTime(byte[] TheByteArray)
        {
            InternetDateTime networkTime = new InternetDateTime();
            //Offset to get to the "Transmit Timestamp" field (time at which the reply 
            //departed the server for the client, in 64-bit timestamp format."
            const byte serverReplyTime = 40;

            //Get the seconds part
            ulong intPart = BitConverter.ToUInt32(TheByteArray, serverReplyTime);

            //Get the seconds fraction
            ulong fractPart = BitConverter.ToUInt32(TheByteArray, serverReplyTime + 4);

            //Convert From big-endian to little-endian
            intPart = SwapEndianness(intPart);
            fractPart = SwapEndianness(fractPart);

            var TheMilliseconds = (intPart * 1000) + ((fractPart * 1000) / 0x100000000L);

            //**UTC** time
            networkTime.NetDateTime = (new DateTime(1900, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc)).AddMilliseconds((long)TheMilliseconds);
            networkTime.SystemDateTime = DateTime.UtcNow;
            networkTime.Type = DateTimeType.INTERNET;

            //Adapt for empty ByteArray
            if (DateTime.Equals(networkTime.NetDateTime, new DateTime(1900, 1, 1)))
            {
                networkTime.NetDateTime = DateTime.UtcNow;
                networkTime.SystemDateTime = DateTime.UtcNow;
                networkTime.Type = DateTimeType.SYSTEM;
                networkTime.Status = "ntp.org returned a blank";
            }

            return networkTime;
        }

        // stackoverflow.com/a/3294698/162671
        private static uint SwapEndianness(ulong x)
            => (uint)(((x & 0x000000ff) << 24) + ((x & 0x0000ff00) << 8) +
                      ((x & 0x00ff0000) >> 8) + ((x & 0xff000000) >> 24));

        private static InternetDateTime GetSystemTime()
            => new InternetDateTime() { NetDateTime = DateTime.UtcNow, Type = DateTimeType.SYSTEM };

        public override string ToString()
            => $"({Type}) {NetDateTime}"; 
    }
}
