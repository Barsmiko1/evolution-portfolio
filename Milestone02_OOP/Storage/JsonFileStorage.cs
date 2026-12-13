using System.Text.Json;

namespace Milestone02_OOP.Storage
{
    // Reads and writes the ExpenseData to a JSON file.
    // The rest of the program does not need to know how the file looks.
    public class JsonFileStorage
    {
        private readonly string fileName;
        private readonly JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

        public JsonFileStorage(string fileName)
        {
            this.fileName = fileName;
        }

        // Writes the data to the file.
        public void Save(ExpenseData data)
        {
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(fileName, json);
        }

        // Reads the data from the file. If there is no file yet, empty data is returned.
        public ExpenseData Load()
        {
            if (!File.Exists(fileName))
            {
                return new ExpenseData();
            }

            string json = File.ReadAllText(fileName);
            ExpenseData? data = JsonSerializer.Deserialize<ExpenseData>(json, options);
            if (data == null)
            {
                return new ExpenseData();
            }
            return data;
        }
    }
}
