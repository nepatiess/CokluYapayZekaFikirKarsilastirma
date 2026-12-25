namespace CokluYapayZekaFikirKarsilastirma
{
    partial class SorguDetayForm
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
            lblQuestion = new Label();
            lblMeta = new Label();
            tabDetails = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            btnCopy = new Button();
            btnExport = new Button();
            btnBack = new Button();
            saveFileDialogExport = new SaveFileDialog();
            tabDetails.SuspendLayout();
            SuspendLayout();
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Location = new Point(55, 33);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(55, 23);
            lblQuestion.TabIndex = 0;
            lblQuestion.Text = "label1";
            // 
            // lblMeta
            // 
            lblMeta.AutoSize = true;
            lblMeta.Location = new Point(185, 33);
            lblMeta.Name = "lblMeta";
            lblMeta.Size = new Size(55, 23);
            lblMeta.TabIndex = 1;
            lblMeta.Text = "label1";
            // 
            // tabDetails
            // 
            tabDetails.Controls.Add(tabPage1);
            tabDetails.Controls.Add(tabPage2);
            tabDetails.Location = new Point(25, 86);
            tabDetails.Name = "tabDetails";
            tabDetails.SelectedIndex = 0;
            tabDetails.Size = new Size(341, 205);
            tabDetails.TabIndex = 2;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 30);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(333, 171);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 30);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(242, 91);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnCopy
            // 
            btnCopy.Location = new Point(135, 346);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(94, 29);
            btnCopy.TabIndex = 3;
            btnCopy.Text = "Kopyala";
            btnCopy.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(255, 346);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(111, 29);
            btnExport.TabIndex = 4;
            btnExport.Text = "Dışa Aktar";
            btnExport.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(12, 346);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 5;
            btnBack.Text = "Geri";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // SorguDetayForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(495, 396);
            Controls.Add(btnBack);
            Controls.Add(btnExport);
            Controls.Add(btnCopy);
            Controls.Add(tabDetails);
            Controls.Add(lblMeta);
            Controls.Add(lblQuestion);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ForeColor = Color.Black;
            Name = "SorguDetayForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sorgu Detayları";
            tabDetails.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblQuestion;
        private Label lblMeta;
        private TabControl tabDetails;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Button btnCopy;
        private Button btnExport;
        private Button btnBack;
        private SaveFileDialog saveFileDialogExport;
    }
}