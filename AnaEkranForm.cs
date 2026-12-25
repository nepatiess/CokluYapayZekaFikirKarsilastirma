using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using CokluYapayZekaFikirKarsilastirma.Models;
using CokluYapayZekaFikirKarsilastirma.Services;

namespace CokluYapayZekaFikirKarsilastirma
{
    public partial class AnaEkranForm : Form
    {
        private ApiSettings settings = new ApiSettings();
        private DatabaseService? database;
        private string lastQuestion = "";
        private readonly List<AIResponse> lastResponses = new();
        private IAIService? lastJudgeService;
        private int? lastQuestionId;
        private bool isQueryRunning;

        public AnaEkranForm()
        {
            InitializeComponent();
            Load += AnaEkranForm_Load;
            button1.Click += Button1_Click;
            button2.Click += Button2_Click;
            button3.Click += Button3_Click;
            textBox1.TextChanged += (_, _) => UpdateCompareButton();
            menuStrip1.Items[1].Click += ApiAyarlari_Click;
            menuStrip1.Items[2].Click += SorguGecmisi_Click;
            menuStrip1.Items[2].Enabled = true;
            // Yardım formu ayrı olarak bağlanacak.
            menuStrip1.Items[3].Enabled = false;
            button2.Enabled = false;
        }

        private void AnaEkranForm_Load(object? sender, EventArgs e)
        {
            LoadApiSettings();
        }

        private bool HasCloudflareSettings() =>
            !string.IsNullOrWhiteSpace(settings.CloudflareApiToken) &&
            System.Text.RegularExpressions.Regex.IsMatch(
                settings.CloudflareAccountId ?? "", "^[a-fA-F0-9]{32}$");

        private void LoadApiSettings()
        {
            try
            {
                settings = ApiKeyService.Load();
            }
            catch (Exception)
            {
                settings = new ApiSettings();
                MessageBox.Show("API ayarları yüklenemedi.");
            }

            SetModelControls(true);
            bool geminiHazir = !string.IsNullOrWhiteSpace(settings.GeminiApiKey);
            bool gptHazir = !string.IsNullOrWhiteSpace(settings.OpenAIApiKey);
            bool groqHazir = !string.IsNullOrWhiteSpace(settings.GroqApiKey);
            bool routerHazir = !string.IsNullOrWhiteSpace(settings.OpenRouterApiKey);

            checkBox1.Checked = geminiHazir;
            checkBox2.Checked = !gptHazir && (groqHazir || routerHazir);
            checkBox3.Checked = false;
            checkBox4.Checked = HasCloudflareSettings() || routerHazir;
            checkBox5.Checked = groqHazir || routerHazir;
            checkBox6.Checked = false; // Kullanıcı Cohere kullanımını seçer.
            checkBox2.Text = gptHazir ? "GPT (OpenAI)" : "GPT-OSS";
            groupBox2.Text = checkBox2.Text;
            checkBox3.Text = groupBox3.Text = "Claude";
            checkBox6.Text = groupBox6.Text = "Command (Cohere)";
            ClearResponses();
            progressBar1.Value = 0;
            label3.Text = "Durum: Hazır";
        }

        private void SetModelControls(bool enabled)
        {
            foreach (CheckBox box in new[] { checkBox1, checkBox2, checkBox3,
                         checkBox4, checkBox5, checkBox6 })
                box.Enabled = enabled;
        }

        private void UpdateCompareButton()
        {
            button2.Enabled = !isQueryRunning && lastResponses.Count >= 2 &&
                lastJudgeService != null && textBox1.Text.Trim() == lastQuestion;
        }

        private int JudgePriority(IAIService service)
        {
            if (service is GeminiService) return 0;
            if (service is GroqModelService) return 1;
            if (service is OpenRouterModelService) return 2;
            if (service is CloudflareService) return 3;
            if (service is CohereService) return 4;
            return 5;
        }

        private async Task<DatabaseService> GetDatabaseAsync()
        {
            if (database == null)
            {
                var db = new DatabaseService();
                await db.InitializeAsync();
                database = db;
            }
            return database;
        }

        private async void Button1_Click(object? sender, EventArgs e)
        {
            if (isQueryRunning) return;
            string question = textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(question))
            {
                MessageBox.Show("Lütfen bir soru giriniz.");
                return;
            }

            bool geminiHazir = !string.IsNullOrWhiteSpace(settings.GeminiApiKey);
            bool gptHazir = !string.IsNullOrWhiteSpace(settings.OpenAIApiKey);
            bool claudeHazir = !string.IsNullOrWhiteSpace(settings.ClaudeApiKey);
            bool groqHazir = !string.IsNullOrWhiteSpace(settings.GroqApiKey);
            bool routerHazir = !string.IsNullOrWhiteSpace(settings.OpenRouterApiKey);
            bool cloudflareHazir = HasCloudflareSettings();
            bool cohereHazir = !string.IsNullOrWhiteSpace(settings.CohereApiKey);
            var eksikler = new List<string>();
            if (checkBox1.Checked && !geminiHazir) eksikler.Add("Gemini");
            if (checkBox2.Checked && !gptHazir && !groqHazir && !routerHazir) eksikler.Add("GPT");
            if (checkBox3.Checked && !claudeHazir) eksikler.Add("Claude");
            if (checkBox4.Checked && !cloudflareHazir && !routerHazir) eksikler.Add("Llama (Cloudflare bilgileri veya OpenRouter)");
            if (checkBox5.Checked && !groqHazir && !routerHazir) eksikler.Add("Qwen");
            if (checkBox6.Checked && !cohereHazir) eksikler.Add("Cohere");
            if (eksikler.Count > 0)
            {
                MessageBox.Show("API ayarları eksik modeller:\n" + string.Join("\n", eksikler));
                return;
            }

