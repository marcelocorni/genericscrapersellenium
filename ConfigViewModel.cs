using System.Collections.Generic;

namespace GenericScraperWinForms
{
    public sealed class ConfigViewModel
    {
        public string Name { get; set; } = "Novo Scraper";
        public string StartUrl { get; set; } = "";
        public bool Headless { get; set; } = false;
        public int TimeoutSeconds { get; set; } = 20;
        public string UserAgent { get; set; } = "";

        public List<FieldConfig> Fields { get; set; } = new();
        public List<StepConfig> Steps { get; set; } = new();

        public OutputConfig Output { get; set; } = new OutputConfig();
    }
}