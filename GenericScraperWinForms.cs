using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GenericScraperWinForms
{
    public partial class ExtractRowEditorForm : Form
    {
        private readonly StepConfig _step;
        private readonly BindingSource _rowFieldsSource = new();

        private static readonly string[] AttributeOptions =
            new[] { "text", "innerText", "textContent", "href", "src", "value" };

        public ExtractRowEditorForm(StepConfig step)
        {
            InitializeComponent();

            _step = step ?? throw new ArgumentNullException(nameof(step));

            // Garantir estrutura
            _step.Type = "ExtractRow";
            _step.RowFields ??= new List<RowFieldConfig>();

            txtRowContainerXPath.Text = _step.RowContainerXPath ?? "";

            _rowFieldsSource.DataSource = _step.RowFields;
            gridRowFields.DataSource = _rowFieldsSource;

            SetupGrid();
        }

        private void SetupGrid()
        {
            gridRowFields.AutoGenerateColumns = false;
            gridRowFields.Columns.Clear();

            // FieldName (Text)
            var colFieldName = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(RowFieldConfig.FieldName),
                HeaderText = "FieldName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 25
            };

            // RelativeXPath (Text)
            var colRelXPath = new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(RowFieldConfig.RelativeXPath),
                HeaderText = "RelativeXPath",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 55
            };

            // Attribute (Combo)
            var colAttr = new DataGridViewComboBoxColumn
            {
                DataPropertyName = nameof(RowFieldConfig.Attribute),
                HeaderText = "Attribute",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 20,
                DataSource = AttributeOptions.ToList(),
                FlatStyle = FlatStyle.Flat
            };

            gridRowFields.Columns.Add(colFieldName);
            gridRowFields.Columns.Add(colRelXPath);
            gridRowFields.Columns.Add(colAttr);

            gridRowFields.AllowUserToAddRows = true;
            gridRowFields.AllowUserToDeleteRows = true;
            gridRowFields.RowHeadersVisible = false;
            gridRowFields.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridRowFields.MultiSelect = false;

            // Garantir valor default em novas linhas
            gridRowFields.DefaultValuesNeeded += (s, e) =>
            {
                e.Row.Cells[2].Value = "text"; // Attribute
                e.Row.Cells[1].Value = ".//";  // RelativeXPath (ajuda)
            };
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _step.RowFields ??= new List<RowFieldConfig>();
            _step.RowFields.Add(new RowFieldConfig
            {
                FieldName = "campo",
                RelativeXPath = ".//",
                Attribute = "text"
            });

            _rowFieldsSource.ResetBindings(false);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (gridRowFields.CurrentRow?.DataBoundItem is RowFieldConfig rf)
            {
                _step.RowFields!.Remove(rf);
                _rowFieldsSource.ResetBindings(false);
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            // Forçar commit de edição do grid
            gridRowFields.EndEdit();

            var container = txtRowContainerXPath.Text.Trim();
            if (string.IsNullOrWhiteSpace(container))
            {
                MessageBox.Show("RowContainerXPath é obrigatório.");
                return;
            }

            // Limpeza: remove linhas vazias
            _step.RowFields ??= new List<RowFieldConfig>();
            _step.RowFields = _step.RowFields
                .Where(r => !string.IsNullOrWhiteSpace(r.FieldName) && !string.IsNullOrWhiteSpace(r.RelativeXPath))
                .ToList();

            if (_step.RowFields.Count == 0)
            {
                MessageBox.Show("Você precisa definir ao menos 1 RowField (FieldName + RelativeXPath).");
                return;
            }

            _step.RowContainerXPath = container;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}