using RecipeClient.Models;
using System;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace RecipeClient.ViewModels
{
    public class ClientViewModel : INotifyPropertyChanged
    {
        private string _ingredients = string.Empty;
        private string _recipeResult = string.Empty;

        private BitmapImage? _dishPhoto;

        private readonly UdpClient _udpClient;
        private readonly IPEndPoint _serverEndPoint;

        public ClientViewModel()
        {
            _udpClient = new UdpClient();
            _serverEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8080);
        }

        public string Ingredients
        {
            get => _ingredients;
            set { _ingredients = value; OnPropertyChanged(); }
        }

        public string RecipeResult
        {
            get => _recipeResult;
            set { _recipeResult = value; OnPropertyChanged(); }
        }

        public BitmapImage? DishPhoto
        {
            get => _dishPhoto;
            set { _dishPhoto = value; OnPropertyChanged(); }
        }

        public async void SendRequest()
        {
            if (string.IsNullOrWhiteSpace(Ingredients)) return;

            try
            {
                byte[] data = Encoding.UTF8.GetBytes(Ingredients);
                await _udpClient.SendAsync(data, data.Length, _serverEndPoint);

                var result = await _udpClient.ReceiveAsync();
                string jsonResponse = Encoding.UTF8.GetString(result.Buffer);

                var recipe = JsonSerializer.Deserialize<RecipeResponse>(jsonResponse);

                if (recipe != null)
                {
                    RecipeResult = recipe.Content;

                    if (recipe.ImageBytes != null && recipe.ImageBytes.Length > 0)
                    {
                        using (var ms = new MemoryStream(recipe.ImageBytes))
                        {
                            var image = new BitmapImage();
                            image.BeginInit();
                            image.CacheOption = BitmapCacheOption.OnLoad;
                            image.StreamSource = ms;
                            image.EndInit();
                            image.Freeze();
                            DishPhoto = image;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                RecipeResult = $"Error: {ex.Message}";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}