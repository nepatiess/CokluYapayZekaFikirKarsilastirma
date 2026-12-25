using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;
using CokluYapayZekaFikirKarsilastirma.Models;
using CokluYapayZekaFikirKarsilastirma.Services;

namespace CokluYapayZekaFikirKarsilastirma
{
    public partial class AnaEkranForm : Form
    {
        private ApiSettings settings = new ApiSettings();

        // Son sorgunun verileri
        private string lastQuestion = "";

        private List<AIResponse> lastResponses =
            new List<AIResponse>();

        private IAIService? lastJudgeService;

        private bool isQueryRunning = false;

        public AnaEkranForm()
        {
            InitializeComponent();

            Load += AnaEkranForm_Load;

            button1.Click += Button1_Click;
            button2.Click += Button2_Click;
            button3.Click += Button3_Click;

            textBox1.TextChanged += (_, _) =>
                UpdateCompareButton();

            menuStrip1.Items[1].Click += ApiAyarlari_Click;

            // Başlangıçta karşılaştırma pasif.
            button2.Enabled = false;

            // Daha sonra bağlanacak ekranlar
            menuStrip1.Items[2].Enabled = false;
            menuStrip1.Items[3].Enabled = false;
        }

        private void AnaEkranForm_Load(
            object? sender, EventArgs e)
        {
            LoadApiSettings();
        }

        private void LoadApiSettings()
        {
            try
            {
                settings = ApiKeyService.Load();
            }
            catch (Exception)
            {
                settings = new ApiSettings();

                MessageBox.Show(
                    "API ayarları yüklenemedi.");
            }

            SetModelControls(true);

            bool geminiHazir =
                !string.IsNullOrWhiteSpace(
                    settings.GeminiApiKey);

            bool gptHazir =
                !string.IsNullOrWhiteSpace(
                    settings.OpenAIApiKey);

            bool groqHazir =
                !string.IsNullOrWhiteSpace(
                    settings.GroqApiKey);

            bool routerHazir =
                !string.IsNullOrWhiteSpace(
                    settings.OpenRouterApiKey);

            checkBox1.Checked = geminiHazir;

            checkBox2.Checked =
                !gptHazir && (groqHazir || routerHazir);

            checkBox3.Checked = false;

            checkBox4.Checked = routerHazir;

            checkBox5.Checked =
                routerHazir || groqHazir;

            checkBox2.Text =
                gptHazir ? "GPT (OpenAI)" : "GPT-OSS";

            groupBox2.Text = checkBox2.Text;

            checkBox3.Text = "Claude";
            groupBox3.Text = "Claude";

            ClearResponses();

            progressBar1.Value = 0;

            label3.Text = "Durum: Hazır";
        }

        private void SetModelControls(bool enabled)
        {
            checkBox1.Enabled = enabled;
            checkBox2.Enabled = enabled;
            checkBox3.Enabled = enabled;
            checkBox4.Enabled = enabled;
            checkBox5.Enabled = enabled;
        }

        // Karşılaştırma butonunun durumunu güncelle.
        private void UpdateCompareButton()
        {
            button2.Enabled =
                !isQueryRunning &&
                lastResponses.Count >= 2 &&
                lastJudgeService != null &&
                textBox1.Text.Trim() == lastQuestion;
        }

        // Analiz yapan modelin önceliğini belirle.
        private int JudgePriority(IAIService service)
        {
            if (service is GeminiService)
                return 0;

            if (service is OpenRouterModelService)
                return 1;

            if (service is GroqModelService)
                return 2;

            return 3;
        }

        private async void Button1_Click(
            object? sender, EventArgs e)
        {
            string question = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(question))
            {
                MessageBox.Show(
                    "Lütfen bir soru giriniz.");

                return;
            }

            var models =
                new List<(IAIService Service, RichTextBox Box)>();

            bool geminiHazir =
                !string.IsNullOrWhiteSpace(
                    settings.GeminiApiKey);

