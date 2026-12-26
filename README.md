# Çoklu Yapay Zekâ Fikir Karşılaştırma

Görsel Programlama dersi kapsamında geliştirilen, farklı yapay zekâ modellerinin aynı soruya verdiği cevapları bir araya getiren ve karşılaştıran bir Windows Forms uygulamasıdır.

## Projenin amacı

Farklı büyük dil modellerinin cevaplarını tek bir ekranda incelemeyi, ortak ve farklı görüşleri belirlemeyi ve kullanıcıya karşılaştırmalı bir özet sunmayı amaçlar. Kullanıcı, kendi API anahtarını girerek kullanmak istediği modelleri seçebilir.

## Özellikler

- Seçilen modellere eş zamanlı soru gönderme
- Model cevaplarını ayrı alanlarda ve yanıt süreleriyle birlikte gösterme
- Uzlaşı, çelişki ve genel özet analizi
- API anahtarı ekleme, test etme ve yönetme
- SQLite ile sorgu geçmişini ve analizleri saklama
- Geçmiş sorguları arama, filtreleme, inceleme ve silme
- Karşılaştırma sonuçlarını ve sorgu detaylarını TXT biçiminde dışa aktarma
- Uygulama içi yardım ve kullanım kılavuzu

## Desteklenen modeller ve API sağlayıcıları

| Model | API sağlayıcısı |
| --- | --- |
| Gemini | [Google AI Studio](https://aistudio.google.com/apikey) |
| GPT / GPT-OSS | [OpenAI](https://platform.openai.com/api-keys), [Groq](https://console.groq.com/keys), [OpenRouter](https://openrouter.ai/keys) |
| Claude | [Anthropic](https://console.anthropic.com/) |
| Llama | [Cloudflare Workers AI](https://dash.cloudflare.com/), [OpenRouter](https://openrouter.ai/keys) |
| Qwen | [Groq](https://console.groq.com/keys), [OpenRouter](https://openrouter.ai/keys) |
| Command | [Cohere](https://dashboard.cohere.com/) |

Uygulama altı model seçeneği sunar. Modellerin kullanılabilirliği, API anahtarına, sağlayıcının güncel model erişimine ve hesap planına bağlıdır. Bazı sağlayıcılar sınırlı ücretsiz kullanım sunarken bazı işlemler ücretli olabilir.

## Kullanılan teknolojiler

- C# ve .NET
- Windows Forms
- SQLite / Microsoft.Data.Sqlite
- REST API ve JSON
- HttpClient
- Asenkron programlama (async/await)
- Git ve GitHub

## Kurulum

### Gereksinimler

- Windows işletim sistemi
- Visual Studio (.NET masaüstü geliştirme iş yükü)
- Projenin .csproj dosyasında belirtilen hedef .NET sürümüne uygun SDK
- İnternet bağlantısı
- Kullanılacak servislere ait API anahtarları

### Projeyi çalıştırma

1. Depoyu klonlayın:

   ```bash
   git clone https://github.com/nepatiess/CokluYapayZekaFikirKarsilastirma.git
   ```

2. İndirilen klasördeki Visual Studio çözüm dosyasını (.sln veya .slnx) açın.
3. NuGet paketlerinin geri yüklenmesini bekleyin. Gerekirse **Restore NuGet Packages** işlemini uygulayın.
4. **F5** tuşuyla uygulamayı çalıştırın.

### API ayarları

1. Yukarıdaki sağlayıcı bağlantılarından kullanmak istediğiniz servisin hesabına giriş yapın.
2. API anahtarı oluşturun ve güvenli bir yerde saklayın.
3. Uygulamadaki **API Ayarları** ekranını açın.
4. Anahtarı ilgili sağlayıcının alanına girin. Cloudflare için ayrıca Account ID bilgisi gereklidir.
5. **Test Et** butonuyla bağlantıyı kontrol edin.
6. **Kaydet ve Devam Et** butonuna basın.

Bağlantı testinin başarılı olması, her modelin kullanım kotasının veya model erişiminin yeterli olduğu anlamına gelmez.

## Kullanım

1. Ana ekrana bir soru yazın.
2. Kullanmak istediğiniz modelleri seçin ve **Modellere Sor** butonuna basın.
3. Modellerin cevaplarını ve yanıt sürelerini inceleyin.
4. En az iki başarılı cevap alındıktan sonra **Cevapları Karşılaştır** butonuyla analiz işlemini başlatın.
5. Uzlaşı, çelişki ve özet sonuçlarını inceleyin. İsterseniz sonucu bir metin dosyası olarak dışa aktarın.
6. **Sorgu Geçmişi** menüsünden kayıtlı sorgulara ve analizlerine ulaşın.
7. Yeni bir sorgu için **Temizle** butonunu kullanın.

## Uygulama ekranları

| Form | Açıklama |
| --- | --- |
| AnaEkranForm | Soru girişi, model seçimi ve model cevaplarının gösterilmesi |
| ApiAyarlariForm | API anahtarlarını girme, doğrulama ve kaydetme |
| KarsilastirmaForm | Ortak görüşler, çelişkiler ve özet analizi |
| GecmisForm | Sorgu geçmişini listeleme, filtreleme ve silme |
| SorguDetayForm | Kayıtlı model cevaplarını ve analizleri inceleme |
| YardimForm | Kullanım kılavuzu, API bağlantıları ve sık sorulan sorular |

## Veri saklama ve güvenlik

- API anahtarları kaynak kodda sabit olarak tutulmaz; uygulamanın yerel ayarlarında saklanır.
- Sorgular, model cevapları ve analiz sonuçları yerel SQLite veritabanına kaydedilir.
- Sorular seçilen API sağlayıcılarına gönderilir. Karşılaştırma sırasında model cevapları da analiz yapan servise gönderilir.
- API anahtarlarınızı, kişisel verilerinizi veya gizli bilgilerinizi GitHub üzerinde paylaşmayın.
- Gerçek API kullanımında sağlayıcıların kota ve ücret koşullarını kontrol edin.

## Sınırlılıklar

- Yapay zekâ modelleri hatalı veya eksik cevap üretebilir; modeller arası uzlaşı, bilginin doğruluğunun kanıtı değildir.
- İnternet bağlantısına, API servislerinin erişilebilirliğine ve hesap kotalarına ihtiyaç duyulur.
- Karşılaştırma ve analizi yenileme işlemleri ek API kullanımı oluşturur.
- API sağlayıcıları model isimlerini veya erişim koşullarını değiştirebilir.

## Geliştiriciler

- Zeynep Koz
- Ömer Faruk Dilek

Görsel Programlama dersi final projesi.
