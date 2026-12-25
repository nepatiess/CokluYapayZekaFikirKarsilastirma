using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using CokluYapayZekaFikirKarsilastirma.Services;

namespace CokluYapayZekaFikirKarsilastirma
{
    public partial class GecmisForm : Form
    {
        private readonly DatabaseService _db;
        private readonly Action<int>? _openForm6;

        public GecmisForm(DatabaseService db, Action<int>? openForm6 = null)
        {
            InitializeComponent();
            _db = db;
            _openForm6 = openForm6;

            cmbStatus.Items.AddRange(new object[] { "Tümü", "Analiz Edildi", "Analiz Yok" });
            cmbStatus.SelectedIndex = 0;

            ConfigureGrid();
            WireEvents();
        }

        private void ConfigureGrid()
        {
            dgvHistory.AutoGenerateColumns = false;
            dgvHistory.ReadOnly = true;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.MultiSelect = false;
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.Columns.Clear();

            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HistoryRow.QuestionId), HeaderText = "ID", Width = 60 });
            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HistoryRow.QuestionText), HeaderText = "Soru", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HistoryRow.CreatedAt), HeaderText = "Tarih", Width = 140 });
            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HistoryRow.ModelCount), HeaderText = "Model Sayısı", Width = 95 });
            dgvHistory.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(HistoryRow.AnalysisStatus), HeaderText = "Analiz Durumu", Width = 120 });

            dgvHistory.Columns[0].FillWeight = 5;
            dgvHistory.Columns[1].FillWeight = 45;
            dgvHistory.Columns[2].FillWeight = 20;
            dgvHistory.Columns[3].FillWeight = 10;
            dgvHistory.Columns[4].FillWeight = 20;

            foreach (DataGridViewColumn column in dgvHistory.Columns)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void WireEvents()
        {
            Shown += async (_, _) => await LoadDataAsync();
            btnRefresh.Click += async (_, _) => await LoadDataAsync();
            txtSearch.TextChanged += async (_, _) => await LoadDataAsync();
            dtpFrom.ValueChanged += async (_, _) => await LoadDataAsync();
            cmbStatus.SelectedIndexChanged += async (_, _) => await LoadDataAsync();

            btnDelete.Click += async (_, _) => await DeleteSelectedAsync();
            btnDetail.Click += (_, _) => OpenSelectedDetail();
            dgvHistory.CellDoubleClick += (_, _) => OpenSelectedDetail();
        }

        private async Task LoadDataAsync()
        {
            await _db.InitializeAsync();
            DateTime? fromDate = dtpFrom.Checked ? dtpFrom.Value.Date : null;
            string status = cmbStatus.SelectedItem?.ToString() ?? "Tümü";

            List<HistoryRow> rows = await _db.GetHistoryAsync(txtSearch.Text, fromDate, status);
            dgvHistory.DataSource = rows;
            lblCount.Text = $"Kayıt sayısı: {rows.Count}";
        }

        private int? GetSelectedQuestionId()
        {
            if (dgvHistory.CurrentRow?.DataBoundItem is HistoryRow row)
                return row.QuestionId;
            return null;
        }

        private async Task DeleteSelectedAsync()
        {
            int? id = GetSelectedQuestionId();
            if (id == null)
            {
                MessageBox.Show("Silmek için bir kayıt seçin.", "Uyarı");
                return;
            }

            var confirm = MessageBox.Show(
                $"#{id} numaralı sorgu ve bağlı kayıtlar silinsin mi?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            await _db.DeleteQueryAsync(id.Value);
            await LoadDataAsync();
        }

        private void OpenSelectedDetail()
        {
            int? id = GetSelectedQuestionId();
            if (id == null)
            {
                MessageBox.Show("Detayını görmek için bir kayıt seçin.", "Uyarı");
                return;
            }

            if (_openForm6 != null)
            {
                _openForm6(id.Value);
            }
            else
            {
                MessageBox.Show($"Seçili ID: {id.Value} (Form6 henüz bağlanmadı).", "Bilgi");
            }
        }
    }
}
