using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using NAudio.CoreAudioApi;
using EHG_CS.Core.Models;

namespace EHG_CS.Windows.Services
{
    public class WindowsAudioService
    {
        public List<DeviceProfile> GetActiveAudioDevices()
        {
            var detectedDevices = new List<DeviceProfile>();
            var enumerator = new MMDeviceEnumerator();

            // DataFlow.Render = Apenas saídas de som (ignora microfones)
            // DeviceState.Active = Apenas os que estão ligados agora
            var endpoints = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);

            foreach (var endpoint in endpoints)
            {
                var device = new DeviceProfile
                {
                    Id = endpoint.ID,
                    Name = endpoint.FriendlyName,
                    Type = DeviceType.OverEar,
                    OffsetDba = 0.0
                };

                detectedDevices.Add(device);
            }

            return detectedDevices;
        }

        public string GetDefaultDeviceId()
        {
            var enumerator = new MMDeviceEnumerator();
            var defaultDevice = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            return defaultDevice.ID;
        }

        public double GetCurrentAudioPeak()
        {
            try
            {
                var enumerator = new MMDeviceEnumerator();
                var defaultDevice = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);

                if (defaultDevice == null) return 0.0;

                return defaultDevice.AudioMeterInformation.MasterPeakValue;
            }
            catch (System.Runtime.InteropServices.COMException)
            {
                return 0.0;
            }
            catch (Exception)
            {
                return 0.0;
            }
        }
        public double GetMasterVolume()
        {
            try
            {
                var enumerator = new MMDeviceEnumerator();
                var defaultDevice = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
                if (defaultDevice == null) return 0.0;

                // Devolve o volume do Windows (0.0 = 0%, 1.0 = 100%)
                return defaultDevice.AudioEndpointVolume.MasterVolumeLevelScalar;
            }
            catch
            {
                return 0.0;
            }
        }
    }
}

