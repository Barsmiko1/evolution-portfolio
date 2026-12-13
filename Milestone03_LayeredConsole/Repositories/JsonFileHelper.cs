using System.Text.Json;

namespace Milestone03_LayeredConsole.Repositories
{
    // Small helper that the JSON repositories share, so the same code is not written three times.
    public static class JsonFileHelper
    {
        private static readonly JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

        // Reads a list from the file. If the file does not exist, an empty list is returned.
        public static List<T> LoadList<T>(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return new List<T>();
            }

            string json = File.ReadAllText(fileName);
            List<T>? list = JsonSerializer.Deserialize<List<T>>(json, options);
            if (list == null)
            {
                return new List<T>();
            }
            return list;
        }

        // Writes the list to the file.
        public static void SaveList<T>(string fileName, List<T> list)
        {
            string json = JsonSerializer.Serialize(list, options);
            File.WriteAllText(fileName, json);
        }
    }
}
