namespace GenericScraperWinForms
{
    public static class ConfigMapper
    {
        public static ScraperConfig ToModel(ConfigViewModel vm)
        {
            return new ScraperConfig
            {
                Name = vm.Name,
                StartUrl = vm.StartUrl,
                Headless = vm.Headless,
                TimeoutSeconds = vm.TimeoutSeconds,
                UserAgent = string.IsNullOrWhiteSpace(vm.UserAgent) ? null : vm.UserAgent,
                Fields = vm.Fields,
                Steps = vm.Steps,
                Output = vm.Output
            };
        }

        public static ConfigViewModel FromModel(ScraperConfig cfg)
        {
            return new ConfigViewModel
            {
                Name = cfg.Name,
                StartUrl = cfg.StartUrl,
                Headless = cfg.Headless,
                TimeoutSeconds = cfg.TimeoutSeconds,
                UserAgent = cfg.UserAgent ?? "",
                Fields = cfg.Fields ?? new(),
                Steps = cfg.Steps ?? new(),
                Output = cfg.Output ?? new OutputConfig()
            };
        }
    }
}