using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EditorDesk.Infrastructure.Config
{
    public class LocalSettingsManager
    {
        private const string FileName = "settings.json";
        public string DataFolder { get; private set; }

        public LocalSettingsManager()
        {
            var doc = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "EditorlukBasvurulari");
            DataFolder = doc;
            Load();
            Directory.CreateDirectory(DataFolder);
        }

        public string ExcelPath => Path.Combine(DataFolder, "basvurular.xlsx");

        public void SetDataFolder(string folder)
        {
            DataFolder = folder;
            Directory.CreateDirectory(DataFolder);
            Save();
        }

        private void Load()
        {
            if (!File.Exists(FileName)) return;
            var s = JsonSerializer.Deserialize<Settings>(File.ReadAllText(FileName));
            if (!string.IsNullOrWhiteSpace(s?.DataFolder)) DataFolder = s.DataFolder!;
        }

        private void Save()
            => File.WriteAllText(FileName, JsonSerializer.Serialize(new Settings { DataFolder = DataFolder }));

        private record Settings { public string? DataFolder { get; init; } }
    }
}
