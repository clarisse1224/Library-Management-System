using System.Text.Json;

namespace LibraryData
{

    public abstract class JsonDataService<T>
    {
        private static readonly JsonSerializerOptions ReadOptions = new() { PropertyNameCaseInsensitive = true };
        private static readonly JsonSerializerOptions WriteOptions = new() { WriteIndented = true };
        private readonly string _jsonFileName;

        protected JsonDataService(string fileName)
        {
            _jsonFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        }

        protected List<T> RetrieveDataFromJsonFile()
        {
            if (!File.Exists(_jsonFileName))
                return new List<T>();

            string json = File.ReadAllText(_jsonFileName);
            if (string.IsNullOrWhiteSpace(json))
                return new List<T>();

            return JsonSerializer.Deserialize<List<T>>(json, ReadOptions) ?? new List<T>();
        }

        protected void SaveDataToJsonFile(List<T> items)
        {
            File.WriteAllText(_jsonFileName, JsonSerializer.Serialize(items, WriteOptions));
        }
    }
}
