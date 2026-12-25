namespace CokluYapayZekaFikirKarsilastirma
{
    partial class Form2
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
            ((System.ComponentModel.ISupportInitialize)dgvStances).BeginInit();
            SuspendLayout();
            // 
            // rtbQuestion
            // 
            rtbQuestion.Location = new Point(38, 32);
            rtbQuestion.Name = "rtbQuestion";
            rtbQuestion.Size = new Size(125, 120);
            rtbQuestion.TabIndex = 0;
            rtbQuestion.Text = "";
            // 
            // rtbAgreement
            // 
            rtbAgreement.Location = new Point(193, 32);
            rtbAgreement.Name = "rtbAgreement";
            rtbAgreement.Size = new Size(125, 120);
            rtbAgreement.TabIndex = 1;
            rtbAgreement.Text = "";
            // 
            // rtbDisagreement
            // 
            rtbDisagreement.Location = new Point(345, 32);
            rtbDisagreement.Name = "rtbDisagreement";
            rtbDisagreement.Size = new Size(125, 120);
            rtbDisagreement.TabIndex = 2;
            rtbDisagreement.Text = "";
            // 
            // rtbSummary
            // 
            rtbSummary.Location = new Point(506, 32);
            rtbSummary.Name = "rtbSummary";
            rtbSummary.Size = new Size(125, 120);
            rtbSummary.TabIndex = 3;
            rtbSummary.Text = "";
            // 
            // dgvStances
            // 
            dgvStances.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStances.Location = new Point(319, 233);
            dgvStances.Name = "dgvStances";
            dgvStances.RowHeadersWidth = 51;
            dgvStances.Size = new Size(300, 188);
            dgvStances.TabIndex = 4;
            // 
            // prgAnalysis
            // 
            prgAnalysis.Location = new Point(72, 303);
            prgAnalysis.Name = "prgAnalysis";
            prgAnalysis.Size = new Size(125, 29);
            prgAnalysis.TabIndex = 5;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(677, 241);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "button1";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(678, 305);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(94, 29);
            btnExport.TabIndex = 7;
            btnExport.Text = "button1";
            btnExport.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(691, 379);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 8;
            btnBack.Text = "button1";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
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
    }
}