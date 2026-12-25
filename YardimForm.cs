using System;
using System.Diagnostics;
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

Bu uygulama, aynı soruyu farklı yapay zekâ modellerine göndererek
elde edilen cevapların karşılaştırılmasını sağlar.

UYGULAMANIN ÖZELLİKLERİ

• Birden fazla yapay zekâ modeline eş zamanlı soru gönderme.
• Modellerin cevaplarını ve yanıt sürelerini görüntüleme.
• Ortak görüşleri ve çelişkili noktaları analiz etme.
• Karşılaştırma sonuçlarını özetleme.
• Sorgu geçmişini veritabanında saklama.
• Geçmiş sorguları görüntüleme, filtreleme ve silme.
• Sonuçları metin dosyası olarak dışa aktarma.
• API anahtarlarını yönetme.

DESTEKLENEN MODELLER

• Gemini
• GPT / GPT-OSS
• Claude
• Llama
• Qwen
• Command (Cohere)

Yapay zekâ modellerinin cevapları her zaman doğru olmayabilir.
Modellerin aynı görüşte olması, bilginin doğruluğunu garanti etmez.";

            richTextBox2.Text = @"API ANAHTARI YÖNETİMİ

Uygulamayı kullanabilmek için ilgili yapay zekâ servisinin
API anahtarını edinmeniz gerekmektedir.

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

6. OpenAI (GPT)
https://platform.openai.com/api-keys

7. Anthropic (Claude)
https://console.anthropic.com/

API ANAHTARI NASIL EKLENİR?

1. Kullanmak istediğiniz sağlayıcının sitesine giriş yapın.
2. API anahtarınızı oluşturun.
3. Uygulamadaki API Ayarları menüsünü açın.
4. Anahtarı ilgili sağlayıcının alanına yapıştırın.
5. Test Et butonuna basın.
6. Kaydet ve Devam Et butonuna basın.

Cloudflare için ayrıca Account ID bilgisi gereklidir.

API anahtarlarınızı başka kişilerle paylaşmayınız.
Servislerin ücretsiz kullanım hakları, ücretleri ve kotaları
sağlayıcıya ve hesap planına göre değişebilir.";

            richTextBox3.Text = @"UYGULAMA KULLANIMI

1. SORU GÖNDERME

• Ana ekrandaki soru alanına sorunuzu yazın.
• Kullanmak istediğiniz modelleri seçin.
• Modellere Sor butonuna basın.
• Cevapların tamamlanmasını bekleyin.

2. CEVAPLARI KARŞILAŞTIRMA

• En az iki modelin başarılı cevap vermesi gerekir.
• Cevapları Karşılaştır butonuna basın.
• Analiz işlemini onaylayın.
• Uzlaşı, çelişki ve özet bölümlerini inceleyin.

3. SORGU GEÇMİŞİ

• Üst menüden Sorgu Geçmişi bölümünü açın.
• Arama ve filtreleme seçeneklerini kullanın.
• Bir sorgu seçerek Detaylar butonuna basın.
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

Anahtarın doğru girildiğini, süresinin dolmadığını ve ilgili
servise erişim yetkinizin bulunduğunu kontrol edin.

HTTP 401 veya 403 hatası nedir?

API anahtarınız veya erişim yetkiniz geçersiz olabilir.

HTTP 404 hatası nedir?

Seçilen model artık kullanılabilir olmayabilir veya
hesabınızın ilgili modele erişimi bulunmayabilir.

HTTP 429 hatası nedir?

API kullanım kotası veya istek sınırı aşılmış olabilir.

Karşılaştırma butonu neden aktif değil?

Karşılaştırma işlemi için en az iki başarılı model cevabı
gereklidir.

Bütün modeller ücretsiz mi?

Hayır. Ücretsiz ve ücretli kullanım seçenekleri bulunabilir.
Kullanım koşulları API sağlayıcısına ve hesap planına bağlıdır.

Sorgularım uygulamayı kapatınca silinir mi?

Hayır. Başarıyla kaydedilen sorgular yerel SQLite
veritabanında saklanır.

Analiz işlemi ek API kullanımı oluşturur mu?

Evet. Karşılaştırma ve analizi yenileme işlemleri
yapay zekâ servisine yeni bir istek gönderir.";

            richTextBox5.Text = @"HAKKINDA

Proje Adı:
Çoklu Yapay Zekâ Fikir Karşılaştırma

Proje Türü:
Görsel Programlama Final Projesi

Geliştiriciler:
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

Farklı yapay zekâ modellerinin aynı soruya verdikleri
cevapları tek bir uygulamada toplamak, karşılaştırmak
ve kullanıcının farklı görüşleri incelemesini sağlamaktır.

Sürüm: 1.0";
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