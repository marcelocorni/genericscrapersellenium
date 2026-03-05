using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GenericScraperWinForms
{
    public sealed class ScraperConfig
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "Unnamed";

        [JsonPropertyName("startUrl")]
        public string StartUrl { get; set; } = "";

        [JsonPropertyName("headless")]
        public bool Headless { get; set; } = false;

        [JsonPropertyName("timeoutSeconds")]
        public int TimeoutSeconds { get; set; } = 20;

        [JsonPropertyName("userAgent")]
        public string? UserAgent { get; set; }

        [JsonPropertyName("fields")]
        public List<FieldConfig> Fields { get; set; } = new();

        [JsonPropertyName("steps")]
        public List<StepConfig> Steps { get; set; } = new();

        [JsonPropertyName("output")]
        public OutputConfig? Output { get; set; }
    }

    public sealed class FieldConfig
    {
        [JsonPropertyName("fieldName")]
        public string FieldName { get; set; } = "";

        [JsonPropertyName("xpath")]
        public string XPath { get; set; } = "";

        // "text" | "href" | "src" | "value" | qualquer atributo HTML
        [JsonPropertyName("attribute")]
        public string Attribute { get; set; } = "text";
    }

    public sealed class OutputConfig
    {
        [JsonPropertyName("csvDelimiter")]
        public string CsvDelimiter { get; set; } = ";";

        [JsonPropertyName("fileNameTemplate")]
        public string FileNameTemplate { get; set; } = "resultado_{yyyyMMdd_HHmmss}.csv";
    }

    public sealed class StepConfig
    {
        // WaitFor | Click | Type | ExtractSingle | ExtractRow | Pagination | Sleep
        [JsonPropertyName("type")]
        public string Type { get; set; } = "WaitFor";

        // comuns
        [JsonPropertyName("xpath")]
        public string? XPath { get; set; }

        [JsonPropertyName("timeoutSeconds")]
        public int? TimeoutSeconds { get; set; }

        [JsonPropertyName("value")]
        public string? Value { get; set; }

        // ExtractRow
        [JsonPropertyName("rowContainerXPath")]
        public string? RowContainerXPath { get; set; }

        [JsonPropertyName("rowFields")]
        public List<RowFieldConfig>? RowFields { get; set; }

        // Pagination
        [JsonPropertyName("nextButtonXPath")]
        public string? NextButtonXPath { get; set; }

        [JsonPropertyName("maxPages")]
        public int? MaxPages { get; set; }

        [JsonPropertyName("waitAfterClickMs")]
        public int? WaitAfterClickMs { get; set; }

        // Sleep
        [JsonPropertyName("ms")]
        public int? Ms { get; set; }

        public string? RowExpandButtonXPath { get; set; }      // xpath RELATIVO ao container (começa com .//)
        public string? RowExpandWaitXPath { get; set; }        // xpath RELATIVO (elemento que aparece quando expandiu)
        public string? RowCollapseButtonXPath { get; set; }    // xpath RELATIVO (botão X para fechar)
    }

    public sealed class RowFieldConfig
    {
        [JsonPropertyName("fieldName")]
        public string FieldName { get; set; } = "";

        [JsonPropertyName("relativeXPath")]
        public string RelativeXPath { get; set; } = ".";

        [JsonPropertyName("attribute")]
        public string Attribute { get; set; } = "text";
    }

    public sealed class ScrapeResult
    {
        public List<Dictionary<string, string>> Rows { get; } = new();
    }
}