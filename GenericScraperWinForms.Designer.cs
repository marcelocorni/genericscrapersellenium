using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms;

namespace GenericScraperWinForms
{
    partial class ExtractRowEditorForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblRowContainer;
        private System.Windows.Forms.TextBox txtRowContainerXPath;
        private System.Windows.Forms.DataGridView gridRowFields;

        private System.Windows.Forms.FlowLayoutPanel topButtons;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;

        private System.Windows.Forms.FlowLayoutPanel bottomButtons;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblRowContainer = new System.Windows.Forms.Label();
            txtRowContainerXPath = new System.Windows.Forms.TextBox();
            gridRowFields = new System.Windows.Forms.DataGridView();
            topButtons = new System.Windows.Forms.FlowLayoutPanel();
            btnAdd = new System.Windows.Forms.Button();
            btnRemove = new System.Windows.Forms.Button();
            bottomButtons = new System.Windows.Forms.FlowLayoutPanel();
            btnOk = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)gridRowFields).BeginInit();
            topButtons.SuspendLayout();
            bottomButtons.SuspendLayout();
            SuspendLayout();

            // Form
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 520);
            MinimumSize = new System.Drawing.Size(780, 480);
            Text = "Editar ExtractRow";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            // lblRowContainer
            lblRowContainer.Text = "RowContainerXPath:";
            lblRowContainer.AutoSize = true;
            lblRowContainer.Location = new System.Drawing.Point(12, 14);

            // txtRowContainerXPath
            txtRowContainerXPath.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            txtRowContainerXPath.Location = new System.Drawing.Point(140, 10);
            txtRowContainerXPath.Size = new System.Drawing.Size(740, 23);

            // topButtons
            topButtons.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            topButtons.Location = new System.Drawing.Point(12, 44);
            topButtons.Size = new System.Drawing.Size(868, 40);
            topButtons.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            topButtons.WrapContents = false;

            // btnAdd
            btnAdd.Text = "+ Campo";
            btnAdd.Width = 100;
            btnAdd.Height = 32;
            btnAdd.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            btnAdd.Click += btnAdd_Click;

            // btnRemove
            btnRemove.Text = "- Remover";
            btnRemove.Width = 100;
            btnRemove.Height = 32;
            btnRemove.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            btnRemove.Click += btnRemove_Click;

            topButtons.Controls.Add(btnAdd);
            topButtons.Controls.Add(btnRemove);

            // gridRowFields
            gridRowFields.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            gridRowFields.Location = new System.Drawing.Point(12, 88);
            gridRowFields.Size = new System.Drawing.Size(868, 370);
            gridRowFields.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // bottomButtons
            bottomButtons.Anchor =
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right;
            bottomButtons.Location = new System.Drawing.Point(560, 468);
            bottomButtons.Size = new System.Drawing.Size(320, 40);
            bottomButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            bottomButtons.WrapContents = false;

            // btnOk
            btnOk.Text = "OK";
            btnOk.Width = 90;
            btnOk.Height = 32;
            btnOk.Margin = new System.Windows.Forms.Padding(10, 4, 0, 0);
            btnOk.Click += btnOk_Click;

            // btnCancel
            btnCancel.Text = "Cancelar";
            btnCancel.Width = 90;
            btnCancel.Height = 32;
            btnCancel.Margin = new System.Windows.Forms.Padding(10, 4, 0, 0);
            btnCancel.Click += btnCancel_Click;

            bottomButtons.Controls.Add(btnOk);
            bottomButtons.Controls.Add(btnCancel);

            // Add controls
            Controls.Add(lblRowContainer);
            Controls.Add(txtRowContainerXPath);
            Controls.Add(topButtons);
            Controls.Add(gridRowFields);
            Controls.Add(bottomButtons);

            ((System.ComponentModel.ISupportInitialize)gridRowFields).EndInit();
            topButtons.ResumeLayout(false);
            bottomButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}