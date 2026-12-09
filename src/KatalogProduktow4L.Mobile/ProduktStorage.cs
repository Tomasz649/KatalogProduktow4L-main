using System.Text.Json;
using KatalogProduktow4L.Core;

namespace KatalogProduktow4L.Mobile
{
    public static class ProduktStorage
    {
        private const string FileName = "produkty.json";

        private static string FilePath => Path.Combine(FileSystem.AppDataDirectory, FileName);

        public static List<Produkt> Wczytaj()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return new List<Produkt>();

                return JsonSerializer.Deserialize<List<Produkt>>(File.ReadAllText(FilePath))
                    ?? new List<Produkt>();
            }
            catch
            {
                return new List<Produkt>();
            }
        }

        public static void Zapisz(IEnumerable<Produkt> produkty)
        {
            try
            {
                var json = JsonSerializer.Serialize(produkty);
                File.WriteAllText(FilePath, json);
            }
            catch
            {
            }
        }
    }
}
