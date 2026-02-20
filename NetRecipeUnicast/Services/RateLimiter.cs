using System.Collections.Generic;
using RecipeServer.Models;
using System.Linq;
using System;

namespace RecipeServer.Services
{
    public class RateLimiter
    {
        private readonly Dictionary<string, ClientSession> _sessions = new();
        private const int MaxRequestsPerHour = 10;

        public bool IsRequestAllowed(string clientIp)
        {
            if (!_sessions.ContainsKey(clientIp))
                _sessions[clientIp] = new ClientSession(clientIp);

            var session = _sessions[clientIp];
            session.ResetIfHourPassed();

            if (session.RequestCount >= MaxRequestsPerHour)
                return false;

            session.RequestCount++;
            session.LastActivity = DateTime.Now;
            return true;
        }

        public void CleanupInactive(int minutes)
        {
            var now = DateTime.Now;
            var inactiveClients = _sessions.Where(c => (now - c.Value.LastActivity).TotalMinutes > minutes)
                                          .Select(c => c.Key)
                                          .ToList();

            foreach (var clientIp in inactiveClients)
            {
                _sessions.Remove(clientIp);
            }
        }
    }
}