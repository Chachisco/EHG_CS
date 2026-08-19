using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using EHG_CS.Core.Models;

namespace EHG_CS.Core.Logic
{
    public class SettingsManager
    {
        private readonly string _filePath;
        public AppSettings CurrentSettings { get; private set; }

        public SettingsManager()
        {
            // $USER\AppData\Local\EarHealthGuard
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appFolder = Path.Combine(appData, "EarHealthGuard");

            if (!Directory.Exists(appFolder))
                Directory.CreateDirectory(appFolder);

            _filePath = Path.Combine(appFolder, "settings.json");
            CurrentSettings = new AppSettings();
        }

        public void Load()
        {
            if (File.Exists(_filePath))
            {
                string json = File.ReadAllText(_filePath);
                CurrentSettings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
            else
            {
                Save();
            }
        }

        public void Save()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(CurrentSettings, options);
            File.WriteAllText(_filePath, json);
        }

        public void SaveDevice(DeviceProfile newDevice)
        {
            var existingDevice = CurrentSettings.Devices.FirstOrDefault(d => d.Id == newDevice.Id);

            if (existingDevice != null)
            {
                existingDevice.Name = newDevice.Name;
                existingDevice.Type = newDevice.Type;
                existingDevice.OffsetDba = newDevice.OffsetDba;
            }
            else
            {
                CurrentSettings.Devices.Add(newDevice);
            }

            Save();
        }

        public void RemoveDevice(string deviceId)
        {
            var device = CurrentSettings.Devices.FirstOrDefault(d => d.Id == deviceId);
            if (device != null)
            {
                CurrentSettings.Devices.Remove(device);
                Save();
            }
        }
    }
}