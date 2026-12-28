namespace CokluYapayZekaFikirKarsilastirma
{
    partial class KarsilastirmaForm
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            rtbQuestion = new RichTextBox();
            rtbAgreement = new RichTextBox();
            rtbDisagreement = new RichTextBox();
            dgvStances = new DataGridView();
            prgAnalysis = new ProgressBar();
            btnRefresh = new Button();
            btnExport = new Button();
            btnBack = new Button();
            saveFileDialogExport = new SaveFileDialog();
            label2 = new Label();
            label3 = new Label();
            rtbSummary = new RichTextBox();
            label4 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStances).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // rtbQuestion
            // 
            rtbQuestion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rtbQuestion.BackColor = Color.White;
            rtbQuestion.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            rtbQuestion.Location = new Point(35, 72);
            rtbQuestion.Margin = new Padding(3, 2, 3, 2);
            rtbQuestion.Name = "rtbQuestion";
            rtbQuestion.ReadOnly = true;
            rtbQuestion.Size = new Size(1263, 54);
            rtbQuestion.TabIndex = 0;
            rtbQuestion.Text = "";
            // 
            // rtbAgreement
            // 
            rtbAgreement.BackColor = Color.White;
            rtbAgreement.BorderStyle = BorderStyle.FixedSingle;
            rtbAgreement.Dock = DockStyle.Fill;
            rtbAgreement.Font = new Font("Segoe UI", 11.25F);
            rtbAgreement.ForeColor = Color.Black;
            rtbAgreement.Location = new Point(3, 30);
            rtbAgreement.Margin = new Padding(3, 2, 3, 2);
            rtbAgreement.Name = "rtbAgreement";
            rtbAgreement.ReadOnly = true;
            rtbAgreement.Size = new Size(415, 423);
            rtbAgreement.TabIndex = 1;
            rtbAgreement.Text = "";
            // 
            // rtbDisagreement
            // 
            rtbDisagreement.BackColor = Color.White;
            rtbDisagreement.BorderStyle = BorderStyle.FixedSingle;
            rtbDisagreement.Dock = DockStyle.Fill;
            rtbDisagreement.Font = new Font("Segoe UI", 11.25F);
            rtbDisagreement.ForeColor = Color.Black;
            rtbDisagreement.Location = new Point(424, 30);
            rtbDisagreement.Margin = new Padding(3, 2, 3, 2);
            rtbDisagreement.Name = "rtbDisagreement";
            rtbDisagreement.ReadOnly = true;
            rtbDisagreement.Size = new Size(415, 423);
            rtbDisagreement.TabIndex = 2;
            rtbDisagreement.Text = "";
            // 
            // dgvStances
            // 
            dgvStances.AllowUserToAddRows = false;
            dgvStances.AllowUserToDeleteRows = false;
            dgvStances.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStances.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStances.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvStances.BackgroundColor = Color.White;
            dgvStances.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.Gainsboro;
            dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.Gainsboro;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvStances.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvStances.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvStances.DefaultCellStyle = dataGridViewCellStyle4;
            dgvStances.EnableHeadersVisualStyles = false;
            dgvStances.GridColor = Color.Gainsboro;
            dgvStances.Location = new Point(38, 601);
            dgvStances.Margin = new Padding(3, 2, 3, 2);
            dgvStances.Name = "dgvStances";
            dgvStances.ReadOnly = true;
            dgvStances.RowHeadersVisible = false;
            dgvStances.RowHeadersWidth = 51;
            dgvStances.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStances.Size = new Size(1263, 181);
            dgvStances.TabIndex = 4;
            // 
            // prgAnalysis
            // 
            prgAnalysis.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            prgAnalysis.Location = new Point(38, 799);
            prgAnalysis.Margin = new Padding(3, 2, 3, 2);
            prgAnalysis.MarqueeAnimationSpeed = 30;
            prgAnalysis.Name = "prgAnalysis";
            prgAnalysis.Size = new Size(1263, 16);
            prgAnalysis.Style = ProgressBarStyle.Marquee;
            prgAnalysis.TabIndex = 5;
            prgAnalysis.Visible = false;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRefresh.BackColor = Color.SteelBlue;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(985, 829);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(140, 42);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExport.BackColor = Color.SeaGreen;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(1158, 829);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(140, 42);
            btnExport.TabIndex = 7;
            btnExport.Text = "Dışa Aktar";
            btnExport.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBack.BackColor = Color.DimGray;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(38, 829);
            btnBack.Margin = new Padding(3, 2, 3, 2);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(140, 42);
            btnBack.TabIndex = 8;
            btnBack.Text = "Geri";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.BackColor = SystemColors.Control;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold);
            label2.ForeColor = Color.SeaGreen;
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(415, 28);
            label2.TabIndex = 10;
            label2.Text = "Uzlaşı";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.BackColor = SystemColors.Control;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold);
            label3.ForeColor = Color.IndianRed;
            label3.Location = new Point(424, 0);
            label3.Name = "label3";
            label3.Size = new Size(415, 28);
            label3.TabIndex = 11;
            label3.Text = "Çelişki";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // rtbSummary
            // 
            rtbSummary.BackColor = Color.White;
            rtbSummary.BorderStyle = BorderStyle.FixedSingle;
            rtbSummary.Dock = DockStyle.Fill;
            rtbSummary.Font = new Font("Segoe UI", 11.25F);
            rtbSummary.ForeColor = Color.Black;
            rtbSummary.Location = new Point(845, 30);
            rtbSummary.Margin = new Padding(3, 2, 3, 2);
            rtbSummary.Name = "rtbSummary";
            rtbSummary.ReadOnly = true;
            rtbSummary.Size = new Size(415, 423);
            rtbSummary.TabIndex = 3;
            rtbSummary.Text = "";
            // 
            // label4
            // 
            label4.BackColor = SystemColors.Control;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold);
            label4.ForeColor = Color.SteelBlue;
            label4.Location = new Point(845, 0);
            label4.Name = "label4";
            label4.Size = new Size(415, 28);
            label4.TabIndex = 12;
            label4.Text = "Özet";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Controls.Add(label2, 0, 0);
            tableLayoutPanel1.Controls.Add(label4, 2, 0);
            tableLayoutPanel1.Controls.Add(label3, 1, 0);
            tableLayoutPanel1.Controls.Add(rtbAgreement, 0, 1);
            tableLayoutPanel1.Controls.Add(rtbDisagreement, 1, 1);
            tableLayoutPanel1.Controls.Add(rtbSummary, 2, 1);
            tableLayoutPanel1.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tableLayoutPanel1.Location = new Point(38, 119);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1263, 455);
            tableLayoutPanel1.TabIndex = 13;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.Location = new Point(38, 25);
            label5.Name = "label5";
            label5.Size = new Size(1000, 45);
            label5.TabIndex = 14;
            label5.Text = "Cevapların Karşılaştırılması";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // KarsilastirmaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1334, 919);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(btnBack);
            Controls.Add(btnExport);
            Controls.Add(btnRefresh);
            Controls.Add(prgAnalysis);
            Controls.Add(dgvStances);
            Controls.Add(rtbQuestion);
            Controls.Add(label5);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ForeColor = Color.Black;
            Margin = new Padding(3, 2, 3, 2);
            MinimumSize = new Size(1000, 731);
            Name = "KarsilastirmaForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cevapların Karşılaştırılması";
            ((System.ComponentModel.ISupportInitialize)dgvStances).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox rtbQuestion;
        private RichTextBox rtbAgreement;
        private RichTextBox rtbDisagreement;
        private DataGridView dgvStances;
        private ProgressBar prgAnalysis;
        private Button btnRefresh;
        private Button btnExport;
        private Button btnBack;
        private SaveFileDialog saveFileDialogExport;
        private Label label2;
        private Label label3;
        private RichTextBox rtbSummary;
        private Label label4;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label5;
    }
}