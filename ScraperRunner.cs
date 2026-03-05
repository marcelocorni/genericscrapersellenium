using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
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

        private void SafeClick(IWebDriver driver, IWebElement el, TimeSpan timeout)
        {
            // 1) Scroll até o elemento (centro)
            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center', inline:'center'});", el);
            }
            catch { /* ignore */ }

            // 2) Pequena pausa pra estabilizar layout
            System.Threading.Thread.Sleep(150);

            // 3) Tenta clique normal com retry curto
            var wait = new WebDriverWait(driver, timeout);
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));

            try
            {
                wait.Until(d => el.Displayed && el.Enabled);
                el.Click();
                return;
            }
            catch (ElementClickInterceptedException)
            {
                // fallback 1: Actions click
                try
                {
                    var actions = new Actions(driver);
                    actions.MoveToElement(el).Pause(TimeSpan.FromMilliseconds(100)).Click().Perform();
                    return;
                }
                catch { /* fallback */ }

                // fallback 2: JS click
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", el);
                return;
            }
            catch (StaleElementReferenceException)
            {
                // o chamador deve re-localizar o elemento se necessário
                throw;
            }
        }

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

                            // ✅ NOVO: expandir row se configurado
                            if (!string.IsNullOrWhiteSpace(step.RowExpandButtonXPath))
                            {
                                try
                                {
                                    var btn = c.FindElements(By.XPath(step.RowExpandButtonXPath)).FirstOrDefault();
                                    if (btn != null)
                                    {
                                        SafeClick(driver, btn, baseTimeout);

                                        if (!string.IsNullOrWhiteSpace(step.RowExpandWaitXPath))
                                        {
                                            var w = new WebDriverWait(driver, TimeSpan.FromSeconds(8));
                                            w.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
                                            w.Until(_ =>
                                            {
                                                var ok = c.FindElements(By.XPath(step.RowExpandWaitXPath)).FirstOrDefault();
                                                return ok != null && ok.Displayed;
                                            });
                                        }
                                    }
                                }
                                catch { /* segue mesmo se não expandir */ }
                            }

                            // ... aqui continua sua extração normal de rowFields
                            foreach (var rf in step.RowFields)
                                row[rf.FieldName] = SafeExtractRelative(c, rf.RelativeXPath, rf.Attribute);

                            // ✅ NOVO: fechar row (opcional)
                            if (!string.IsNullOrWhiteSpace(step.RowCollapseButtonXPath))
                            {
                                try
                                {
                                    var close = c.FindElements(By.XPath(step.RowCollapseButtonXPath)).FirstOrDefault();
                                    if (close != null)
                                    {
                                        SafeClick(driver, close, baseTimeout);
                                        System.Threading.Thread.Sleep(120);
                                    }
                                }
                                catch { }
                            }

                            result.Rows.Add(row);
                        }
                        break;
                    }
                case "Pagination":
                    {
                        if (string.IsNullOrWhiteSpace(step.NextButtonXPath))
                            throw new Exception("Pagination exige nextButtonXPath.");

                        int? maxPages = step.MaxPages <= 0 ? 50 : step.MaxPages;
                        int? waitMs = step.WaitAfterClickMs <= 0 ? 1200 : step.WaitAfterClickMs;

                        // Use o RowContainerXPath do primeiro ExtractRow como referência de "cards"
                        var extractRow = config.Steps.FirstOrDefault(s => s.Type == "ExtractRow");
                        var cardsXPath = extractRow?.RowContainerXPath;

                        if (string.IsNullOrWhiteSpace(cardsXPath))
                            throw new Exception("Para LoadMore/Pagination robusto, é necessário existir um ExtractRow com rowContainerXPath (cards).");

                        for (int page = 1; page <= maxPages; page++)
                        {
                            var beforeCount = driver.FindElements(By.XPath(cardsXPath)).Count;

                            var next = driver.FindElements(By.XPath(step.NextButtonXPath)).FirstOrDefault();
                            if (next == null || !next.Displayed || !next.Enabled)
                            {
                                _log.Info("Botão de carregar mais/próxima página não encontrado. Encerrando.");
                                break;
                            }

                            _log.Info($"Clique em carregar mais (iter {page}). Cards antes: {beforeCount}");

                            // clique robusto (use seu SafeClick)
                            SafeClick(driver, next, baseTimeout);

                            // Espera: quantidade de cards aumentar ou timeout
                            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(12));
                            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));

                            bool grew = false;
                            try
                            {
                                grew = wait.Until(d =>
                                {
                                    var nowCount = d.FindElements(By.XPath(cardsXPath)).Count;
                                    return nowCount > beforeCount;
                                });
                            }
                            catch
                            {
                                grew = false;
                            }

                            if (!grew)
                            {
                                // fallback: espera fixa curta e reavalia
                                System.Threading.Thread.Sleep(Convert.ToInt32(waitMs));
                                var afterCount = driver.FindElements(By.XPath(cardsXPath)).Count;

                                if (afterCount <= beforeCount)
                                {
                                    _log.Info("Após clicar, a lista não aumentou. Provável fim dos registros. Encerrando.");
                                    break;
                                }
                            }

                            // Re-executa os ExtractRow (se seu pagination já faz isso, mantenha)
                            foreach (var ers in config.Steps.Where(s => s.Type == "ExtractRow"))
                                ExecuteStep(driver, ers, baseTimeout, config, result);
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

            // Ignora exceções comuns durante espera
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));

            return wait.Until(d =>
            {
                var el = d.FindElements(By.XPath(xpath)).FirstOrDefault();
                return (el != null && el.Displayed) ? el : null;
            })!;
        }

        private static IWebElement WaitClickable(IWebDriver driver, string xpath, TimeSpan timeout)
        {
            var wait = new WebDriverWait(driver, timeout);
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));

            return wait.Until(d =>
            {
                var el = d.FindElements(By.XPath(xpath)).FirstOrDefault();
                return (el != null && el.Displayed && el.Enabled) ? el : null;
            })!;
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