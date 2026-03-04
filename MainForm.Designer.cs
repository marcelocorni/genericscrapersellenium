namespace GenericScraperWinForms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // Layout
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.Panel leftTopPanel;
        private System.Windows.Forms.Panel leftBottomPanel;

        // Left
        private System.Windows.Forms.ListBox lstConfigs;
        private System.Windows.Forms.FlowLayoutPanel leftButtonsFlow;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnNew;

        // Right - Tabs
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabGeneral;
        private System.Windows.Forms.TabPage tabFields;
        private System.Windows.Forms.TabPage tabSteps;
        private System.Windows.Forms.TabPage tabRun;

        // General Tab Controls
        private System.Windows.Forms.TableLayoutPanel generalLayout;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;

        private System.Windows.Forms.Label lblStartUrl;
        private System.Windows.Forms.TextBox txtStartUrl;

        private System.Windows.Forms.CheckBox chkHeadless;

        private System.Windows.Forms.Label lblTimeout;
        private System.Windows.Forms.NumericUpDown numTimeout;

        private System.Windows.Forms.Label lblUserAgent;
        private System.Windows.Forms.TextBox txtUserAgent;

        private System.Windows.Forms.Label lblDelimiter;
        private System.Windows.Forms.TextBox txtDelimiter;

        private System.Windows.Forms.Label lblFileTemplate;
        private System.Windows.Forms.TextBox txtFileTemplate;

        private System.Windows.Forms.FlowLayoutPanel generalButtonsFlow;
        private System.Windows.Forms.Button btnSaveConfig;

        // Fields Tab Controls
        private System.Windows.Forms.Panel fieldsTopPanel;
        private System.Windows.Forms.FlowLayoutPanel fieldsButtonsFlow;
        private System.Windows.Forms.Button btnFieldAdd;
        private System.Windows.Forms.Button btnFieldRemove;
        private System.Windows.Forms.DataGridView gridFields;

        // Steps Tab Controls
        private System.Windows.Forms.Panel stepsTopPanel;
        private System.Windows.Forms.FlowLayoutPanel stepsButtonsFlow;
        private System.Windows.Forms.Button btnStepAdd;
        private System.Windows.Forms.Button btnStepRemove;
        private System.Windows.Forms.Button btnEditExtractRow;
        private System.Windows.Forms.DataGridView gridSteps;

        // Run Tab Controls
        private System.Windows.Forms.SplitContainer splitRun;
        private System.Windows.Forms.Panel runTopPanel;
        private System.Windows.Forms.FlowLayoutPanel runButtonsFlow;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnOpenOutputFolder;

        private System.Windows.Forms.TextBox txtLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            splitMain = new SplitContainer();
            leftTopPanel = new Panel();
            lstConfigs = new ListBox();
            leftBottomPanel = new Panel();
            leftButtonsFlow = new FlowLayoutPanel();
            btnRefresh = new Button();
            btnNew = new Button();
            tabMain = new TabControl();
            tabGeneral = new TabPage();
            generalLayout = new TableLayoutPanel();
            lblName = new Label();
            txtName = new TextBox();
            lblStartUrl = new Label();
            txtStartUrl = new TextBox();
            chkHeadless = new CheckBox();
            lblTimeout = new Label();
            numTimeout = new NumericUpDown();
            lblUserAgent = new Label();
            txtUserAgent = new TextBox();
            lblDelimiter = new Label();
            txtDelimiter = new TextBox();
            lblFileTemplate = new Label();
            txtFileTemplate = new TextBox();
            generalButtonsFlow = new FlowLayoutPanel();
            btnSaveConfig = new Button();
            tabFields = new TabPage();
            gridFields = new DataGridView();
            fieldsTopPanel = new Panel();
            fieldsButtonsFlow = new FlowLayoutPanel();
            btnFieldAdd = new Button();
            btnFieldRemove = new Button();
            tabSteps = new TabPage();
            gridSteps = new DataGridView();
            stepsTopPanel = new Panel();
            stepsButtonsFlow = new FlowLayoutPanel();
            btnStepAdd = new Button();
            btnStepRemove = new Button();
            btnEditExtractRow = new Button();
            tabRun = new TabPage();
            splitRun = new SplitContainer();
            runTopPanel = new Panel();
            runButtonsFlow = new FlowLayoutPanel();
            btnRun = new Button();
            btnOpenOutputFolder = new Button();
            txtLog = new TextBox();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            leftTopPanel.SuspendLayout();
            leftBottomPanel.SuspendLayout();
            leftButtonsFlow.SuspendLayout();
            tabMain.SuspendLayout();
            tabGeneral.SuspendLayout();
            generalLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTimeout).BeginInit();
            generalButtonsFlow.SuspendLayout();
            tabFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridFields).BeginInit();
            fieldsTopPanel.SuspendLayout();
            fieldsButtonsFlow.SuspendLayout();
            tabSteps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridSteps).BeginInit();
            stepsTopPanel.SuspendLayout();
            stepsButtonsFlow.SuspendLayout();
            tabRun.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitRun).BeginInit();
            splitRun.Panel1.SuspendLayout();
            splitRun.Panel2.SuspendLayout();
            splitRun.SuspendLayout();
            runTopPanel.SuspendLayout();
            runButtonsFlow.SuspendLayout();
            SuspendLayout();
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 0);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(leftTopPanel);
            splitMain.Panel1.Controls.Add(leftBottomPanel);
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(tabMain);
            splitMain.Size = new Size(1319, 680);
            splitMain.SplitterDistance = 797;
            splitMain.SplitterWidth = 8;
            splitMain.TabIndex = 0;
            // 
            // leftTopPanel
            // 
            leftTopPanel.Controls.Add(lstConfigs);
            leftTopPanel.Dock = DockStyle.Fill;
            leftTopPanel.Location = new Point(0, 0);
            leftTopPanel.Name = "leftTopPanel";
            leftTopPanel.Padding = new Padding(10);
            leftTopPanel.Size = new Size(797, 610);
            leftTopPanel.TabIndex = 0;
            // 
            // lstConfigs
            // 
            lstConfigs.Dock = DockStyle.Fill;
            lstConfigs.IntegralHeight = false;
            lstConfigs.ItemHeight = 15;
            lstConfigs.Location = new Point(10, 10);
            lstConfigs.Name = "lstConfigs";
            lstConfigs.Size = new Size(777, 590);
            lstConfigs.TabIndex = 0;
            lstConfigs.SelectedIndexChanged += lstConfigs_SelectedIndexChanged;
            // 
            // leftBottomPanel
            // 
            leftBottomPanel.Controls.Add(leftButtonsFlow);
            leftBottomPanel.Dock = DockStyle.Bottom;
            leftBottomPanel.Location = new Point(0, 610);
            leftBottomPanel.Name = "leftBottomPanel";
            leftBottomPanel.Padding = new Padding(10);
            leftBottomPanel.Size = new Size(797, 70);
            leftBottomPanel.TabIndex = 1;
            // 
            // leftButtonsFlow
            // 
            leftButtonsFlow.Controls.Add(btnRefresh);
            leftButtonsFlow.Controls.Add(btnNew);
            leftButtonsFlow.Dock = DockStyle.Fill;
            leftButtonsFlow.Location = new Point(10, 10);
            leftButtonsFlow.Name = "leftButtonsFlow";
            leftButtonsFlow.Size = new Size(777, 50);
            leftButtonsFlow.TabIndex = 0;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(0, 0);
            btnRefresh.Margin = new Padding(0, 0, 10, 0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(95, 32);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "Atualizar";
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(105, 0);
            btnNew.Margin = new Padding(0, 0, 10, 0);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(95, 32);
            btnNew.TabIndex = 1;
            btnNew.Text = "Novo";
            btnNew.Click += btnNew_Click;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabGeneral);
            tabMain.Controls.Add(tabFields);
            tabMain.Controls.Add(tabSteps);
            tabMain.Controls.Add(tabRun);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(514, 680);
            tabMain.TabIndex = 0;
            // 
            // tabGeneral
            // 
            tabGeneral.Controls.Add(generalLayout);
            tabGeneral.Controls.Add(generalButtonsFlow);
            tabGeneral.Location = new Point(4, 24);
            tabGeneral.Name = "tabGeneral";
            tabGeneral.Padding = new Padding(10);
            tabGeneral.Size = new Size(506, 652);
            tabGeneral.TabIndex = 0;
            tabGeneral.Text = "Geral";
            // 
            // generalLayout
            // 
            generalLayout.ColumnCount = 2;
            generalLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            generalLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            generalLayout.Controls.Add(lblName, 0, 0);
            generalLayout.Controls.Add(txtName, 1, 0);
            generalLayout.Controls.Add(lblStartUrl, 0, 1);
            generalLayout.Controls.Add(txtStartUrl, 1, 1);
            generalLayout.Controls.Add(chkHeadless, 1, 2);
            generalLayout.Controls.Add(lblTimeout, 0, 3);
            generalLayout.Controls.Add(numTimeout, 1, 3);
            generalLayout.Controls.Add(lblUserAgent, 0, 4);
            generalLayout.Controls.Add(txtUserAgent, 1, 4);
            generalLayout.Controls.Add(lblDelimiter, 0, 5);
            generalLayout.Controls.Add(txtDelimiter, 1, 5);
            generalLayout.Controls.Add(lblFileTemplate, 0, 6);
            generalLayout.Controls.Add(txtFileTemplate, 1, 6);
            generalLayout.Dock = DockStyle.Fill;
            generalLayout.Location = new Point(10, 10);
            generalLayout.Name = "generalLayout";
            generalLayout.RowCount = 8;
            generalLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            generalLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            generalLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            generalLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            generalLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            generalLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            generalLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            generalLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            generalLayout.Size = new Size(486, 584);
            generalLayout.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.Location = new Point(3, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(100, 23);
            lblName.TabIndex = 0;
            lblName.Text = "Nome:";
            lblName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtName
            // 
            txtName.Dock = DockStyle.Fill;
            txtName.Location = new Point(143, 3);
            txtName.Name = "txtName";
            txtName.Size = new Size(340, 23);
            txtName.TabIndex = 1;
            // 
            // lblStartUrl
            // 
            lblStartUrl.Location = new Point(3, 36);
            lblStartUrl.Name = "lblStartUrl";
            lblStartUrl.Size = new Size(100, 23);
            lblStartUrl.TabIndex = 2;
            lblStartUrl.Text = "StartUrl:";
            lblStartUrl.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtStartUrl
            // 
            txtStartUrl.Dock = DockStyle.Fill;
            txtStartUrl.Location = new Point(143, 39);
            txtStartUrl.Name = "txtStartUrl";
            txtStartUrl.Size = new Size(340, 23);
            txtStartUrl.TabIndex = 3;
            // 
            // chkHeadless
            // 
            chkHeadless.Dock = DockStyle.Left;
            chkHeadless.Location = new Point(143, 75);
            chkHeadless.Name = "chkHeadless";
            chkHeadless.Size = new Size(74, 30);
            chkHeadless.TabIndex = 5;
            chkHeadless.Text = "Headless (sem interface)";
            // 
            // lblTimeout
            // 
            lblTimeout.Location = new Point(3, 108);
            lblTimeout.Name = "lblTimeout";
            lblTimeout.Size = new Size(100, 23);
            lblTimeout.TabIndex = 6;
            lblTimeout.Text = "Timeout (s):";
            lblTimeout.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numTimeout
            // 
            numTimeout.Dock = DockStyle.Left;
            numTimeout.Location = new Point(143, 111);
            numTimeout.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numTimeout.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numTimeout.Name = "numTimeout";
            numTimeout.Size = new Size(74, 23);
            numTimeout.TabIndex = 7;
            numTimeout.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // lblUserAgent
            // 
            lblUserAgent.Location = new Point(3, 144);
            lblUserAgent.Name = "lblUserAgent";
            lblUserAgent.Size = new Size(100, 23);
            lblUserAgent.TabIndex = 8;
            lblUserAgent.Text = "User-Agent:";
            lblUserAgent.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtUserAgent
            // 
            txtUserAgent.Dock = DockStyle.Fill;
            txtUserAgent.Location = new Point(143, 147);
            txtUserAgent.Name = "txtUserAgent";
            txtUserAgent.Size = new Size(340, 23);
            txtUserAgent.TabIndex = 9;
            // 
            // lblDelimiter
            // 
            lblDelimiter.Location = new Point(3, 180);
            lblDelimiter.Name = "lblDelimiter";
            lblDelimiter.Size = new Size(100, 23);
            lblDelimiter.TabIndex = 10;
            lblDelimiter.Text = "CSV Delimitador:";
            lblDelimiter.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtDelimiter
            // 
            txtDelimiter.Dock = DockStyle.Left;
            txtDelimiter.Location = new Point(143, 183);
            txtDelimiter.Name = "txtDelimiter";
            txtDelimiter.Size = new Size(74, 23);
            txtDelimiter.TabIndex = 11;
            txtDelimiter.Text = ";";
            // 
            // lblFileTemplate
            // 
            lblFileTemplate.Location = new Point(3, 216);
            lblFileTemplate.Name = "lblFileTemplate";
            lblFileTemplate.Size = new Size(100, 23);
            lblFileTemplate.TabIndex = 12;
            lblFileTemplate.Text = "Nome CSV:";
            lblFileTemplate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtFileTemplate
            // 
            txtFileTemplate.Dock = DockStyle.Fill;
            txtFileTemplate.Location = new Point(143, 219);
            txtFileTemplate.Name = "txtFileTemplate";
            txtFileTemplate.Size = new Size(340, 23);
            txtFileTemplate.TabIndex = 13;
            txtFileTemplate.Text = "resultado_{yyyyMMdd_HHmmss}.csv";
            // 
            // generalButtonsFlow
            // 
            generalButtonsFlow.Controls.Add(btnSaveConfig);
            generalButtonsFlow.Dock = DockStyle.Bottom;
            generalButtonsFlow.Location = new Point(10, 594);
            generalButtonsFlow.Name = "generalButtonsFlow";
            generalButtonsFlow.Size = new Size(486, 48);
            generalButtonsFlow.TabIndex = 1;
            generalButtonsFlow.WrapContents = false;
            // 
            // btnSaveConfig
            // 
            btnSaveConfig.Location = new Point(0, 6);
            btnSaveConfig.Margin = new Padding(0, 6, 10, 0);
            btnSaveConfig.Name = "btnSaveConfig";
            btnSaveConfig.Size = new Size(120, 32);
            btnSaveConfig.TabIndex = 0;
            btnSaveConfig.Text = "Salvar Config";
            btnSaveConfig.Click += btnSaveConfig_Click;
            // 
            // tabFields
            // 
            tabFields.Controls.Add(gridFields);
            tabFields.Controls.Add(fieldsTopPanel);
            tabFields.Location = new Point(4, 24);
            tabFields.Name = "tabFields";
            tabFields.Padding = new Padding(10);
            tabFields.Size = new Size(506, 652);
            tabFields.TabIndex = 1;
            tabFields.Text = "Campos (CSV)";
            // 
            // gridFields
            // 
            gridFields.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridFields.Dock = DockStyle.Fill;
            gridFields.Location = new Point(10, 56);
            gridFields.Name = "gridFields";
            gridFields.Size = new Size(486, 586);
            gridFields.TabIndex = 0;
            // 
            // fieldsTopPanel
            // 
            fieldsTopPanel.Controls.Add(fieldsButtonsFlow);
            fieldsTopPanel.Dock = DockStyle.Top;
            fieldsTopPanel.Location = new Point(10, 10);
            fieldsTopPanel.Name = "fieldsTopPanel";
            fieldsTopPanel.Size = new Size(486, 46);
            fieldsTopPanel.TabIndex = 1;
            // 
            // fieldsButtonsFlow
            // 
            fieldsButtonsFlow.Controls.Add(btnFieldAdd);
            fieldsButtonsFlow.Controls.Add(btnFieldRemove);
            fieldsButtonsFlow.Dock = DockStyle.Fill;
            fieldsButtonsFlow.Location = new Point(0, 0);
            fieldsButtonsFlow.Name = "fieldsButtonsFlow";
            fieldsButtonsFlow.Size = new Size(486, 46);
            fieldsButtonsFlow.TabIndex = 0;
            fieldsButtonsFlow.WrapContents = false;
            // 
            // btnFieldAdd
            // 
            btnFieldAdd.Location = new Point(0, 6);
            btnFieldAdd.Margin = new Padding(0, 6, 10, 0);
            btnFieldAdd.Name = "btnFieldAdd";
            btnFieldAdd.Size = new Size(100, 32);
            btnFieldAdd.TabIndex = 0;
            btnFieldAdd.Text = "+ Campo";
            btnFieldAdd.Click += btnFieldAdd_Click;
            // 
            // btnFieldRemove
            // 
            btnFieldRemove.Location = new Point(110, 6);
            btnFieldRemove.Margin = new Padding(0, 6, 10, 0);
            btnFieldRemove.Name = "btnFieldRemove";
            btnFieldRemove.Size = new Size(100, 32);
            btnFieldRemove.TabIndex = 1;
            btnFieldRemove.Text = "- Remover";
            btnFieldRemove.Click += btnFieldRemove_Click;
            // 
            // tabSteps
            // 
            tabSteps.Controls.Add(gridSteps);
            tabSteps.Controls.Add(stepsTopPanel);
            tabSteps.Location = new Point(4, 24);
            tabSteps.Name = "tabSteps";
            tabSteps.Padding = new Padding(10);
            tabSteps.Size = new Size(506, 652);
            tabSteps.TabIndex = 2;
            tabSteps.Text = "Steps (Fluxo)";
            // 
            // gridSteps
            // 
            gridSteps.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridSteps.Dock = DockStyle.Fill;
            gridSteps.Location = new Point(10, 56);
            gridSteps.Name = "gridSteps";
            gridSteps.Size = new Size(486, 586);
            gridSteps.TabIndex = 0;
            // 
            // stepsTopPanel
            // 
            stepsTopPanel.Controls.Add(stepsButtonsFlow);
            stepsTopPanel.Dock = DockStyle.Top;
            stepsTopPanel.Location = new Point(10, 10);
            stepsTopPanel.Name = "stepsTopPanel";
            stepsTopPanel.Size = new Size(486, 46);
            stepsTopPanel.TabIndex = 1;
            // 
            // stepsButtonsFlow
            // 
            stepsButtonsFlow.Controls.Add(btnStepAdd);
            stepsButtonsFlow.Controls.Add(btnStepRemove);
            stepsButtonsFlow.Controls.Add(btnEditExtractRow);
            stepsButtonsFlow.Dock = DockStyle.Fill;
            stepsButtonsFlow.Location = new Point(0, 0);
            stepsButtonsFlow.Name = "stepsButtonsFlow";
            stepsButtonsFlow.Size = new Size(486, 46);
            stepsButtonsFlow.TabIndex = 0;
            stepsButtonsFlow.WrapContents = false;
            // 
            // btnStepAdd
            // 
            btnStepAdd.Location = new Point(0, 6);
            btnStepAdd.Margin = new Padding(0, 6, 10, 0);
            btnStepAdd.Name = "btnStepAdd";
            btnStepAdd.Size = new Size(100, 32);
            btnStepAdd.TabIndex = 0;
            btnStepAdd.Text = "+ Step";
            btnStepAdd.Click += btnStepAdd_Click;
            // 
            // btnStepRemove
            // 
            btnStepRemove.Location = new Point(110, 6);
            btnStepRemove.Margin = new Padding(0, 6, 10, 0);
            btnStepRemove.Name = "btnStepRemove";
            btnStepRemove.Size = new Size(100, 32);
            btnStepRemove.TabIndex = 1;
            btnStepRemove.Text = "- Remover";
            btnStepRemove.Click += btnStepRemove_Click;
            // 
            // btnEditExtractRow
            // 
            btnEditExtractRow.Location = new Point(220, 6);
            btnEditExtractRow.Margin = new Padding(0, 6, 10, 0);
            btnEditExtractRow.Name = "btnEditExtractRow";
            btnEditExtractRow.Size = new Size(150, 32);
            btnEditExtractRow.TabIndex = 2;
            btnEditExtractRow.Text = "Editar ExtractRow...";
            btnEditExtractRow.Click += btnEditExtractRow_Click;
            // 
            // tabRun
            // 
            tabRun.Controls.Add(splitRun);
            tabRun.Location = new Point(4, 24);
            tabRun.Name = "tabRun";
            tabRun.Padding = new Padding(10);
            tabRun.Size = new Size(506, 652);
            tabRun.TabIndex = 3;
            tabRun.Text = "Execução / Logs";
            // 
            // splitRun
            // 
            splitRun.Dock = DockStyle.Fill;
            splitRun.Location = new Point(10, 10);
            splitRun.Name = "splitRun";
            splitRun.Orientation = Orientation.Horizontal;
            // 
            // splitRun.Panel1
            // 
            splitRun.Panel1.Controls.Add(runTopPanel);
            // 
            // splitRun.Panel2
            // 
            splitRun.Panel2.Controls.Add(txtLog);
            splitRun.Size = new Size(486, 632);
            splitRun.SplitterDistance = 291;
            splitRun.TabIndex = 0;
            // 
            // runTopPanel
            // 
            runTopPanel.Controls.Add(runButtonsFlow);
            runTopPanel.Dock = DockStyle.Fill;
            runTopPanel.Location = new Point(0, 0);
            runTopPanel.Name = "runTopPanel";
            runTopPanel.Size = new Size(486, 291);
            runTopPanel.TabIndex = 0;
            // 
            // runButtonsFlow
            // 
            runButtonsFlow.Controls.Add(btnRun);
            runButtonsFlow.Controls.Add(btnOpenOutputFolder);
            runButtonsFlow.Dock = DockStyle.Fill;
            runButtonsFlow.Location = new Point(0, 0);
            runButtonsFlow.Name = "runButtonsFlow";
            runButtonsFlow.Size = new Size(486, 291);
            runButtonsFlow.TabIndex = 0;
            runButtonsFlow.WrapContents = false;
            // 
            // btnRun
            // 
            btnRun.Location = new Point(0, 10);
            btnRun.Margin = new Padding(0, 10, 10, 0);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(140, 34);
            btnRun.TabIndex = 0;
            btnRun.Text = "Rodar Scraping";
            btnRun.Click += btnRun_Click;
            // 
            // btnOpenOutputFolder
            // 
            btnOpenOutputFolder.Location = new Point(150, 10);
            btnOpenOutputFolder.Margin = new Padding(0, 10, 10, 0);
            btnOpenOutputFolder.Name = "btnOpenOutputFolder";
            btnOpenOutputFolder.Size = new Size(120, 34);
            btnOpenOutputFolder.TabIndex = 1;
            btnOpenOutputFolder.Text = "Abrir Output";
            btnOpenOutputFolder.Click += btnOpenOutputFolder_Click;
            // 
            // txtLog
            // 
            txtLog.Dock = DockStyle.Fill;
            txtLog.Font = new Font("Consolas", 10F);
            txtLog.Location = new Point(0, 0);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ScrollBars = ScrollBars.Both;
            txtLog.Size = new Size(486, 337);
            txtLog.TabIndex = 0;
            txtLog.WordWrap = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1319, 680);
            Controls.Add(splitMain);
            MinimumSize = new Size(980, 560);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Generic Selenium Scraper (JSON Config Builder)";
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            leftTopPanel.ResumeLayout(false);
            leftBottomPanel.ResumeLayout(false);
            leftButtonsFlow.ResumeLayout(false);
            tabMain.ResumeLayout(false);
            tabGeneral.ResumeLayout(false);
            generalLayout.ResumeLayout(false);
            generalLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTimeout).EndInit();
            generalButtonsFlow.ResumeLayout(false);
            tabFields.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridFields).EndInit();
            fieldsTopPanel.ResumeLayout(false);
            fieldsButtonsFlow.ResumeLayout(false);
            tabSteps.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridSteps).EndInit();
            stepsTopPanel.ResumeLayout(false);
            stepsButtonsFlow.ResumeLayout(false);
            tabRun.ResumeLayout(false);
            splitRun.Panel1.ResumeLayout(false);
            splitRun.Panel2.ResumeLayout(false);
            splitRun.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitRun).EndInit();
            splitRun.ResumeLayout(false);
            runTopPanel.ResumeLayout(false);
            runButtonsFlow.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}