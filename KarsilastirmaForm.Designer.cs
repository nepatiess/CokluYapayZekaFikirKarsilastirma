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
            ((System.ComponentModel.ISupportInitialize)dgvStances).BeginInit();
            SuspendLayout();
            // 
            // rtbQuestion
            // 
            rtbQuestion.Location = new Point(10, 29);
            rtbQuestion.Margin = new Padding(3, 2, 3, 2);
            rtbQuestion.Name = "rtbQuestion";
            rtbQuestion.Size = new Size(1312, 54);
            rtbQuestion.TabIndex = 0;
            rtbQuestion.Text = "";
            // 
            // rtbAgreement
            // 
            rtbAgreement.Location = new Point(10, 131);
            rtbAgreement.Margin = new Padding(3, 2, 3, 2);
            rtbAgreement.Name = "rtbAgreement";
            rtbAgreement.Size = new Size(440, 505);
            rtbAgreement.TabIndex = 1;
            rtbAgreement.Text = "";
            // 
            // rtbDisagreement
            // 
            rtbDisagreement.Location = new Point(456, 131);
            rtbDisagreement.Margin = new Padding(3, 2, 3, 2);
            rtbDisagreement.Name = "rtbDisagreement";
            rtbDisagreement.Size = new Size(430, 505);
            rtbDisagreement.TabIndex = 2;
            rtbDisagreement.Text = "";
            // 
            // dgvStances
            // 
            dgvStances.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStances.Location = new Point(38, 660);
            dgvStances.Margin = new Padding(3, 2, 3, 2);
            dgvStances.Name = "dgvStances";
            dgvStances.RowHeadersWidth = 51;
            dgvStances.Size = new Size(1263, 141);
            dgvStances.TabIndex = 4;
            // 
            // prgAnalysis
            // 
            prgAnalysis.Location = new Point(158, 829);
            prgAnalysis.Margin = new Padding(3, 2, 3, 2);
            prgAnalysis.Name = "prgAnalysis";
            prgAnalysis.Size = new Size(109, 25);
            prgAnalysis.TabIndex = 5;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(1123, 829);
            btnRefresh.Margin = new Padding(3, 2, 3, 2);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(82, 25);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(1219, 829);
            btnExport.Margin = new Padding(3, 2, 3, 2);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(82, 25);
            btnExport.TabIndex = 7;
            btnExport.Text = "Dışa Aktar";
            btnExport.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(38, 829);
            btnBack.Margin = new Padding(3, 2, 3, 2);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(82, 25);
            btnBack.TabIndex = 8;
            btnBack.Text = "Geri";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(38, 17);
            label1.TabIndex = 9;
            label1.Text = "Soru:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 112);
            label2.Name = "label2";
            label2.Size = new Size(42, 17);
            label2.TabIndex = 10;
            label2.Text = "Uzlaşı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(456, 112);
            label3.Name = "label3";
            label3.Size = new Size(44, 17);
            label3.TabIndex = 11;
            label3.Text = "Çelişki";
            // 
            // rtbSummary
            // 
            rtbSummary.Location = new Point(892, 131);
            rtbSummary.Margin = new Padding(3, 2, 3, 2);
            rtbSummary.Name = "rtbSummary";
            rtbSummary.Size = new Size(430, 505);
            rtbSummary.TabIndex = 3;
            rtbSummary.Text = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(892, 112);
            label4.Name = "label4";
            label4.Size = new Size(35, 17);
            label4.TabIndex = 12;
            label4.Text = "Özet";
            // 
            // KarsilastirmaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1334, 919);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnBack);
            Controls.Add(btnExport);
            Controls.Add(btnRefresh);
            Controls.Add(prgAnalysis);
            Controls.Add(dgvStances);
            Controls.Add(rtbSummary);
            Controls.Add(rtbDisagreement);
            Controls.Add(rtbAgreement);
            Controls.Add(rtbQuestion);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            Margin = new Padding(3, 2, 3, 2);
            MinimumSize = new Size(1000, 731);
            Name = "KarsilastirmaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cevapların Karşılaştırılması";
            ((System.ComponentModel.ISupportInitialize)dgvStances).EndInit();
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
    }
}