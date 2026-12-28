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
            label1 = new Label();
            tabDetails.SuspendLayout();
            SuspendLayout();
            // 
            // lblQuestion
            // 
            lblQuestion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblQuestion.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblQuestion.Location = new Point(38, 82);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(1000, 50);
            lblQuestion.TabIndex = 0;
            lblQuestion.Text = "label1";
            lblQuestion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblMeta
            // 
            lblMeta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMeta.ForeColor = Color.DimGray;
            lblMeta.Location = new Point(38, 140);
            lblMeta.Name = "lblMeta";
            lblMeta.Size = new Size(1000, 25);
            lblMeta.TabIndex = 1;
            lblMeta.Text = "label1";
            lblMeta.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabDetails
            // 
            tabDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabDetails.Controls.Add(tabPage1);
            tabDetails.Controls.Add(tabPage2);
            tabDetails.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            tabDetails.Location = new Point(38, 180);
            tabDetails.Multiline = true;
            tabDetails.Name = "tabDetails";
            tabDetails.Padding = new Point(15, 6);
            tabDetails.SelectedIndex = 0;
            tabDetails.Size = new Size(1000, 450);
            tabDetails.TabIndex = 2;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 35);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(992, 411);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 35);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(992, 411);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnCopy
            // 
            btnCopy.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCopy.BackColor = Color.MediumSeaGreen;
            btnCopy.FlatStyle = FlatStyle.Flat;
            btnCopy.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnCopy.ForeColor = Color.White;
            btnCopy.Location = new Point(622, 648);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(140, 42);
            btnCopy.TabIndex = 3;
            btnCopy.Text = "Kopyala";
            btnCopy.UseVisualStyleBackColor = false;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExport.BackColor = Color.SteelBlue;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(894, 648);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(140, 42);
            btnExport.TabIndex = 4;
            btnExport.Text = "Dışa Aktar";
            btnExport.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBack.BackColor = Color.DimGray;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(42, 648);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(140, 42);
            btnBack.TabIndex = 5;
            btnBack.Text = "Geri";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(38, 25);
            label1.Name = "label1";
            label1.Size = new Size(1000, 45);
            label1.TabIndex = 6;
            label1.Text = "Sorgu Detayları";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // SorguDetayForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1084, 711);
            Controls.Add(label1);
            Controls.Add(btnBack);
            Controls.Add(btnExport);
            Controls.Add(btnCopy);
            Controls.Add(tabDetails);
            Controls.Add(lblMeta);
            Controls.Add(lblQuestion);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ForeColor = Color.Black;
            MinimumSize = new Size(850, 600);
            Name = "SorguDetayForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sorgu Detayları";
            tabDetails.ResumeLayout(false);
            ResumeLayout(false);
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
        private Label label1;
    }
}