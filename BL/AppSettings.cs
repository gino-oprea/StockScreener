using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.IO;

namespace BL
{
    public enum DataSource
    {
        DeepValueHunter,
        RoicAI
    }

    /// <summary>
    /// Content of settings.json, read once from the folder of the executable.
    /// </summary>
    public class AppSettings
    {
        private const string fileName = "settings.json";

        private static AppSettings current;
        public static AppSettings Current => current ??= Load();

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(StringEnumConverter))]
        public DataSource DataSource { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Dictionary<DataSource, string> DataFolders { get; set; }

        /// <summary>Folder of the selected data source, with one subfolder per ticker.</summary>
        [JsonIgnore]
        public string WorkingDirectory => DataFolders[DataSource];

        private static AppSettings Load()
        {
            string path = Path.Combine(AppContext.BaseDirectory, fileName);
            if (!File.Exists(path))
                throw new InvalidOperationException($"Settings file not found: {path}");

            AppSettings settings;
            try
            {
                settings = JsonConvert.DeserializeObject<AppSettings>(File.ReadAllText(path));
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"{path} is not valid. Data sources: " +
                    $"{string.Join(", ", Enum.GetNames<DataSource>())}.\n\n{ex.Message}", ex);
            }

            if (settings == null || !Enum.IsDefined(settings.DataSource))
                throw new InvalidOperationException($"{path} has no valid DataSource.");

            if (!settings.DataFolders.TryGetValue(settings.DataSource, out string folder) || string.IsNullOrWhiteSpace(folder))
                throw new InvalidOperationException($"{path} has no folder in DataFolders for {settings.DataSource}.");

            if (!Directory.Exists(folder))
                throw new InvalidOperationException($"The data folder of {settings.DataSource} was not found: {Path.GetFullPath(folder)}");

            return settings;
        }
    }
}
