using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CokluYapayZekaFikirKarsilastirma.Models;
using CokluYapayZekaFikirKarsilastirma.Services;

namespace CokluYapayZekaFikirKarsilastirma
{
    public partial class ApiAyarlariForm : Form
    {
        private readonly TextBox[] keyBoxes;
        private readonly Label[] statusLabels;
        private readonly Button[] testButtons;

        private string cloudflareAccountId = "";

        public ApiAyarlariForm()
        {
            InitializeComponent();

            // Sağlayıcıların kod içerisindeki sırası
            keyBoxes = new[]
            {
                textBox1, // Gemini
                textBox2, // OpenAI
                textBox3, // Claude
                textBox4, // Groq
                textBox5, // OpenRouter
                textBox6, // Cloudflare
                textBox7  // Cohere
            };

            // Senin tasarımındaki durum Label'ları
            statusLabels = new[]
            {
                label8,  // Gemini
                label14, // OpenAI
                label13, // Claude
                label9,  // Groq
                label10, // OpenRouter
                label11, // Cloudflare
                label12  // Cohere
            };

            testButtons = new[]
            {
                button1, // Gemini
                button2, // OpenAI
                button3, // Claude
                button4, // Groq
                button5, // OpenRouter
                button8, // Cloudflare
                button9  // Cohere
            };

            // API anahtarı alma bağlantıları

            linkLabel1.LinkClicked += (s, e) =>
                OpenLink(
                    "https://aistudio.google.com/apikey");

            linkLabel2.LinkClicked += (s, e) =>
                OpenLink(
                    "https://console.groq.com/keys");

            linkLabel3.LinkClicked += (s, e) =>
                OpenLink(
                    "https://openrouter.ai/settings/keys");

            linkLabel4.LinkClicked += (s, e) =>
                OpenLink(
                    "https://dash.cloudflare.com/");

            linkLabel5.LinkClicked += (s, e) =>
                OpenLink(
                    "https://dashboard.cohere.com/api-keys");

            linkLabel6.LinkClicked += (s, e) =>
                OpenLink(
                    "https://console.anthropic.com/");

            linkLabel7.LinkClicked += (s, e) =>
                OpenLink(
                    "https://platform.openai.com/api-keys");

            // Test butonlarının olay bağlantıları
            for (int i = 0; i < testButtons.Length; i++)
            {
                int index = i;

                testButtons[i].Click += async (s, e) =>
                    await TestConnectionAsync(index);

                keyBoxes[i].TextChanged += (s, e) =>
                {
                    statusLabels[index].Text =
                        string.IsNullOrWhiteSpace(
                            keyBoxes[index].Text)
                        ? "Tanımlanmadı"
                        : "Test edilmedi";

                    statusLabels[index].ForeColor =
                        Color.Gray;
                };

                keyBoxes[i].UseSystemPasswordChar = true;
            }

            // Anahtarları göster / gizle
            checkBox1.CheckedChanged += ShowHideKeys;

            // Kaydet ve Devam Et
            button6.Click += SaveSettings;

            // Kapat
            button7.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Load += ApiAyarlariForm_Load;
        }

        // Kaydedilen API ayarlarını yükle
        private void ApiAyarlariForm_Load(
            object? sender, EventArgs e)
        {
            try
            {
                ApiSettings settings =
                    ApiKeyService.Load();

                textBox1.Text = settings.GeminiApiKey;
                textBox2.Text = settings.OpenAIApiKey;
                textBox3.Text = settings.ClaudeApiKey;
                textBox4.Text = settings.GroqApiKey;
                textBox5.Text = settings.OpenRouterApiKey;
                textBox6.Text = settings.CloudflareApiToken;
                textBox7.Text = settings.CohereApiKey;

                cloudflareAccountId =
                    settings.CloudflareAccountId;
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Kaydedilmiş API ayarları okunamadı.",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // API anahtarı alma sayfasını aç
        private void OpenLink(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Bağlantı açılamadı.");
            }
        }

        // API anahtarlarını göster veya gizle
        private void ShowHideKeys(
            object? sender, EventArgs e)
        {
            foreach (TextBox box in keyBoxes)
            {
                box.UseSystemPasswordChar =
                    !checkBox1.Checked;
            }
        }

