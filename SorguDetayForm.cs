using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CokluYapayZekaFikirKarsilastirma.Services;

namespace CokluYapayZekaFikirKarsilastirma
{
    public partial class SorguDetayForm : Form
    {
        private readonly DatabaseService _db;
        private readonly int _questionId;
        private string _plainReport = string.Empty;

        public SorguDetayForm(DatabaseService db, int questionId)
        {
            InitializeComponent();
            _db = db;
            _questionId = questionId;

            Shown += async (_, _) => await LoadDetailAsync();
            btnCopy.Click += (_, _) => CopyReport();
            btnExport.Click += (_, _) => ExportReport();
            btnBack.Click += (_, _) => Close();
        }

        private async Task LoadDetailAsync()
        {
            SavedQueryDetail? detail = await _db.GetQueryDetailAsync(_questionId);
            if (detail == null)
            {
                MessageBox.Show("Kayıt bulunamadı.", "Uyarı");
                Close();
                return;
            }

            lblQuestion.Text = detail.QuestionText;
            lblMeta.Text = $"ID: #{detail.QuestionId} | Tarih: {detail.CreatedAt} | Model: {detail.Responses.Count}";

            tabDetails.TabPages.Clear();

            foreach (var (model, text, status) in detail.Responses)
            {
                var page = new TabPage($"{model} ({status})");
                var rtb = new RichTextBox
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    Text = text,
                    BackColor = Color.White,
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI", 11F),
                    BorderStyle = BorderStyle.None
                };
                page.Controls.Add(rtb);
                tabDetails.TabPages.Add(page);
            }

            var analysisPage = new TabPage("Uzlaşı ve Ayrışma");
            var analysisBox = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true };
            var sbAnalysis = new StringBuilder();

            if (detail.Comparisons.Count == 0)
            {
                sbAnalysis.AppendLine("Bu sorgu için kayıtlı analiz bulunmuyor.");
            }
            else
            {
                foreach (var (agree, disagree, summary) in detail.Comparisons)
                {
                    sbAnalysis.AppendLine("Uzlaşı: " + agree);
                    sbAnalysis.AppendLine("Ayrışma: " + disagree);
                    sbAnalysis.AppendLine("Özet: " + summary);
                    sbAnalysis.AppendLine();
                }
            }

            analysisBox.Text = sbAnalysis.ToString();
            analysisPage.Controls.Add(analysisBox);
            tabDetails.TabPages.Add(analysisPage);

            var report = new StringBuilder();
            report.AppendLine($"Soru: {detail.QuestionText}");
            report.AppendLine($"Tarih: {detail.CreatedAt}");
            foreach (var (model, text, status) in detail.Responses)
                report.AppendLine($"\n[{model} - {status}]\n{text}");
            report.AppendLine("\n[Analiz]\n" + analysisBox.Text);
            _plainReport = report.ToString();
        }

        private void CopyReport()
        {
            if (string.IsNullOrEmpty(_plainReport)) return;
            Clipboard.SetText(_plainReport);
            MessageBox.Show("Detaylar panoya kopyalandı.", "Bilgi");
        }

        private void ExportReport()
        {
            if (string.IsNullOrEmpty(_plainReport)) return;
            saveFileDialogExport.Filter = "Metin (*.txt)|*.txt";
            saveFileDialogExport.FileName = $"sorgu_{_questionId}";
            if (saveFileDialogExport.ShowDialog(this) != DialogResult.OK) return;
            File.WriteAllText(saveFileDialogExport.FileName, _plainReport, Encoding.UTF8);
        }
    }
}
