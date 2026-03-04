using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace GenericScraperWinForms
{
    public partial class MainForm : Form
    {
        private readonly string _configsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configs");
        private readonly string _outputDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Output");
        private readonly string _logsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

        private ConfigViewModel _vm = new();
        private BindingSource _fieldsSource = new();
        private BindingSource _stepsSource = new();

        private static readonly string[] StepTypeOptions = new[]
        {   "WaitFor", "Click", "Type", "Sleep", "ExtractSingle", "ExtractRow", "Pagination"};

        private static readonly string[] AttributeOptions = new[]
        {    "text", "innerText", "textContent", "href", "src", "value" };

        public MainForm()
        {
            InitializeComponent();

            Directory.CreateDirectory(_configsDir);
            Directory.CreateDirectory(_outputDir);
            Directory.CreateDirectory(_logsDir);

            RefreshConfigsList();

            _fieldsSource.DataSource = _vm.Fields;
            _stepsSource.DataSource = _vm.Steps;

            gridFields.DataSource = _fieldsSource;
            gridSteps.DataSource = _stepsSource;

            SetupGrids();
        }

        //private void btnSaveConfig_Click(object sender, EventArgs e) { /* salvar vm->json */ }

        private void btnFieldAdd_Click(object sender, EventArgs e)
        {
            _vm.Fields.Add(new FieldConfig { FieldName = "campo", XPath = "//", Attribute = "text" });
            _fieldsSource.ResetBindings(false);
        }

        private void btnFieldRemove_Click(object sender, EventArgs e)
        {
            if (gridFields.CurrentRow?.DataBoundItem is FieldConfig f)
            {
                _vm.Fields.Remove(f);
                _fieldsSource.ResetBindings(false);
            }
        }

        private void btnStepAdd_Click(object sender, EventArgs e)
        {
            _vm.Steps.Add(new StepConfig { Type = "WaitFor", XPath = "//body", TimeoutSeconds = 20 });
            _stepsSource.ResetBindings(false);
        }

        private void btnStepRemove_Click(object sender, EventArgs e)
        {
            if (gridSteps.CurrentRow?.DataBoundItem is StepConfig s)
            {
                _vm.Steps.Remove(s);
                _stepsSource.ResetBindings(false);
            }
        }



        private void btnEditExtractRow_Click(object sender, EventArgs e)
        {
            if (gridSteps.CurrentRow?.DataBoundItem is not StepConfig step)
            {
                MessageBox.Show("Selecione um Step no grid.");
                return;
            }

            if (!string.Equals(step.Type?.Trim(), "ExtractRow", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("O Step selecionado precisa ter Type = ExtractRow.");
                return;
            }

            using var dlg = new ExtractRowEditorForm(step);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                // atualiza grid
                _stepsSource.ResetBindings(false);
            }
        }

        private void btnOpenOutputFolder_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("explorer.exe", _outputDir);
        }

        private void lstConfigs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstConfigs.SelectedItem == null) return;

            var file = Path.Combine(_configsDir, lstConfigs.SelectedItem.ToString()!);
            var json = File.ReadAllText(file, Encoding.UTF8);

            var cfg = JsonConfigLoader.LoadFromString(json);
            _vm = ConfigMapper.FromModel(cfg);

            _fieldsSource.DataSource = _vm.Fields;
            _stepsSource.DataSource = _vm.Steps;

            LoadVmToUi();
        }

        private void SetupGrids()
        {
            SetupFieldsGrid();
            SetupStepsGrid();
        }

        private void SetupStepsGrid()
        {
            gridSteps.AutoGenerateColumns = false;
            gridSteps.Columns.Clear();

            var colType = new DataGridViewComboBoxColumn
            {
                DataPropertyName = nameof(StepConfig.Type),
                HeaderText = "Type",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 18,
                DataSource = StepTypeOptions.ToList(),
                FlatStyle = FlatStyle.Flat
            };

            var colXPath = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(StepConfig.XPath),
                HeaderText = "XPath",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 35
            };

            var colValue = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(StepConfig.Value),
                HeaderText = "Value",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 25
            };

            var colTimeout = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(StepConfig.TimeoutSeconds),
                HeaderText = "TimeoutSeconds",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 12
            };

            var colRowContainer = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(StepConfig.RowContainerXPath),
                HeaderText = "RowContainerXPath",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 35
            };

            var colNext = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(StepConfig.NextButtonXPath),
                HeaderText = "NextButtonXPath",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 30
            };

            var colMaxPages = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(StepConfig.MaxPages),
                HeaderText = "MaxPages",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 10
            };

            var colWaitMs = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(StepConfig.WaitAfterClickMs),
                HeaderText = "WaitAfterClickMs",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 12
            };

            var colSleepMs = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(StepConfig.Ms),
                HeaderText = "Ms (Sleep)",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 10
            };

            gridSteps.Columns.Add(colType);
            gridSteps.Columns.Add(colXPath);
            gridSteps.Columns.Add(colValue);
            gridSteps.Columns.Add(colTimeout);
            gridSteps.Columns.Add(colRowContainer);
            gridSteps.Columns.Add(colNext);
            gridSteps.Columns.Add(colMaxPages);
            gridSteps.Columns.Add(colWaitMs);
            gridSteps.Columns.Add(colSleepMs);

            gridSteps.AllowUserToAddRows = true;
            gridSteps.AllowUserToDeleteRows = true;
            gridSteps.RowHeadersVisible = false;
            gridSteps.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridSteps.MultiSelect = false;

            gridSteps.DefaultValuesNeeded += (s, e) =>
            {
                // Type default
                e.Row.Cells[0].Value = "WaitFor";
                e.Row.Cells[1].Value = "//body";
                e.Row.Cells[3].Value = 20; // TimeoutSeconds
            };
        }

        private void SetupFieldsGrid()
        {
            gridFields.AutoGenerateColumns = false;
            gridFields.Columns.Clear();

            var colName = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FieldConfig.FieldName),
                HeaderText = "FieldName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 25
            };

            var colXPath = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FieldConfig.XPath),
                HeaderText = "XPath",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 55
            };

            var colAttr = new DataGridViewComboBoxColumn
            {
                DataPropertyName = nameof(FieldConfig.Attribute),
                HeaderText = "Attribute",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 20,
                DataSource = AttributeOptions.ToList(),
                FlatStyle = FlatStyle.Flat
            };

            gridFields.Columns.Add(colName);
            gridFields.Columns.Add(colXPath);
            gridFields.Columns.Add(colAttr);

            gridFields.AllowUserToAddRows = true;
            gridFields.AllowUserToDeleteRows = true;
            gridFields.RowHeadersVisible = false;
            gridFields.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridFields.MultiSelect = false;

            gridFields.DefaultValuesNeeded += (s, e) =>
            {
                e.Row.Cells[2].Value = "text";
            };
        }

        private void LoadVmToUi()
        {
            txtName.Text = _vm.Name;
            txtStartUrl.Text = _vm.StartUrl;
            chkHeadless.Checked = _vm.Headless;
            numTimeout.Value = _vm.TimeoutSeconds;
            txtUserAgent.Text = _vm.UserAgent;

            txtDelimiter.Text = _vm.Output.CsvDelimiter;
            txtFileTemplate.Text = _vm.Output.FileNameTemplate;

            _fieldsSource.ResetBindings(false);
            _stepsSource.ResetBindings(false);
        }

        private void ReadUiToVm()
        {
            _vm.Name = txtName.Text.Trim();
            _vm.StartUrl = txtStartUrl.Text.Trim();
            _vm.Headless = chkHeadless.Checked;
            _vm.TimeoutSeconds = (int)numTimeout.Value;
            _vm.UserAgent = txtUserAgent.Text.Trim();

            _vm.Output.CsvDelimiter = string.IsNullOrWhiteSpace(txtDelimiter.Text) ? ";" : txtDelimiter.Text;
            _vm.Output.FileNameTemplate = string.IsNullOrWhiteSpace(txtFileTemplate.Text)
                ? "resultado_{yyyyMMdd_HHmmss}.csv"
                : txtFileTemplate.Text.Trim();
        }

        private void btnSaveConfig_Click(object sender, EventArgs e)
        {
            ReadUiToVm();

            var model = ConfigMapper.ToModel(_vm);
            var json = JsonConfigLoader.ToPrettyJson(model);

            if (lstConfigs.SelectedItem == null)
            {
                MessageBox.Show("Selecione ou crie um config na lista.");
                return;
            }

            var file = Path.Combine(_configsDir, lstConfigs.SelectedItem.ToString()!);
            File.WriteAllText(file, json, Encoding.UTF8);
            MessageBox.Show("Config salvo.");
        }

        private void RefreshConfigsList()
        {
            lstConfigs.Items.Clear();

            var files = Directory.GetFiles(_configsDir, "*.json")
                                .OrderBy(f => f)
                                .Select(Path.GetFileName)
                                .ToArray();

            lstConfigs.Items.AddRange(files);

            if (lstConfigs.Items.Count > 0)
            {
                lstConfigs.SelectedIndex = 0;
            }
            else
            {
                // Nenhum config existente → cria um VM vazio
                _vm = new ConfigViewModel();
                _fieldsSource.DataSource = _vm.Fields;
                _stepsSource.DataSource = _vm.Steps;
                LoadVmToUi();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => RefreshConfigsList();

        private void btnNew_Click(object sender, EventArgs e)
        {
            var name = "novo_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json";
            var full = Path.Combine(_configsDir, name);

            var empty = new ScraperConfig
            {
                Name = "Novo Scraper",
                StartUrl = "https://",
                Headless = false,
                TimeoutSeconds = 20,
                Fields = new(),
                Steps = new(),
                Output = new OutputConfig()
            };

            File.WriteAllText(full, JsonConfigLoader.ToPrettyJson(empty), Encoding.UTF8);

            RefreshConfigsList();
        }

        private void SelectConfig(string fileName)
        {
            for (int i = 0; i < lstConfigs.Items.Count; i++)
            {
                if (string.Equals(lstConfigs.Items[i]?.ToString(), fileName, StringComparison.OrdinalIgnoreCase))
                {
                    lstConfigs.SelectedIndex = i;
                    return;
                }
            }
        }

        private async void btnRun_Click(object sender, EventArgs e)
        {
            btnRun.Enabled = false;
            btnRun.Text = "Executando...";

            try
            {
                // salva antes de rodar
                btnSaveConfig_Click(sender, e);

                ReadUiToVm();
                var config = ConfigMapper.ToModel(_vm);

                var logger = new FileLogger(_logsDir);
                logger.Info($"Iniciando: {config.Name}");

                var runner = new ScraperRunner(logger);
                var result = await runner.RunAsync(config);

                var fileName = CsvExporter.ResolveFileName(
                    config.Output?.FileNameTemplate ?? "resultado_{yyyyMMdd_HHmmss}.csv"
                );

                var outputPath = Path.Combine(_outputDir, fileName);
                CsvExporter.Export(outputPath, result.Rows, config.Output?.CsvDelimiter ?? ";");

                logger.Info($"Finalizado. Linhas: {result.Rows.Count}. CSV: {outputPath}");
                MessageBox.Show($"OK!\nLinhas: {result.Rows.Count}\nCSV: {outputPath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
            finally
            {
                btnRun.Text = "Rodar Scraping";
                btnRun.Enabled = true;
            }
        }
    }
}