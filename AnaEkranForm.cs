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

        public AnaEkranForm()
        {
            InitializeComponent();

            Load += AnaEkranForm_Load;

            button1.Click += Button1_Click;
            button3.Click += Button3_Click;

            menuStrip1.Items[1].Click += ApiAyarlari_Click;

            // Bağlantılarını daha sonra yapacağız.
            button2.Enabled = false;
            menuStrip1.Items[2].Enabled = false;
            menuStrip1.Items[3].Enabled = false;
        }

        private void AnaEkranForm_Load(object? sender, EventArgs e)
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
                MessageBox.Show("API ayarları yüklenemedi.");
            }

            SetModelControls(true);

            bool geminiHazir =
                !string.IsNullOrWhiteSpace(settings.GeminiApiKey);

            bool gptHazir =
                !string.IsNullOrWhiteSpace(settings.OpenAIApiKey);

            bool groqHazir =
                !string.IsNullOrWhiteSpace(settings.GroqApiKey);

            bool routerHazir =
                !string.IsNullOrWhiteSpace(settings.OpenRouterApiKey);

            checkBox1.Checked = geminiHazir;

            // Doğrudan ücretli GPT otomatik seçilmesin.
            checkBox2.Checked =
                !gptHazir && (groqHazir || routerHazir);

            // Ücretli Claude otomatik seçilmesin.
            checkBox3.Checked = false;

            checkBox4.Checked = routerHazir;
            checkBox5.Checked = routerHazir || groqHazir;

            checkBox2.Text = gptHazir ? "GPT (OpenAI)" : "GPT-OSS";
            groupBox2.Text = checkBox2.Text;

            checkBox3.Text = "Claude";
            groupBox3.Text = "Claude";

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

        private async void Button1_Click(object? sender, EventArgs e)
        {
            string question = textBox1.Text.Trim();

            // Soru kontrolü
            if (string.IsNullOrWhiteSpace(question))
            {
                MessageBox.Show("Lütfen bir soru giriniz.");
                return;
            }

            var models =
                new List<(IAIService Service, RichTextBox Box)>();

            // API anahtarlarının kontrolü
            bool geminiHazir =
                !string.IsNullOrWhiteSpace(settings.GeminiApiKey);

            bool gptHazir =
                !string.IsNullOrWhiteSpace(settings.OpenAIApiKey);

            bool claudeHazir =
                !string.IsNullOrWhiteSpace(settings.ClaudeApiKey);

            bool groqHazir =
                !string.IsNullOrWhiteSpace(settings.GroqApiKey);

            bool routerHazir =
                !string.IsNullOrWhiteSpace(settings.OpenRouterApiKey);

            // Eksik API anahtarlarının belirlenmesi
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

            if (checkBox5.Checked && !routerHazir && !groqHazir)
                eksikler.Add("Qwen");

            if (eksikler.Count > 0)
            {
                MessageBox.Show(
                    "API anahtarı eksik modeller:\n" +
                    string.Join("\n", eksikler));

                return;
            }

            // Ücretli API kullanımı için onay
            if ((checkBox2.Checked && gptHazir) ||
                 checkBox3.Checked)
            {
                var onay = MessageBox.Show(
                    "Seçilen OpenAI veya Claude modelleri ücretli olabilir. " +
                    "Devam etmek istiyor musunuz?",
                    "API Kullanım Uyarısı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (onay != DialogResult.Yes)
                    return;
            }

            // 1. Gemini
            if (checkBox1.Checked)
            {
                models.Add((
                    new GeminiService(settings.GeminiApiKey),
                    richTextBox1));
            }

            // 2. GPT veya GPT-OSS
            if (checkBox2.Checked)
            {
                // OpenAI anahtarı varsa doğrudan GPT kullan.
                if (gptHazir)
                {
                    models.Add((
                        new OpenAIService(settings.OpenAIApiKey),
                        richTextBox2));
                }

                // OpenRouter üzerinden ücretsiz GPT-OSS
                else if (routerHazir)
                {
                    models.Add((
                        new OpenRouterModelService(
                            settings.OpenRouterApiKey,
                            "openai/gpt-oss-20b:free",
                            "GPT-OSS"),
                        richTextBox2));
                }

                // Groq üzerinden GPT-OSS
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

            // 3. Claude
            if (checkBox3.Checked)
            {
                models.Add((
                    new ClaudeService(settings.ClaudeApiKey),
                    richTextBox3));
            }

            // 4. Llama
            if (checkBox4.Checked)
            {
                models.Add((
                    new OpenRouterModelService(
                        settings.OpenRouterApiKey,
                        "meta-llama/llama-3.3-70b-instruct:free",
                        "Llama"),
                    richTextBox4));
            }

            // 5. Qwen
            if (checkBox5.Checked)
            {
                // OpenRouter üzerinden Qwen
                if (routerHazir)
                {
                    models.Add((
                        new OpenRouterModelService(
                            settings.OpenRouterApiKey,
                            "qwen/qwen3-32b:free",
                            "Qwen"),
                        richTextBox5));
                }

                // Groq üzerinden Qwen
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

            // En az bir model seçilmesi gerekiyor.
            if (models.Count == 0)
            {
                MessageBox.Show("En az bir model seçiniz.");
                return;
            }

            // Sorgu sırasında kontrolleri kapat.
            button1.Enabled = false;
            button3.Enabled = false;
            menuStrip1.Enabled = false;

            SetModelControls(false);

            textBox1.ReadOnly = true;

            // Önceki cevapları temizle.
            ClearResponses();

            progressBar1.Value = 0;

            label3.Text = "Durum: Modeller cevap veriyor...";

            int completed = 0;
            int successful = 0;

            List<Task> tasks = new List<Task>();

            // Her modelden asenkron cevap alınması
            async Task SendAsync(
                IAIService service,
                RichTextBox box)
            {
                box.Text = "Cevap bekleniyor...";

                AIResponse response =
                    await service.AskAsync(question);

                if (IsDisposed)
                    return;

                if (response.IsSuccess)
                {
                    box.Text = response.ResponseText;

                    box.AppendText(
                        $"\n\nYanıt süresi: {response.ResponseTime:F2} saniye");

                    successful++;
                }
                else
                {
                    box.Text = "Hata: " + response.ErrorMessage;
                }

                completed++;

                // İlerleme çubuğunun güncellenmesi
                progressBar1.Value =
                    completed * 100 / models.Count;

                label3.Text =
                    $"Durum: {completed}/{models.Count} model tamamlandı.";
            }

            try
            {
                // Bütün modellere eş zamanlı soru gönder.
                foreach (var model in models)
                {
                    tasks.Add(
                        SendAsync(model.Service, model.Box));
                }

                // Bütün modellerin tamamlanmasını bekle.
                await Task.WhenAll(tasks);

                if (!IsDisposed)
                {
                    label3.Text =
                        $"Durum: {successful}/{models.Count} model başarıyla cevapladı.";
                }
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    label3.Text = "Durum: Bir hata oluştu.";
                }
            }
            finally
            {
                // Sorgu tamamlandığında kontrolleri tekrar aç.
                if (!IsDisposed)
                {
                    button1.Enabled = true;
                    button3.Enabled = true;
                    menuStrip1.Enabled = true;

                    textBox1.ReadOnly = false;

                    SetModelControls(true);
                }
            }
        }

        private void ClearResponses()
        {
            richTextBox1.Clear();
            richTextBox2.Clear();
            richTextBox3.Clear();
            richTextBox4.Clear();
            richTextBox5.Clear();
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
            using ApiAyarlariForm form = new ApiAyarlariForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadApiSettings();
            }
        }
    }
}