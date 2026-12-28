
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace CokluYapayZekaFikirKarsilastirma
{
    public partial class YardimForm : Form
    {
        public YardimForm()
        {
            InitializeComponent();

            Load += YardimForm_Load;
            button1.Click += Button1_Click;

            richTextBox2.LinkClicked += ApiLink_Click;
        }

        private void YardimForm_Load(object? sender, EventArgs e)
        {
            richTextBox1.Text = @"GENEL BİLGİ

Çoklu Yapay Zekâ Fikir Karşılaştırma

Bu uygulama, aynı soruyu farklı yapay zekâ modellerine göndererek elde edilen cevapların karşılaştırılmasını sağlar.

UYGULAMANIN ÖZELLİKLERİ

• Birden fazla yapay zekâ modeline eş zamanlı soru gönderme.
• Modellerin cevaplarını ve yanıt sürelerini görüntüleme.
• Ortak görüşleri ve çelişkili noktaları analiz etme.
• Karşılaştırma sonuçlarını özetleme.
• Sorgu geçmişini yerel veritabanında saklama.
• Geçmiş sorguları görüntüleme, filtreleme ve silme.
• Sonuçları metin dosyası olarak dışa aktarma.
• API anahtarlarını yönetme ve test etme.

DESTEKLENEN API SERVİSLERİ

• Google Gemini
• Groq
• OpenRouter
• Cloudflare Workers AI
• Cohere

ÖNEMLİ BİLGİ

Yapay zekâ modellerinin cevapları her zaman doğru olmayabilir. Modellerin aynı görüşte olması, bilginin doğruluğunu garanti etmez.";

            richTextBox2.Text = @"API ANAHTARI YÖNETİMİ

Uygulamayı kullanabilmek için kullanmak istediğiniz yapay zekâ servislerinin API anahtarlarını edinmeniz gerekmektedir.

1. Google AI Studio (Gemini)
https://aistudio.google.com/apikey

2. Groq
https://console.groq.com/keys

3. OpenRouter
https://openrouter.ai/keys

4. Cloudflare Workers AI
https://dash.cloudflare.com/

5. Cohere
https://dashboard.cohere.com/

API ANAHTARI NASIL EKLENİR?

1. Kullanmak istediğiniz sağlayıcının sitesine giriş yapın.
2. API anahtarınızı oluşturun.
3. Uygulamadaki API Ayarları menüsünü açın.
4. Anahtarı ilgili sağlayıcının alanına yapıştırın.
5. Test Et butonuna basarak bağlantıyı kontrol edin.
6. Kaydet ve Devam Et butonuna basın.

Cloudflare Workers AI için ayrıca Account ID bilgisi gereklidir.

GÜVENLİK VE KULLANIM KOŞULLARI

• API anahtarlarınızı başka kişilerle paylaşmayınız.
• API anahtarlarınızı GitHub gibi herkese açık ortamlarda yayımlamayınız.
• Bütün servislerin API anahtarını edinmek zorunlu değildir.
• Ücretsiz kullanım hakları, ücretler ve kotalar sağlayıcıya ve hesap planına göre değişebilir.";

            richTextBox3.Text = @"UYGULAMA KULLANIMI

1. SORU GÖNDERME

• Ana ekrandaki soru alanına sorunuzu yazın.
• Kullanmak istediğiniz modelleri seçin.
• Modellere Sor butonuna basın.
• Cevapların tamamlanmasını bekleyin.
• Modellerin cevaplarını ve yanıt sürelerini inceleyin.

2. CEVAPLARI KARŞILAŞTIRMA

• En az iki modelin başarılı cevap vermesi gerekir.
• Cevapları Karşılaştır butonuna basın.
• Analiz işlemini onaylayın.
• Uzlaşı, Çelişki ve Özet bölümlerini inceleyin.
• Tablodan modellerin görüşlerini karşılaştırın.

3. SORGU GEÇMİŞİ

• Üst menüden Sorgu Geçmişi bölümünü açın.
• Arama ve filtreleme seçeneklerini kullanın.
• Bir sorgu seçerek Detaylar butonuna basın.
• Geçmiş model cevaplarını ve analiz sonuçlarını inceleyin.
• Gerektiğinde Sil butonuyla kaydı kaldırın.

4. DIŞA AKTARMA

• Karşılaştırma veya sorgu detay ekranını açın.
• Dışa Aktar butonuna basın.
• Dosyanın kaydedileceği konumu seçin.

5. YENİ SORGU

• Ana ekrandaki Temizle butonuna basın.
• Yeni sorunuzu girerek işlemi tekrarlayın.";

            richTextBox4.Text = @"SIK SORULAN SORULAR

API anahtarım neden çalışmıyor?

Anahtarın doğru girildiğini, geçerli olduğunu ve ilgili servise erişim yetkinizin bulunduğunu kontrol edin.

Bütün API anahtarlarını almam gerekiyor mu?

Hayır. Kullanmak istediğiniz servislerin API anahtarlarını eklemeniz yeterlidir. Karşılaştırma işlemi için en az iki başarılı model cevabı gereklidir.

HTTP 401 veya 403 hatası nedir?

API anahtarınız geçersiz olabilir veya ilgili servise erişim yetkiniz bulunmayabilir.

HTTP 404 hatası nedir?

İstenen kaynak bulunamıyor veya seçilen model artık kullanılabilir durumda olmayabilir.

HTTP 429 hatası nedir?

API kullanım kotası veya istek sınırı aşılmış olabilir.

Karşılaştırma butonu neden aktif değil?

Karşılaştırma işlemi için en az iki başarılı model cevabı gereklidir.

Bütün modeller ücretsiz mi?

Hayır. Ücretsiz ve ücretli kullanım seçenekleri bulunabilir. Kullanım koşulları API sağlayıcısına ve hesap planına bağlıdır.

Sorgularım uygulamayı kapatınca silinir mi?

Hayır. Başarıyla kaydedilen sorgular yerel SQLite veritabanında saklanır.

Geçmiş sorguları açmak API kotamı tüketir mi?

Hayır. Geçmiş sorgular ve kayıtlı analizler doğrudan yerel veritabanından okunur.

Analiz işlemi ek API kullanımı oluşturur mu?

Evet. Karşılaştırma ve analizi yenileme işlemleri yapay zekâ servisine yeni bir istek gönderir.

Modellerin ortak görüşü kesinlikle doğru mudur?

Hayır. Modellerin aynı görüşte olması bilginin doğruluğunu garanti etmez.";

            richTextBox5.Text = @"HAKKINDA

PROJE ADI

Çoklu Yapay Zekâ Fikir Karşılaştırma

PROJE TÜRÜ

Görsel Programlama Final Projesi

GELİŞTİRİCİLER

Zeynep Koz
Ömer Faruk Dilek

KULLANILAN TEKNOLOJİLER

• C#
• .NET
• Windows Forms
• SQLite
• REST API
• JSON
• Asenkron programlama (async / await)
• Git ve GitHub

PROJENİN AMACI

Farklı yapay zekâ modellerinin aynı soruya verdikleri cevapları tek bir uygulamada toplamak, karşılaştırmak ve kullanıcının farklı görüşleri incelemesini sağlamaktır.

SÜRÜM BİLGİSİ

Sürüm: 1.0";

            // Genel Bilgi sekmesi
            FormatText(richTextBox1,
                "GENEL BİLGİ",
                "Çoklu Yapay Zekâ Fikir Karşılaştırma",
                "UYGULAMANIN ÖZELLİKLERİ",
                "DESTEKLENEN API SERVİSLERİ",
                "ÖNEMLİ BİLGİ");

            // API Ayarları sekmesi
            FormatText(richTextBox2,
                "API ANAHTARI YÖNETİMİ",
                "1. Google AI Studio (Gemini)",
                "2. Groq",
                "3. OpenRouter",
                "4. Cloudflare Workers AI",
                "5. Cohere",
                "API ANAHTARI NASIL EKLENİR?",
                "GÜVENLİK VE KULLANIM KOŞULLARI");

            // Kullanım sekmesi
            FormatText(richTextBox3,
                "UYGULAMA KULLANIMI",
                "1. SORU GÖNDERME",
                "2. CEVAPLARI KARŞILAŞTIRMA",
                "3. SORGU GEÇMİŞİ",
                "4. DIŞA AKTARMA",
                "5. YENİ SORGU");

            // Sık Sorulan Sorular sekmesi
            FormatText(richTextBox4,
                "SIK SORULAN SORULAR",
                "API anahtarım neden çalışmıyor?",
                "Bütün API anahtarlarını almam gerekiyor mu?",
                "HTTP 401 veya 403 hatası nedir?",
                "HTTP 404 hatası nedir?",
                "HTTP 429 hatası nedir?",
                "Karşılaştırma butonu neden aktif değil?",
                "Bütün modeller ücretsiz mi?",
                "Sorgularım uygulamayı kapatınca silinir mi?",
                "Geçmiş sorguları açmak API kotamı tüketir mi?",
                "Analiz işlemi ek API kullanımı oluşturur mu?",
                "Modellerin ortak görüşü kesinlikle doğru mudur?");

            // Hakkında sekmesi
            FormatText(richTextBox5,
                "HAKKINDA",
                "PROJE ADI",
                "PROJE TÜRÜ",
                "GELİŞTİRİCİLER",
                "KULLANILAN TEKNOLOJİLER",
                "PROJENİN AMACI",
                "SÜRÜM BİLGİSİ");
        }

        private void FormatText(
            RichTextBox box,
            string mainTitle,
            params string[] subTitles)
        {
            box.BackColor = Color.White;
            box.ForeColor = Color.Black;
            box.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            box.BorderStyle = BorderStyle.None;
            box.ReadOnly = true;

            box.SelectAll();
            box.SelectionFont = box.Font;
            box.SelectionColor = Color.Black;

            // Ana başlık
            FormatHeading(box, mainTitle, 14F);

            // Alt başlıklar
            foreach (string title in subTitles)
            {
                FormatHeading(box, title, 11F);
            }

            box.Select(0, 0);
            box.ScrollToCaret();
        }

        private void FormatHeading(
            RichTextBox box,
            string heading,
            float fontSize)
        {
            int index = box.Text.IndexOf(
                heading,
                StringComparison.Ordinal);

            if (index >= 0)
            {
                box.Select(index, heading.Length);

                using Font headingFont =
                    new Font("Segoe UI", fontSize, FontStyle.Bold);

                box.SelectionFont = headingFont;
                box.SelectionColor = Color.Black;
            }
        }

        private void ApiLink_Click(
            object? sender, LinkClickedEventArgs e)
        {
            if (!Uri.TryCreate(
                    e.LinkText,
                    UriKind.Absolute,
                    out Uri? uri) ||
                uri.Scheme != Uri.UriSchemeHttps)
            {
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = uri.AbsoluteUri,
                    UseShellExecute = true
                });
            }
            catch (Exception)
            {
                MessageBox.Show("Bağlantı açılamadı.");
            }
        }

        private void Button1_Click(
            object? sender, EventArgs e)
        {
            Close();
        }
    }
}
