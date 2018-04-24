using Duenna.WPF.Interfaces;
using Duenna.WPF.Model;
using System;
using System.IO;
using System.IO.IsolatedStorage;
using System.Xml.Serialization;

namespace Duenna.WPF.Services
{
    class SettingsService : ISettingsService
    {
        public SettingsModal Settings { get; private set; }

        private IsolatedStorageFile file;
        private const string SETTINGS_FILENAME = "settings.xml";

        public SettingsService()
        {
            file = IsolatedStorageFile.GetUserStoreForAssembly();
        }

        public void LoadSettings()
        {
            if (file.FileExists(SETTINGS_FILENAME))
            {               
                var serializer = new XmlSerializer(typeof(SettingsModal));
                using (var stream = new IsolatedStorageFileStream(SETTINGS_FILENAME, FileMode.Open, file))
                {
                    var settings = (SettingsModal)serializer.Deserialize(stream);

                    Settings = settings;
                }
            }
            else
            {
                ResetSettings();
            }
        }

        public void SaveSettings()
        {
            var serializer = new XmlSerializer(typeof(SettingsModal));
            using (var stream = new IsolatedStorageFileStream(SETTINGS_FILENAME, FileMode.Create, file))
            {
                serializer.Serialize(stream, Settings);
            }
        }

        public void ResetSettings()
        {
            Settings = new SettingsModal()
            {
                ConnectAutomatically = false,
                FileOutputLocation = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FS-Duenna"),
                VerboseLogging = false,
                EnableFlightTracking = false,
                PrivateTracking = false,
                TrackingEventHash = string.Empty,
                TrackingEventName = string.Empty,
                TrackingPassword = string.Empty,
                TrackingTeam = string.Empty,
                TrackingUsername = string.Empty,
            };
        }
    }
}
