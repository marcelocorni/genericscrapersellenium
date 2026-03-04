namespace GenericScraperWinForms
{
    public static class Templates
    {
        public static string MinimalConfigTemplate() =>
@"{
  ""name"": ""Novo Scraper"",
  ""startUrl"": ""https://SEU_SITE_AQUI/"",
  ""headless"": false,
  ""timeoutSeconds"": 20,
  ""userAgent"": """",
  ""fields"": [],
  ""steps"": [
    { ""type"": ""WaitFor"", ""xpath"": ""//body"", ""timeoutSeconds"": 20 }
  ],
  ""output"": {
    ""csvDelimiter"": "";"",
    ""fileNameTemplate"": ""resultado_{yyyyMMdd_HHmmss}.csv""
  }
}";
    }
}