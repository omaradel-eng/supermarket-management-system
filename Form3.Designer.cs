namespace WinFormsApp11
{
    partial class FormReports
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelChart = new Panel();
            dgvReport = new DataGridView();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            panelCategoryChart = new Panel();
            panelChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // panelChart
            // 
            panelChart.BackColor = SystemColors.ButtonHighlight;
            panelChart.Controls.Add(dgvReport);
            panelChart.Dock = DockStyle.Right;
            panelChart.Location = new Point(557, 0);
            panelChart.Name = "panelChart";
            panelChart.Size = new Size(531, 823);
            panelChart.TabIndex = 0;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Dock = DockStyle.Bottom;
            dgvReport.Location = new Point(0, 635);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersWidth = 51;
            dgvReport.Size = new Size(531, 188);
            dgvReport.TabIndex = 0;
            // 
            // panelCategoryChart
            // 
            panelCategoryChart.BackColor = SystemColors.ButtonHighlight;
            panelCategoryChart.Location = new Point(0, 0);
            panelCategoryChart.Name = "panelCategoryChart";
            panelCategoryChart.Size = new Size(563, 823);
            panelCategoryChart.TabIndex = 1;
            // 
            // FormReports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_12_03_at_18_16_21__1_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1088, 823);
            Controls.Add(panelCategoryChart);
            Controls.Add(panelChart);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormReports";
            Text = "FormReports";
            Load += formproduct_Load;
            panelChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelChart;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Panel panelCategoryChart;
        private DataGridView dgvReport;
    }
}