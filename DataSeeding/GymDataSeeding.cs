using GYMSystem_Part07.Context;
using GYMSystem_Part07.Entites;
using System.Text.Json;

namespace GYMSystem_Part07.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDBContext dBContext, string seedPath, CancellationToken ct = default)
        {
            if (!dBContext.Plans.Any())
            {
                try
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedPath);

                    dBContext.AddRange(plans);

                    await dBContext.SaveChangesAsync(ct);

                } catch (Exception ex)
                {
                    throw new Exception($"Seeding Failed: {ex.Message}");

                }
            }

        }

        public static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName, string folderPath)
        {
            var fullPath = Path.Combine(folderPath, fileName);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException("Seeding Failed");

            var jsonData = File.ReadAllText(fullPath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData) ?? [];
        }

    }
}
