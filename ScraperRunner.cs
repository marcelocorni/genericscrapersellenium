using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GenericScraperWinForms
{
    public sealed class ScraperRunner
    {
        private readonly ILogger _log;

        public ScraperRunner(ILogger logger) => _log = logger;

        public Task<ScrapeResult> RunAsync(ScraperConfig config)
            => Task.Run(() => RunInternal(config));

        private ScrapeResult RunInternal(ScraperConfig config)
        {
            var result = new ScrapeResult();

            var options = new ChromeOptions();
            options.AddArgument("--disable-gpu");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--window-size=1400,900");
            if (config.Headless) options.AddArgument("--headless=new");
            if (!string.IsNullOrWhiteSpace(config.UserAgent)) options.AddArgument($"--user-agent={config.UserAgent}");

            using var driver = new ChromeDriver(options);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(Math.Max(10, config.TimeoutSeconds));
            driver.Navigate().GoToUrl(config.StartUrl);

            var baseTimeout = TimeSpan.FromSeconds(Math.Max(5, config.TimeoutSeconds));

            foreach (var step in config.Steps)
            {
                ExecuteStep(driver, step, baseTimeout, config, result);
            }

            // Se não houve ExtractRow e o usuário definiu fields[],
            // extrai 1 “linha única” ao final (útil para páginas de detalhe)
            if (result.Rows.Count == 0 && config.Fields.Any())
            {
                _log.Info("Nenhuma linha gerada por ExtractRow. Executando extração única (fields[]).");
                var row = new Dictionary<string, string>();
                foreach (var f in config.Fields)
                {
                    row[f.FieldName] = SafeExtract(driver, f.XPath, f.Attribute, baseTimeout);
                }
                result.Rows.Add(row);
            }

            return result;
        }

        private void ExecuteStep(IWebDriver driver, StepConfig step, TimeSpan baseTimeout, ScraperConfig config, ScrapeResult result)
        {
            var type = (step.Type ?? "").Trim();

            switch (type)
            {
                case "WaitFor":
                    {
                        var xpath = step.XPath ?? "//body";
                        var t = TimeSpan.FromSeconds(step.TimeoutSeconds ?? (int)baseTimeout.TotalSeconds);
                        _log.Info($"WaitFor: {xpath}");
                        WaitVisible(driver, xpath, t);
                        break;
                    }
                case "Click":
                    {
                        if (string.IsNullOrWhiteSpace(step.XPath)) throw new Exception("Click exige xpath.");
                        _log.Info($"Click: {step.XPath}");
                        var el = WaitClickable(driver, step.XPath!, baseTimeout);
                        el.Click();
                        break;
                    }
                case "Type":
                    {
                        if (string.IsNullOrWhiteSpace(step.XPath)) throw new Exception("Type exige xpath.");
                        _log.Info($"Type: {step.XPath} = '{step.Value}'");
                        var el = WaitVisible(driver, step.XPath!, baseTimeout);
                        el.Clear();
                        el.SendKeys(step.Value ?? "");
                        break;
                    }
                case "Sleep":
                    {
                        var ms = step.Ms ?? 500;
                        _log.Info($"Sleep: {ms}ms");
                        System.Threading.Thread.Sleep(ms);
                        break;
                    }
                case "ExtractSingle":
                    {
                        // Cria 1 linha usando config.Fields
                        _log.Info("ExtractSingle: fields[]");
                        var row = new Dictionary<string, string>();
                        foreach (var f in config.Fields)
                        {
                            row[f.FieldName] = SafeExtract(driver, f.XPath, f.Attribute, baseTimeout);
                        }
                        result.Rows.Add(row);
                        break;
                    }
                case "ExtractRow":
                    {
                        if (string.IsNullOrWhiteSpace(step.RowContainerXPath))
                            throw new Exception("ExtractRow exige rowContainerXPath.");

                        if (step.RowFields == null || step.RowFields.Count == 0)
                            throw new Exception("ExtractRow exige rowFields[].");

                        _log.Info($"ExtractRow: container = {step.RowContainerXPath}");

                        var containers = driver.FindElements(By.XPath(step.RowContainerXPath!));
                        _log.Info($"Containers encontrados: {containers.Count}");

                        foreach (var c in containers)
                        {
                            var row = new Dictionary<string, string>();

                            foreach (var rf in step.RowFields)
                            {
                                row[rf.FieldName] = SafeExtractRelative(c, rf.RelativeXPath, rf.Attribute);
                            }

                            result.Rows.Add(row);
                        }
                        break;
                    }
                case "Pagination":
                    {
                        if (string.IsNullOrWhiteSpace(step.NextButtonXPath))
                            throw new Exception("Pagination exige nextButtonXPath.");

                        var maxPages = step.MaxPages ?? 1;
                        var waitMs = step.WaitAfterClickMs ?? 1200;

                        _log.Info($"Pagination: next={step.NextButtonXPath} maxPages={maxPages}");

                        // Estratégia: para cada página adicional, clica "next", espera, e re-executa o bloco anterior "ExtractRow" (se existir)
                        var extractRowSteps = config.Steps.Where(s => s.Type == "ExtractRow").ToList();
                        if (extractRowSteps.Count == 0)
                            _log.Warn("Pagination sem ExtractRow no steps[]. Você provavelmente quer um ExtractRow antes.");

                        for (int page = 2; page <= maxPages; page++)
                        {
                            var nextEls = driver.FindElements(By.XPath(step.NextButtonXPath!));
                            if (nextEls.Count == 0)
                            {
                                _log.Info("Não encontrou botão next. Encerrando paginação.");
                                break;
                            }

                            var next = nextEls.FirstOrDefault(e => e.Displayed && e.Enabled);
                            if (next == null)
                            {
                                _log.Info("Botão next não está disponível (disabled/hidden). Encerrando paginação.");
                                break;
                            }

                            _log.Info($"Indo para página {page}...");
                            next.Click();
                            System.Threading.Thread.Sleep(waitMs);

                            // re-executa ExtractRow (pega dados da página nova)
                            foreach (var ers in extractRowSteps)
                            {
                                ExecuteStep(driver, ers, baseTimeout, config, result);
                            }
                        }

                        break;
                    }
                default:
                    throw new Exception($"Step type desconhecido: '{type}'.");
            }
        }

        private static IWebElement WaitVisible(IWebDriver driver, string xpath, TimeSpan timeout)
        {
            var wait = new WebDriverWait(driver, timeout);
            return wait.Until(driver =>
            {
                var el = driver.FindElement(By.XPath(xpath));
                return el.Displayed ? el : null;
            });
        }

        private static IWebElement WaitClickable(IWebDriver driver, string xpath, TimeSpan timeout)
        {
            var wait = new WebDriverWait(driver, timeout);
            return wait.Until(driver =>
            {
                var el = driver.FindElement(By.XPath(xpath));
                return (el.Displayed && el.Enabled) ? el : null;
            });
        }

        private string SafeExtract(IWebDriver driver, string xpath, string attribute, TimeSpan timeout)
        {
            try
            {
                var el = WaitVisible(driver, xpath, timeout);
                return ReadAttribute(el, attribute);
            }
            catch (Exception ex)
            {
                _log.Warn($"Falha ao extrair '{xpath}' ({attribute}): {ex.Message}");
                return "";
            }
        }

        private string SafeExtractRelative(IWebElement container, string relXpath, string attribute)
        {
            try
            {
                var el = container.FindElements(By.XPath(relXpath)).FirstOrDefault();
                if (el == null) return "";
                return ReadAttribute(el, attribute);
            }
            catch
            {
                return "";
            }
        }

        private static string ReadAttribute(IWebElement el, string attribute)
        {
            attribute = (attribute ?? "text").Trim();

            // manter compat
            if (string.Equals(attribute, "text", StringComparison.OrdinalIgnoreCase))
                return (el.Text ?? "").Trim();

            // super úteis pra scraping
            if (string.Equals(attribute, "innerText", StringComparison.OrdinalIgnoreCase))
                return (el.GetAttribute("innerText") ?? "").Trim();

            if (string.Equals(attribute, "textContent", StringComparison.OrdinalIgnoreCase))
                return (el.GetAttribute("textContent") ?? "").Trim();

            var v = el.GetAttribute(attribute);
            return (v ?? "").Trim();
        }
    }
}