            var models = new List<(IAIService Service, RichTextBox Box, string Name)>();
            if (checkBox1.Checked)
                models.Add((new GeminiService(settings.GeminiApiKey), richTextBox1, "Gemini"));
            if (checkBox2.Checked)
            {
                if (gptHazir)
                    models.Add((new OpenAIService(settings.OpenAIApiKey), richTextBox2, "GPT"));
                else if (groqHazir)
                    models.Add((new GroqModelService(settings.GroqApiKey, "openai/gpt-oss-20b", "GPT-OSS"), richTextBox2, "GPT-OSS"));
                else
                    models.Add((new OpenRouterModelService(settings.OpenRouterApiKey, "openai/gpt-oss-20b:free", "GPT-OSS"), richTextBox2, "GPT-OSS"));
            }
            if (checkBox3.Checked)
                models.Add((new ClaudeService(settings.ClaudeApiKey), richTextBox3, "Claude"));
            if (checkBox4.Checked)
            {
                if (cloudflareHazir)
                    models.Add((new CloudflareService(settings.CloudflareApiToken, settings.CloudflareAccountId), richTextBox4, "Llama"));
                else
                    models.Add((new OpenRouterModelService(settings.OpenRouterApiKey, "meta-llama/llama-3.3-70b-instruct:free", "Llama"), richTextBox4, "Llama"));
            }
            if (checkBox5.Checked)
            {
                if (groqHazir)
                    models.Add((new GroqModelService(settings.GroqApiKey, "qwen/qwen3.8-27b", "Qwen"), richTextBox5, "Qwen"));
                else
                    models.Add((new OpenRouterModelService(settings.OpenRouterApiKey, "qwen/qwen3-32b:free", "Qwen"), richTextBox5, "Qwen"));
            }
            if (checkBox6.Checked)
                models.Add((new CohereService(settings.CohereApiKey), richTextBox6, "Command (Cohere)"));

            if (models.Count == 0)
            {
                MessageBox.Show("En az bir model seçiniz.");
                return;
            }
            if (models.Count > 5)
            {
                MessageBox.Show("Bir sorguda en fazla beş model seçebilirsiniz.");
                return;
            }
            if ((checkBox2.Checked && gptHazir) || checkBox3.Checked ||
                (checkBox4.Checked && cloudflareHazir) || checkBox6.Checked)
            {
                var onay = MessageBox.Show(
                    "Seçilen API servisleri, hesabın planına ve kullanım kotasına göre ücret oluşturabilir. Devam etmek istiyor musunuz?",
                    "API Kullanım Uyarısı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (onay != DialogResult.Yes) return;
            }

            isQueryRunning = true;
            button1.Enabled = button2.Enabled = button3.Enabled = false;
            menuStrip1.Enabled = false;
            SetModelControls(false);
            textBox1.ReadOnly = true;
            ClearResponses();
            lastQuestion = question;
            progressBar1.Value = 0;
            label3.Text = "Durum: Modeller cevap veriyor...";
            int completed = 0;
            int successful = 0;
            var allResponses = new AIResponse[models.Count];
            var tasks = new List<Task>();

            async Task SendAsync(IAIService service, RichTextBox box, string name, int index)
            {
                box.Text = "Cevap bekleniyor...";
                var watch = System.Diagnostics.Stopwatch.StartNew();
                AIResponse response;
                try
                {
                    response = await service.AskAsync(question);
                }
                catch (Exception)
                {
                    response = new AIResponse
                    {
                        ModelName = name,
                        IsSuccess = false,
                        ErrorMessage = "Model cevabı alınamadı.",
                        ResponseTime = watch.Elapsed.TotalSeconds
                    };
                }
                if (string.IsNullOrWhiteSpace(response.ModelName)) response.ModelName = name;
                if (response.IsSuccess && string.IsNullOrWhiteSpace(response.ResponseText))
                {
                    response.IsSuccess = false;
                    response.ErrorMessage = "Model boş cevap döndürdü.";
                }
                // Hata kayıtlarında API anahtarlarının görünmesini engelle.
                if (!response.IsSuccess)
                {
                    string message = response.ErrorMessage ?? "Model cevabı alınamadı.";
                    foreach (string key in new[] { settings.GeminiApiKey, settings.OpenAIApiKey,
                        settings.ClaudeApiKey, settings.GroqApiKey, settings.OpenRouterApiKey,
                        settings.CloudflareApiToken, settings.CohereApiKey })
                        if (!string.IsNullOrWhiteSpace(key)) message = message.Replace(key, "***");
                    response.ErrorMessage = message;
                }
                allResponses[index] = response;
                if (IsDisposed) return;
                if (response.IsSuccess)
                {
                    box.Text = response.ResponseText;
                    box.AppendText($"\n\nYanıt süresi: {response.ResponseTime:F2} saniye");
                    lastResponses.Add(response);
                    successful++;
                    if (lastJudgeService == null || JudgePriority(service) < JudgePriority(lastJudgeService))
                        lastJudgeService = service;
                }
                else box.Text = "Hata: " + response.ErrorMessage;
                completed++;
                progressBar1.Value = completed * 100 / models.Count;
                label3.Text = $"Durum: {completed}/{models.Count} model tamamlandı.";
            }

            try
            {
                for (int i = 0; i < models.Count; i++)
                {
                    var model = models[i];
                    tasks.Add(SendAsync(model.Service, model.Box, model.Name, i));
                }
                await Task.WhenAll(tasks);
                if (IsDisposed) return;
                label3.Text = $"Durum: {successful}/{models.Count} model başarıyla cevapladı.";
                if (successful >= 2) label3.Text += " Karşılaştırma yapılabilir.";
                try
                {
                    var db = await GetDatabaseAsync();
                    lastQuestionId = await db.SaveQueryAndResponsesAsync(question, allResponses);
                    if (!IsDisposed) label3.Text += " Geçmişe kaydedildi.";
                }
                catch (Exception)
                {
                    lastQuestionId = null;
                    if (!IsDisposed)
                    {
                        label3.Text += " Geçmişe kaydedilemedi.";
                        MessageBox.Show("Cevaplar alındı ancak sorgu geçmişine kaydedilemedi.");
                    }
                }
            }
            catch (Exception)
            {
                if (!IsDisposed) label3.Text = "Durum: Bir hata oluştu.";
            }
            finally
            {
                isQueryRunning = false;
                if (!IsDisposed)
                {
                    button1.Enabled = button3.Enabled = menuStrip1.Enabled = true;
                    textBox1.ReadOnly = false;
                    SetModelControls(true);
                    UpdateCompareButton();
                }
            }
        }

