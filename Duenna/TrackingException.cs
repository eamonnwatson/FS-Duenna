using System;

namespace EW.Duenna
{

    [Serializable]
    public class TrackingException : Exception
    {
        public TrackingException() { }
        public TrackingException(string message) : base(message) { }
        public TrackingException(string message, Exception inner) : base(message, inner) { }
        protected TrackingException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
    }
}