        // Cloudflare Account ID giriş penceresi
        private bool AskCloudflareAccountId()
        {
            using Form dialog = new Form
            {
                Text = "Cloudflare Hesap Bilgileri",
                ClientSize = new Size(450, 165),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false
            };

            Label info = new Label
            {
                Text = "Cloudflare Account ID bilginizi giriniz:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            TextBox input = new TextBox
            {
                Location = new Point(20, 50),
                Size = new Size(410, 30),
                Text = cloudflareAccountId,
                MaxLength = 32
            };

            Button okButton = new Button
            {
                Text = "Tamam",
                Location = new Point(220, 110),
                Size = new Size(100, 35),
                DialogResult = DialogResult.OK
            };

            Button cancelButton = new Button
            {
                Text = "İptal",
                Location = new Point(330, 110),
                Size = new Size(100, 35),
                DialogResult = DialogResult.Cancel
            };

            dialog.Controls.Add(info);
            dialog.Controls.Add(input);
            dialog.Controls.Add(okButton);
            dialog.Controls.Add(cancelButton);

            dialog.AcceptButton = okButton;
            dialog.CancelButton = cancelButton;

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return false;

            string value = input.Text.Trim();

            if (value.Length != 32 ||
                !value.All(Uri.IsHexDigit))
            {
                MessageBox.Show(
                    "Geçerli bir Cloudflare Account ID giriniz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            cloudflareAccountId = value;

            return true;
        }

        // API bağlantısını test et
        private async Task TestConnectionAsync(int index)
        {
            string apiKey =
                keyBoxes[index].Text.Trim();

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                statusLabels[index].Text =
                    "Anahtar eksik";

                statusLabels[index].ForeColor =
                    Color.Red;

                return;
            }

            // Cloudflare için ek hesap bilgisi iste.
            // Önceden kayıtlı ID varsa kutuda hazır gelir.
            if (index == 5)
            {
                if (!AskCloudflareAccountId())
                    return;
            }

            string testedAccountId =
                index == 5 ? cloudflareAccountId : "";

            testButtons[index].Enabled = false;

            statusLabels[index].Text =
                "Test ediliyor...";

            statusLabels[index].ForeColor =
                Color.DarkOrange;

            try
            {
                var result =
                    await ApiTestService.TestAsync(
                        index,
                        apiKey,
                        testedAccountId);

                if (IsDisposed)
                    return;

                // Test sırasında değiştirilmiş anahtara
                // eski test sonucunu yazma.
                if (keyBoxes[index].Text.Trim() != apiKey)
                    return;

                if (index == 5 &&
                    cloudflareAccountId != testedAccountId)
                    return;

                statusLabels[index].Text =
                    result.Message;

                statusLabels[index].ForeColor =
                    result.Success
                    ? Color.Green
                    : Color.Red;
            }
            finally
            {
                if (!IsDisposed)
                    testButtons[index].Enabled = true;
            }
        }

        // API anahtarlarını kaydet
        private void SaveSettings(
            object? sender, EventArgs e)
        {
            if (keyBoxes.All(box =>
                string.IsNullOrWhiteSpace(box.Text)))
            {
                MessageBox.Show(
                    "En az bir API anahtarı giriniz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Cloudflare anahtarı girilmiş fakat
            // Account ID girilmemişse kullanıcıdan iste.
            if (!string.IsNullOrWhiteSpace(textBox6.Text))
            {
                if (cloudflareAccountId.Length != 32 ||
                    !cloudflareAccountId.All(Uri.IsHexDigit))
                {
                    if (!AskCloudflareAccountId())
                        return;
                }
            }

            ApiSettings settings = new ApiSettings
            {
                GeminiApiKey =
                    textBox1.Text.Trim(),

                OpenAIApiKey =
                    textBox2.Text.Trim(),

                ClaudeApiKey =
                    textBox3.Text.Trim(),

                GroqApiKey =
                    textBox4.Text.Trim(),

                OpenRouterApiKey =
                    textBox5.Text.Trim(),

                CloudflareApiToken =
                    textBox6.Text.Trim(),

                CloudflareAccountId =
                    string.IsNullOrWhiteSpace(textBox6.Text)
                    ? ""
                    : cloudflareAccountId,

                CohereApiKey =
                    textBox7.Text.Trim()
            };

            try
            {
                ApiKeyService.Save(settings);

                MessageBox.Show(
                    "API ayarları başarıyla kaydedildi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;

                Close();
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "API ayarları kaydedilemedi.",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}