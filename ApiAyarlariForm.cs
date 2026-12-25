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

        public ApiAyarlariForm()
        {
            InitializeComponent();

            keyBoxes = new[]
            {
                textBox1, textBox2, textBox3,
                textBox4, textBox5
            };

            statusLabels = new[]
            {
                label8, label9, label10,
                label11, label12
            };

            testButtons = new[]
            {
                button1, button2, button3,
                button4, button5
            };

            // API anahtarı alma bağlantıları
            linkLabel1.LinkClicked += (s, e) =>
                OpenLink("https://aistudio.google.com/apikey");

            linkLabel2.LinkClicked += (s, e) =>
                OpenLink("https://platform.openai.com/api-keys");

            linkLabel3.LinkClicked += (s, e) =>
                OpenLink("https://console.anthropic.com/");

            linkLabel4.LinkClicked += (s, e) =>
                OpenLink("https://console.groq.com/keys");

            linkLabel5.LinkClicked += (s, e) =>
                OpenLink("https://openrouter.ai/keys");

            // API bağlantı testleri
            for (int i = 0; i < testButtons.Length; i++)
            {
                int index = i;

                testButtons[i].Click += async (s, e) =>
                    await TestConnectionAsync(index);

                keyBoxes[i].TextChanged += (s, e) =>
                {
                    statusLabels[index].Text =
                        string.IsNullOrWhiteSpace(keyBoxes[index].Text)
                        ? "Tanımlanmadı"
                        : "Test edilmedi";

                    statusLabels[index].ForeColor = Color.Gray;
                };

                keyBoxes[i].UseSystemPasswordChar = true;
            }

            checkBox1.CheckedChanged += ShowHideKeys;
            button6.Click += SaveSettings;

            button7.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Load += ApiAyarlariForm_Load;
        }

        // Kaydedilmiş API anahtarlarını yükle
        private void ApiAyarlariForm_Load(object? sender, EventArgs e)
        {
            try
            {
                ApiSettings settings = ApiKeyService.Load();

                textBox1.Text = settings.GeminiApiKey;
                textBox2.Text = settings.OpenAIApiKey;
                textBox3.Text = settings.ClaudeApiKey;
                textBox4.Text = settings.GroqApiKey;
                textBox5.Text = settings.OpenRouterApiKey;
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
                MessageBox.Show("Bağlantı açılamadı.");
            }
        }

        // API anahtarlarını göster veya gizle
        private void ShowHideKeys(object? sender, EventArgs e)
        {
            foreach (TextBox box in keyBoxes)
            {
                box.UseSystemPasswordChar = !checkBox1.Checked;
            }
        }

        // Seçilen API bağlantısını test et
        private async Task TestConnectionAsync(int index)
        {
            string apiKey = keyBoxes[index].Text.Trim();

            testButtons[index].Enabled = false;
            statusLabels[index].Text = "Test ediliyor...";
            statusLabels[index].ForeColor = Color.DarkOrange;

            try
            {
                var result = await ApiTestService.TestAsync(
                    index, apiKey);

                if (IsDisposed)
                    return;

                if (keyBoxes[index].Text.Trim() != apiKey)
                    return;

                statusLabels[index].Text = result.Message;

                statusLabels[index].ForeColor = result.Success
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
        private void SaveSettings(object? sender, EventArgs e)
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

            ApiSettings settings = new ApiSettings
            {
                GeminiApiKey = textBox1.Text.Trim(),
                OpenAIApiKey = textBox2.Text.Trim(),
                ClaudeApiKey = textBox3.Text.Trim(),
                GroqApiKey = textBox4.Text.Trim(),
                OpenRouterApiKey = textBox5.Text.Trim()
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