            bool gptHazir =
                !string.IsNullOrWhiteSpace(
                    settings.OpenAIApiKey);

            bool claudeHazir =
                !string.IsNullOrWhiteSpace(
                    settings.ClaudeApiKey);

            bool groqHazir =
                !string.IsNullOrWhiteSpace(
                    settings.GroqApiKey);

            bool routerHazir =
                !string.IsNullOrWhiteSpace(
                    settings.OpenRouterApiKey);

            // Eksik API anahtarlarını kontrol et.
            List<string> eksikler = new List<string>();

            if (checkBox1.Checked && !geminiHazir)
                eksikler.Add("Gemini");

            if (checkBox2.Checked && !gptHazir &&
                !groqHazir && !routerHazir)
                eksikler.Add("GPT");

            if (checkBox3.Checked && !claudeHazir)
                eksikler.Add("Claude");

            if (checkBox4.Checked && !routerHazir)
                eksikler.Add("Llama");

            if (checkBox5.Checked &&
                !routerHazir && !groqHazir)
                eksikler.Add("Qwen");

            if (eksikler.Count > 0)
            {
                MessageBox.Show(
                    "API anahtarı eksik modeller:\n" +
                    string.Join("\n", eksikler));

                return;
            }

            // Ücretli model kullanımı için onay
            if ((checkBox2.Checked && gptHazir) ||
                 checkBox3.Checked)
            {
                var onay = MessageBox.Show(
                    "Seçilen OpenAI veya Claude modelleri " +
                    "ücretli olabilir. Devam etmek istiyor musunuz?",
                    "API Kullanım Uyarısı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (onay != DialogResult.Yes)
                    return;
            }

            // Gemini
            if (checkBox1.Checked)
            {
                models.Add((
                    new GeminiService(
                        settings.GeminiApiKey),
                    richTextBox1));
            }

            // GPT veya GPT-OSS
            if (checkBox2.Checked)
            {
                if (gptHazir)
                {
                    models.Add((
                        new OpenAIService(
                            settings.OpenAIApiKey),
                        richTextBox2));
                }
                else if (routerHazir)
                {
                    models.Add((
                        new OpenRouterModelService(
                            settings.OpenRouterApiKey,
                            "openai/gpt-oss-20b:free",
                            "GPT-OSS"),
                        richTextBox2));
                }
                else if (groqHazir)
                {
                    models.Add((
                        new GroqModelService(
                            settings.GroqApiKey,
                            "openai/gpt-oss-20b",
                            "GPT-OSS"),
                        richTextBox2));
                }
            }

            // Claude
            if (checkBox3.Checked)
            {
                models.Add((
                    new ClaudeService(
                        settings.ClaudeApiKey),
                    richTextBox3));
            }

            // Llama
            if (checkBox4.Checked)
            {
                models.Add((
                    new OpenRouterModelService(
                        settings.OpenRouterApiKey,
                        "meta-llama/llama-3.3-70b-instruct:free",
                        "Llama"),
                    richTextBox4));
            }

            // Qwen
            if (checkBox5.Checked)
            {
                if (routerHazir)
                {
                    models.Add((
                        new OpenRouterModelService(
                            settings.OpenRouterApiKey,
                            "qwen/qwen3-32b:free",
                            "Qwen"),
                        richTextBox5));
                }
                else if (groqHazir)
                {
                    models.Add((
                        new GroqModelService(
                            settings.GroqApiKey,
                            "qwen/qwen3.8-27b",
                            "Qwen"),
                        richTextBox5));
                }
            }

            if (models.Count == 0)
            {
                MessageBox.Show(
                    "En az bir model seçiniz.");

                return;
            }

            isQueryRunning = true;

            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            menuStrip1.Enabled = false;

            SetModelControls(false);

            textBox1.ReadOnly = true;

            ClearResponses();

            lastQuestion = question;

            progressBar1.Value = 0;

            label3.Text =
                "Durum: Modeller cevap veriyor...";

            int completed = 0;
            int successful = 0;

            List<Task> tasks = new List<Task>();

            async Task SendAsync(
                IAIService service,
                RichTextBox box)
            {
                box.Text = "Cevap bekleniyor...";

                AIResponse response =
                    await service.AskAsync(question);

                if (IsDisposed)
                    return;

                if (response.IsSuccess &&
                    !string.IsNullOrWhiteSpace(
                        response.ResponseText))
                {
                    box.Text = response.ResponseText;

                    box.AppendText(
                        $"\n\nYanıt süresi: " +
                        $"{response.ResponseTime:F2} saniye");

                    // Başarılı cevabı karşılaştırma için sakla.
                    lastResponses.Add(response);

                    successful++;

                    // Analiz için uygun modeli belirle.
                    if (lastJudgeService == null ||
                        JudgePriority(service) <
                        JudgePriority(lastJudgeService))
                    {
                        lastJudgeService = service;
                    }
                }
                else
                {
                    box.Text =
                        "Hata: " + response.ErrorMessage;
                }

                completed++;

                progressBar1.Value =
                    completed * 100 / models.Count;

                label3.Text =
                    $"Durum: {completed}/{models.Count} " +
                    "model tamamlandı.";
            }

            try
            {
                foreach (var model in models)
                {
                    tasks.Add(
                        SendAsync(
                            model.Service,
                            model.Box));
                }

                await Task.WhenAll(tasks);

                if (!IsDisposed)
                {
                    label3.Text =
                        $"Durum: {successful}/{models.Count} " +
                        "model başarıyla cevapladı.";

                    if (successful >= 2)
                    {
                        label3.Text +=
                            " Karşılaştırma yapılabilir.";
                    }
                }
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    label3.Text =
                        "Durum: Bir hata oluştu.";
                }
            }
            finally
            {
                isQueryRunning = false;

                if (!IsDisposed)
                {
                    button1.Enabled = true;
                    button3.Enabled = true;
                    menuStrip1.Enabled = true;

                    textBox1.ReadOnly = false;

                    SetModelControls(true);

                    UpdateCompareButton();
                }
            }
        }

