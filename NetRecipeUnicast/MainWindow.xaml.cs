using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;
using System.Threading.Tasks;
using RecipeServer.Services;

namespace RecipeServer
{
    public partial class MainWindow : Window
    {
        private UdpServerListener? _server;

        public ObservableCollection<string> ServerLogs { get; set; } = new ObservableCollection<string>();

        public MainWindow()
        {
            InitializeComponent();

            LogListBox.ItemsSource = ServerLogs;

            StartServer();
            StartCleanupTimer();
        }

        private void StartServer()
        {
            try
            {
                _server = new UdpServerListener();

                Task.Run(async () =>
                {
                    if (_server != null)
                    {
                        await _server.StartListening(message =>
                        {
                            Dispatcher.Invoke(() =>
                            {
                                ServerLogs.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {message}");
                                Logger.Log(message);
                            });
                        });
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start server: {ex.Message}");
            }
        }

        private void StartCleanupTimer()
        {
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMinutes(1);
            timer.Tick += (s, e) =>
            {
                _server?.CleanupClients(10);

                ServerLogs.Insert(0, $"[{DateTime.Now:HH:mm:ss}] System: Cleaned up inactive clients.");
            };
            timer.Start();
        }

        private void ClearLogs_Click(object sender, RoutedEventArgs e)
        {
            ServerLogs.Clear();
        }

        private void StopServer_Click(object sender, RoutedEventArgs e)
        {
            if (StatusText != null)
            {
                StatusText.Text = "Stopped";
                StatusText.Foreground = System.Windows.Media.Brushes.Red;
            }
            Logger.Log("Server manually stopped.");
        }
    }
}