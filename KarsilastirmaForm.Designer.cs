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
            rtbSummary = new RichTextBox();
            dgvStances = new DataGridView();
            prgAnalysis = new ProgressBar();
            btnRefresh = new Button();
            btnExport = new Button();
            btnBack = new Button();
            saveFileDialogExport = new SaveFileDialog();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStances).BeginInit();
            SuspendLayout();
            // 
            // rtbQuestion
            // 
            rtbQuestion.Location = new Point(12, 35);
            rtbQuestion.Name = "rtbQuestion";
            rtbQuestion.Size = new Size(806, 53);
            rtbQuestion.TabIndex = 0;
            rtbQuestion.Text = "";
            // 
            // rtbAgreement
            // 
            rtbAgreement.Location = new Point(12, 123);
            rtbAgreement.Name = "rtbAgreement";
            rtbAgreement.Size = new Size(262, 120);
            rtbAgreement.TabIndex = 1;
            rtbAgreement.Text = "";
           
            // 
            // rtbDisagreement
            // 
            rtbDisagreement.Location = new Point(280, 123);
            rtbDisagreement.Name = "rtbDisagreement";
            rtbDisagreement.Size = new Size(270, 120);
            rtbDisagreement.TabIndex = 2;
            rtbDisagreement.Text = "";
            // 
            // rtbSummary
            // 
            rtbSummary.Location = new Point(556, 123);
            rtbSummary.Name = "rtbSummary";
            rtbSummary.Size = new Size(262, 120);
            rtbSummary.TabIndex = 3;
            rtbSummary.Text = "";
            // 
            // dgvStances
            // 
            dgvStances.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStances.Location = new Point(12, 260);
            dgvStances.Name = "dgvStances";
            dgvStances.RowHeadersWidth = 51;
            dgvStances.Size = new Size(538, 138);
            dgvStances.TabIndex = 4;
            // 
            // prgAnalysis
            // 
            prgAnalysis.Location = new Point(149, 432);
            prgAnalysis.Name = "prgAnalysis";
            prgAnalysis.Size = new Size(125, 29);
            prgAnalysis.TabIndex = 5;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(615, 432);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(724, 432);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(94, 29);
            btnExport.TabIndex = 7;
            btnExport.Text = "Dışa Aktar";
            btnExport.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(12, 432);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 8;
            btnBack.Text = "Geri";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 12);
            label1.Name = "label1";
            label1.Size = new Size(42, 20);
            label1.TabIndex = 9;
            label1.Text = "Soru:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 100);
            label2.Name = "label2";
            label2.Size = new Size(48, 20);
            label2.TabIndex = 10;
            label2.Text = "Uzlaşı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(280, 100);
            label3.Name = "label3";
            label3.Size = new Size(51, 20);
            label3.TabIndex = 11;
            label3.Text = "Çelişki";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(556, 100);
            label4.Name = "label4";
            label4.Size = new Size(40, 20);
            label4.TabIndex = 12;
            label4.Text = "Özet";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(830, 473);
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
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dgvStances).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtbQuestion;
        private RichTextBox rtbAgreement;
        private RichTextBox rtbDisagreement;
        private RichTextBox rtbSummary;
        private DataGridView dgvStances;
        private ProgressBar prgAnalysis;
        private Button btnRefresh;
        private Button btnExport;
        private Button btnBack;
        private SaveFileDialog saveFileDialogExport;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}