        // Cevapları Karşılaştır butonu
        private void Button2_Click(
            object? sender, EventArgs e)
        {
            if (lastResponses.Count < 2 ||
                lastJudgeService == null ||
                textBox1.Text.Trim() != lastQuestion)
            {
                MessageBox.Show(
                    "Karşılaştırma için en az iki başarılı " +
                    "model cevabı gereklidir.");

                return;
            }

            var onay = MessageBox.Show(
                "Model cevapları analiz için seçilen " +
                "yapay zekâ servisine gönderilecektir.\n\n" +
                "Analiz ve yenileme işlemleri ek API " +
                "kullanımı oluşturabilir.\n\n" +
                "Devam etmek istiyor musunuz?",
                "Karşılaştırma",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (onay != DialogResult.Yes)
                return;

            ComparisonService comparisonService =
                new ComparisonService(lastJudgeService);

            using KarsilastirmaForm form =
                new KarsilastirmaForm(
                    lastQuestion,
                    lastResponses,
                    comparisonService);

            form.ShowDialog(this);
        }

        private void ClearResponses()
        {
            richTextBox1.Clear();
            richTextBox2.Clear();
            richTextBox3.Clear();
            richTextBox4.Clear();
            richTextBox5.Clear();

            // Karşılaştırma verilerini de temizle.
            lastResponses.Clear();
            lastQuestion = "";
            lastJudgeService = null;

            button2.Enabled = false;
        }

        private void Button3_Click(
            object? sender, EventArgs e)
        {
            textBox1.Clear();

            ClearResponses();

            progressBar1.Value = 0;

            label3.Text = "Durum: Hazır";
        }

        private void ApiAyarlari_Click(
            object? sender, EventArgs e)
        {
            using ApiAyarlariForm form =
                new ApiAyarlariForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadApiSettings();
            }
        }
    }
}