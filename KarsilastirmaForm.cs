using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CokluYapayZekaFikirKarsilastirma.Models;
using CokluYapayZekaFikirKarsilastirma.Services;

namespace CokluYapayZekaFikirKarsilastirma
{
    public partial class KarsilastirmaForm : Form
    {
        private readonly string _question;
        private readonly List<AIResponse> _responses;
        private readonly ComparisonService _service;
        private readonly Func<ComparisonResult, Task>? _saveHistory;
        private ComparisonResult? _result;

        public KarsilastirmaForm(
        string question,
        IEnumerable<AIResponse> responses,
        ComparisonService service,
        Func<ComparisonResult, Task>? saveHistory = null)
        {
            InitializeComponent();
            _question = question;
            _responses = responses.ToList();
            _service = service;
            _saveHistory = saveHistory;

            Shown += async (_, _) => await RunAsync();
            btnRefresh.Click += async (_, _) => await RunAsync();
            btnExport.Click += (_, _) => Export();
            btnBack.Click += (_, _) => Close();
        }

        private async Task RunAsync()
        {
            rtbQuestion.Text = _question;

            if (_responses.Count(r => r.IsSuccess) < 2)
            {
                rtbSummary.Text = "En az 2 başarılı model cevabı gerekli.";
                btnRefresh.Enabled = false;
                btnExport.Enabled = false;
                return;
            }

            prgAnalysis.Visible = true;
            btnRefresh.Enabled = false;

            try
            {
                _result = await _service.AnalyzeAsync(_question, _responses);
                rtbAgreement.Text = string.Join(Environment.NewLine + "• ", _result.AgreementPoints.Prepend(""));
                rtbDisagreement.Text =
                    _result.DisagreementPoints.Count == 0
                    ? "Analiz sonucunda çelişki noktası belirtilmedi."
                    : "• " + string.Join(
                        Environment.NewLine + "• ",
                        _result.DisagreementPoints); rtbSummary.Text = _result.OverallSummary + Environment.NewLine + "Not: Uzlaşı doğruluk kanıtı değildir.";
                dgvStances.DataSource = _result.ModelStances;
                foreach (DataGridViewColumn column in dgvStances.Columns)
                {
                    column.HeaderText = column.DataPropertyName switch
                    {
                        "Topic" => "Konu",
                        "StanceType" => "Görüş Türü",
                        "Models" => "Modeller",
                        "Summary" => "Açıklama",
                        _ => column.HeaderText
                    };
                }
                btnExport.Enabled = true;

                if (_saveHistory != null)
                    await _saveHistory(_result);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
            finally
            {
                prgAnalysis.Visible = false;
                btnRefresh.Enabled = true;
            }
        }

        private void Export()
        {
            if (_result == null)
                return;

            saveFileDialogExport.Filter =
                "Metin Dosyası (*.txt)|*.txt";

            saveFileDialogExport.FileName =
                "Karsilastirma_Raporu.txt";

            if (saveFileDialogExport.ShowDialog(this)
                != DialogResult.OK)
                return;

            var sb = new StringBuilder();

            sb.AppendLine("YAPAY ZEKÂ KARŞILAŞTIRMA RAPORU");
            sb.AppendLine("--------------------------------");
            sb.AppendLine("Tarih: " + DateTime.Now);
            sb.AppendLine();

            sb.AppendLine("SORU");
            sb.AppendLine(_result.Question);
            sb.AppendLine();

            sb.AppendLine("UZLAŞILAR");
            sb.AppendLine(rtbAgreement.Text);
            sb.AppendLine();

            sb.AppendLine("ÇELİŞKİLER");
            sb.AppendLine(rtbDisagreement.Text);
            sb.AppendLine();

            sb.AppendLine("GENEL ÖZET");
            sb.AppendLine(_result.OverallSummary);
            sb.AppendLine();

            sb.AppendLine("MODEL GÖRÜŞLERİ");
            sb.AppendLine("--------------------------------");

            foreach (var item in _result.ModelStances)
            {
                sb.AppendLine("Konu: " + item.Topic);
                sb.AppendLine("Görüş Türü: " + item.StanceType);
                sb.AppendLine("Modeller: " + item.Models);
                sb.AppendLine("Açıklama: " + item.Summary);
                sb.AppendLine();
            }

            sb.AppendLine("Not: Uzlaşı doğruluk kanıtı değildir.");

            try
            {
                File.WriteAllText(
                    saveFileDialogExport.FileName,
                    sb.ToString(),
                    Encoding.UTF8);

                MessageBox.Show(
                    "Karşılaştırma raporu başarıyla kaydedildi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Rapor kaydedilemedi.",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
    