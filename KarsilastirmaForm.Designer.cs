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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            rtbQuestion = new RichTextBox();
            rtbAgreement = new RichTextBox();
            rtbDisagreement = new RichTextBox();
            dgvStances = new DataGridView();
            prgAnalysis = new ProgressBar();
            btnRefresh = new Button();
            btnExport = new Button();
            btnBack = new Button();
            saveFileDialogExport = new SaveFileDialog();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            rtbSummary = new RichTextBox();
            label4 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)dgvStances).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // rtbQuestion
            // 
            rtbQuestion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rtbQuestion.BackColor = Color.White;
            rtbQuestion.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            rtbQuestion.Location = new Point(38, 49);
            rtbQuestion.Margin = new Padding(3, 2, 3, 2);
            rtbQuestion.Name = "rtbQuestion";
            rtbQuestion.ReadOnly = true;
            rtbQuestion.Size = new Size(1263, 54);
            rtbQuestion.TabIndex = 0;
            rtbQuestion.Text = "";
            // 
            // rtbAgreement
            // 
            rtbAgreement.Dock = DockStyle.Fill;
            rtbAgreement.Font = new Font("Segoe UI", 11.25F);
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
            rtbDisagreement.Dock = DockStyle.Fill;
            rtbDisagreement.Font = new Font("Segoe UI", 11.25F);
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
            dgvStances.BackgroundColor = Color.LightGray;
            dgvStances.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvStances.DefaultCellStyle = dataGridViewCellStyle1;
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
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = SystemColors.HighlightText;
            btnRefresh.Location = new Point(1087, 829);
            btnRefresh.Margin = new Padding(3, 2, 3, 2);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 38);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExport.BackColor = Color.SeaGreen;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.ForeColor = SystemColors.ButtonHighlight;
            btnExport.Location = new Point(1199, 829);
            btnExport.Margin = new Padding(3, 2, 3, 2);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(102, 38);
            btnExport.TabIndex = 7;
            btnExport.Text = "Dışa Aktar";
            btnExport.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Location = new Point(38, 829);
            btnBack.Margin = new Padding(3, 2, 3, 2);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(89, 38);
            btnBack.TabIndex = 8;
            btnBack.Text = "Geri";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 21);
            label1.Name = "label1";
            label1.Size = new Size(38, 17);
            label1.TabIndex = 9;
            label1.Text = "Soru:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.BackColor = Color.PaleGreen;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(185, 3);
            label2.Name = "label2";
            label2.Size = new Size(51, 21);
            label2.TabIndex = 10;
            label2.Text = "Uzlaşı";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.BackColor = Color.RosyBrown;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(604, 3);
            label3.Name = "label3";
            label3.Size = new Size(55, 21);
            label3.TabIndex = 11;
            label3.Text = "Çelişki";
            // 
            // rtbSummary
            // 
            rtbSummary.Dock = DockStyle.Fill;
            rtbSummary.Font = new Font("Segoe UI", 11.25F);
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
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.BackColor = Color.LightSteelBlue;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(1031, 3);
            label4.Name = "label4";
            label4.Size = new Size(42, 21);
            label4.TabIndex = 12;
            label4.Text = "Özet";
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
            // KarsilastirmaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1334, 919);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(label1);
            Controls.Add(btnBack);
            Controls.Add(btnExport);
            Controls.Add(btnRefresh);
            Controls.Add(prgAnalysis);
            Controls.Add(dgvStances);
            Controls.Add(rtbQuestion);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            Margin = new Padding(3, 2, 3, 2);
            MinimumSize = new Size(1000, 731);
            Name = "KarsilastirmaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cevapların Karşılaştırılması";
            ((System.ComponentModel.ISupportInitialize)dgvStances).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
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
        private Label label1;
        private Label label2;
        private Label label3;
        private RichTextBox rtbSummary;
        private Label label4;
        private TableLayoutPanel tableLayoutPanel1;
    }
}