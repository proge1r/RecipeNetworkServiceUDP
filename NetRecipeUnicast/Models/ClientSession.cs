using System;

namespace RecipeServer.Models
{
    public class ClientSession
    {
        public string IpAddress { get; set; }
        public DateTime LastActivity { get; set; }
        public int RequestCount { get; set; }
        public DateTime FirstRequestTime { get; set; }

        public ClientSession(string ip)
        {
            IpAddress = ip;
            LastActivity = DateTime.Now;
            FirstRequestTime = DateTime.Now;
            RequestCount = 0;
        }

        public void ResetIfHourPassed()
        {
            if ((DateTime.Now - FirstRequestTime).TotalHours >= 1)
            {
                RequestCount = 0;
                FirstRequestTime = DateTime.Now;
            }
        }
    }
}