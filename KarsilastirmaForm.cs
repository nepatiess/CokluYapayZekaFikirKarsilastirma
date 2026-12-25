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
                rtbDisagreement.Text = string.Join(Environment.NewLine + "• ", _result.DisagreementPoints.Prepend(""));
                rtbSummary.Text = _result.OverallSummary + Environment.NewLine + "Not: Uzlaşı doğruluk kanıtı değildir.";
                dgvStances.DataSource = _result.ModelStances;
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
            if (_result == null) return;
            saveFileDialogExport.Filter = "Metin (*.txt)|*.txt";
            if (saveFileDialogExport.ShowDialog(this) != DialogResult.OK) return;

            var sb = new StringBuilder();
            sb.AppendLine("Soru: " + _result.Question);
            sb.AppendLine("Uzlaşı:\n" + rtbAgreement.Text);
            sb.AppendLine("Ayrışma:\n" + rtbDisagreement.Text);
            sb.AppendLine("Özet:\n" + _result.OverallSummary);
            File.WriteAllText(saveFileDialogExport.FileName, sb.ToString(), Encoding.UTF8);
        }


    }
}
    