using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;
using RecipeServer.Models;

namespace RecipeServer.Services
{
    public class UdpServerListener
    {
        private readonly UdpClient _udpServer;
        private readonly RateLimiter _rateLimiter;
        private readonly int _port = 8080;

        public UdpServerListener()
        {
            _udpServer = new UdpClient(_port);
            _rateLimiter = new RateLimiter();
        }

        public void CleanupClients(int minutes)
        {
            _rateLimiter.CleanupInactive(minutes);
        }

        public async Task StartListening(Action<string> logCallback)
        {
            logCallback?.Invoke($"[SYSTEM] Server listening on port {_port}");

            while (true)
            {
                try
                {
                    var result = await _udpServer.ReceiveAsync();
                    string clientIp = result.RemoteEndPoint.Address.ToString();
                    string requestText = Encoding.UTF8.GetString(result.Buffer);
                    string ingredients = requestText.ToLower();

                    logCallback?.Invoke($"[RECV] Request from {clientIp}: {requestText}");

                    if (!_rateLimiter.IsRequestAllowed(clientIp))
                    {
                        var limitResponse = new RecipeResponse { Content = "Rate limit exceeded! Max 10 per hour." };
                        await SendJsonResponse(limitResponse, result.RemoteEndPoint);
                        logCallback?.Invoke($"[LIMIT] Blocked {clientIp}");
                        continue;
                    }

                    var response = new RecipeResponse { Content = "Recipe not found." };

                    if (ingredients.Contains("tomato"))
                    {
                        response.Content = "Salad: Mix tomatoes with olive oil.";
                        response.RecipeTitle = "Tomato Salad";

                        string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Images", "tomato.jpg");

                        if (File.Exists(imagePath))
                        {
                            byte[] imageData = File.ReadAllBytes(imagePath);

                            if (imageData.Length < 60000)
                            {
                                response.ImageBytes = imageData;
                            }
                            else
                            {
                                logCallback?.Invoke("[WARN] Image too large for UDP packet. Sending text only.");
                            }
                        }
                    }

                    await SendJsonResponse(response, result.RemoteEndPoint);
                    logCallback?.Invoke($"[SENT] Response to {clientIp}");
                }
                catch (Exception ex)
                {
                    logCallback?.Invoke($"[ERROR] {ex.Message}");
                }
            }
        }

        private async Task SendJsonResponse(RecipeResponse response, IPEndPoint endPoint)
        {
            string json = JsonSerializer.Serialize(response);
            byte[] data = Encoding.UTF8.GetBytes(json);
            await _udpServer.SendAsync(data, data.Length, endPoint);
        }
    }
}