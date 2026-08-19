using EHG_CS.Core.Logic;
using EHG_CS.Core.Models;
using EHG_CS.Windows.Services;
using H.NotifyIcon.Core;
using Hardcodet.Wpf.TaskbarNotification;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

namespace EHG_CS.Windows
{
    public partial class MainWindow : Window
    {
        private WindowsAudioService _audioService;
        private SettingsManager _settingsManager;
        private DispatcherTimer _timer;

        public MainWindow()
        {
            InitializeComponent();

            _audioService = new WindowsAudioService();
            _settingsManager = new SettingsManager();

            _settingsManager.Load();

            CheckForNewDevices();

            // intercetar botao X para apenas esconder a janela
            this.Closing += (s, e) =>
            {
                e.Cancel = true;
                this.Hide();
            };

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(50);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void CheckForNewDevices()
        {
            var activeDevices = _audioService.GetActiveAudioDevices();
            bool foundNew = false;
            string lastNewDeviceName = "";

            foreach (var device in activeDevices)
            {
                var existingDevice = _settingsManager.CurrentSettings.Devices.FirstOrDefault(d => d.Id == device.Id);

                if (existingDevice == null)
                {
                    // Assume dispositivo In-ear. Pode posteriormente ser usado regex ao nome para tentar definir o tipo.
                    device.Type = DeviceType.InEar;
                    device.OffsetDba = 12.0;

                    _settingsManager.SaveDevice(device);
                    foundNew = true;
                    lastNewDeviceName = device.Name;
                }
            }

            if (foundNew)
            {
                EhgTrayIcon.ShowNotification(
                    "Novo Dispositivo Detetado 🎧",
                    $"Detetámos: {lastNewDeviceName}.\nAssumimos o perfil 'In-Ear' por segurança. Clique aqui para configurar.",
                    NotificationIcon.Info);
            }
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            double peakValue = _audioService.GetCurrentAudioPeak();

            // Converter para dBFS
            double dbfs = 20 * Math.Log10(Math.Max(peakValue, 0.0001));

            if (dbfs <= -80)
            {
                TxtDbValue.Text = "Silêncio";
                TxtDbValue.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Gray);
            }
            else
            {
                TxtDbValue.Text = $"{dbfs:F1} dBFS";
                TxtDbValue.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(66, 245, 135));
            }
        }
        private void EhgTrayIcon_TrayBalloonTipClicked(object sender, RoutedEventArgs e)
        {
            this.Show();
            this.Activate();
        }

        private void EhgTrayIcon_TrayMouseDoubleClick(object sender, RoutedEventArgs e)
        {
            this.Show();
            this.Activate();
        }

        private void MenuOpen_Click(object sender, RoutedEventArgs e)
        {
            this.Show();
            this.Activate();
        }

        private void MenuExit_Click(object sender, RoutedEventArgs e)
        {
            EhgTrayIcon.Dispose();
            Application.Current.Shutdown();
        }
    }
}