        private void Button2_Click(object? sender, EventArgs e)
        {
            if (lastResponses.Count < 2 || lastJudgeService == null || textBox1.Text.Trim() != lastQuestion)
            {
                MessageBox.Show("Karşılaştırma için en az iki başarılı model cevabı gereklidir.");
                return;
            }
            var onay = MessageBox.Show(
                "Model cevapları analiz için seçilen yapay zekâ servisine gönderilecektir.\n\n" +
                "Analiz ve yenileme işlemleri ek API kullanımı oluşturabilir.\n\nDevam etmek istiyor musunuz?",
                "Karşılaştırma", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (onay != DialogResult.Yes) return;

            var comparisonService = new ComparisonService(lastJudgeService);
            int? questionId = lastQuestionId;
            Func<ComparisonResult, Task>? saveHistory = null;
            if (questionId.HasValue && database != null)
            {
                var db = database;
                int id = questionId.Value;
                saveHistory = result => db.SaveComparisonAsync(id, result);
            }
            using var form = new KarsilastirmaForm(lastQuestion, lastResponses, comparisonService, saveHistory);
            form.ShowDialog(this);
        }

        private async void SorguGecmisi_Click(object? sender, EventArgs e)
        {
            menuStrip1.Items[2].Enabled = false;
            try
            {
                var db = await GetDatabaseAsync();
                if (IsDisposed) return;
                using var history = new GecmisForm(db, id =>
                {
                    using var detail = new SorguDetayForm(db, id);
                    detail.ShowDialog(Form.ActiveForm ?? this);
                });
                history.ShowDialog(this);
                // Geçmiş ekranında son sorgu silinmiş olabilir.
                if (lastQuestionId.HasValue && await db.GetQueryDetailAsync(lastQuestionId.Value) == null)
                    lastQuestionId = null;
            }
            catch (Exception)
            {
                if (!IsDisposed) MessageBox.Show("Sorgu geçmişi açılırken bir hata oluştu.");
            }
            finally
            {
                if (!IsDisposed) menuStrip1.Items[2].Enabled = true;
            }
        }

        private void ClearResponses()
        {
            foreach (RichTextBox box in new[] { richTextBox1, richTextBox2, richTextBox3,
                         richTextBox4, richTextBox5, richTextBox6 })
                box.Clear();
            lastResponses.Clear();
            lastQuestion = "";
            lastJudgeService = null;
            lastQuestionId = null;
            button2.Enabled = false;
        }

        private void Button3_Click(object? sender, EventArgs e)
        {
            textBox1.Clear();
            ClearResponses();
            progressBar1.Value = 0;
            label3.Text = "Durum: Hazır";
        }

        private void ApiAyarlari_Click(object? sender, EventArgs e)
        {
            using var form = new ApiAyarlariForm();
            if (form.ShowDialog(this) == DialogResult.OK) LoadApiSettings();
        }
    }
}
