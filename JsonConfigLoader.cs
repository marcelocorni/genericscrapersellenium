using System.Text.Json;

namespace GenericScraperWinForms
{
    public static class JsonConfigLoader
    {
        private static readonly JsonSerializerOptions _opt = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            WriteIndented = true
        };

        public static ScraperConfig LoadFromString(string json)
        {
            var cfg = JsonSerializer.Deserialize<ScraperConfig>(json, _opt)
                      ?? throw new System.Exception("JSON inválido ou vazio.");

            if (string.IsNullOrWhiteSpace(cfg.StartUrl))
                throw new System.Exception("startUrl é obrigatório.");

            return cfg;
        }

        public static string ToPrettyJson(ScraperConfig cfg)
            => JsonSerializer.Serialize(cfg, _opt);
    }
}