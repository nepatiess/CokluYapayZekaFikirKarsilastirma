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

## Desteklenen API servisleri

| API sağlayıcısı | API anahtarı / yönetim sayfası |
| --- | --- |
| Google Gemini | [Google AI Studio](https://aistudio.google.com/apikey) |
| Groq | [Groq Console](https://console.groq.com/keys) |
| OpenRouter | [OpenRouter](https://openrouter.ai/keys) |
| Cloudflare Workers AI | [Cloudflare Dashboard](https://dash.cloudflare.com/) |
| Cohere | [Cohere Dashboard](https://dashboard.cohere.com/) |

Ana ekran beş servis seçeneği sunar. Her servis için geçerli API anahtarı ve ilgili modele erişim gerekir. Bütün anahtarların girilmesi zorunlu değildir. Karşılaştırma için en az iki başarılı model cevabı alınmalıdır. Ücretsiz haklar, ücretler ve kotalar sağlayıcıya ve hesap planına bağlıdır.

## Kullanılan teknolojiler

- C# ve .NET
- Windows Forms
- SQLite / Microsoft.Data.Sqlite
- REST API ve JSON
- HttpClient
- Asenkron programlama (async/await)
- Git ve GitHub

## Kurulum ve başka bir bilgisayarda çalıştırma

Uygulama Windows masaüstü sistemleri için geliştirilmiştir. Soru gönderme ve karşılaştırma için internet bağlantısı ve kullanıcının kendi API anahtarları gerekir.

### Yöntem 1 — Yayımlanmış uygulama ile çalıştırma (önerilen)

Bu yöntem, teslim paketinde Windows x64 için self-contained olarak yayımlanmış uygulama bulunuyorsa kullanılabilir.

1. Teslim paketindeki uygulama ZIP dosyasını bilgisayarınıza indirin.
2. ZIP dosyasını tamamen bir klasöre çıkartın. Uygulamayı ZIP içinden doğrudan açmayın.
3. Çıkartılan klasördeki `CokluYapayZekaFikirKarsilastirma.exe` dosyasını çift tıklayarak başlatın.
4. Uygulamanın yanındaki DLL ve diğer dosyaları silmeyin veya birbirinden ayırmayın.
5. **API Ayarları** ekranından kullanacağınız servisleri tanımlayın.

Self-contained pakette gerekli .NET çalışma zamanı bulunur; uyumlu 64 bit Windows sisteminde Visual Studio veya ayrı bir .NET SDK kurulumu gerekmez. İlk açılışta kişisel API anahtarlarınızı girmeniz gerekir. Uygulama yerel verilerini kendisi oluşturur; ayrıca SQLite sunucusu kurulmaz.

### Yöntem 2 — Kaynak koddan çalıştırma

**Gereksinimler**

- Uyumlu Windows işletim sistemi.
- [Visual Studio Community](https://visualstudio.microsoft.com/vs/community/) ve **.NET masaüstü geliştirme** iş yükü.
- Projeye ait `.csproj` dosyasındaki `TargetFramework` değerine uygun [.NET SDK](https://dotnet.microsoft.com/download). Gerekirse Visual Studio Installer üzerinden yükleyin.
- NuGet paketlerini indirmek ve API servislerini kullanmak için internet erişimi.
- Kullanılacak servislere ait API anahtarları.

**Adımlar**

1. GitHub deposunu açın ve **Code → Download ZIP** üzerinden kaynak kodu indirin, ardından ZIP dosyasını çıkartın. Git kuruluysa alternatif olarak şu komutu kullanın:

   ```bash
   git clone https://github.com/nepatiess/CokluYapayZekaFikirKarsilastirma.git
   ```

2. Proje klasöründeki `.sln` veya `.slnx` çözüm dosyasını Visual Studio ile açın.
3. **Çözüm Gezgini** üzerinden NuGet paketlerinin geri yüklenmesini bekleyin. Gerekirse çözüme sağ tıklayıp **Restore NuGet Packages / NuGet Paketlerini Geri Yükle** seçeneğini kullanın.
4. Windows Forms projesini başlangıç projesi olarak seçin.
5. **Derle → Çözümü Derle** seçeneğini kullanın.
6. **F5** veya **Ctrl+F5** ile uygulamayı başlatın.
7. API Ayarları ekranından anahtarlarınızı girin ve aşağıdaki kullanım adımlarını uygulayın.

### Windows x64 çalıştırılabilir paketini oluşturma

Kaynak kodu yayımlamak için Windows üzerinde uygun .NET SDK yüklüyken, uygulamanın `.csproj` dosyasının bulunduğu dizinde aşağıdaki komutu çalıştırın:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -p:PublishTrimmed=false -o ./publish
```

Oluşan `publish` klasörünün içindeki EXE ve tüm yardımcı dosyaları birlikte paketleyin. API anahtarlarını, yerel ayar dosyalarını veya kişisel sorgu geçmişini dağıtım paketine eklemeyin. Paketi başka bir Windows bilgisayarda veya temiz bir Windows kullanıcı hesabında test edin.

### API anahtarı edinme ve tanımlama

1. Yukarıdaki tablodaki sağlayıcı bağlantısını açın.
2. Kendi hesabınızla giriş yapın veya yeni hesap oluşturun.
3. Sağlayıcının API anahtarı yönetim bölümünden yeni bir anahtar oluşturun. Gerekirse kullanım kotası, model erişimi ve faturalandırma koşullarını kontrol edin.
4. Uygulamada **API Ayarları** menüsünü açın.
5. Anahtarı ilgili sağlayıcının giriş alanına yapıştırın. Cloudflare Workers AI için Account ID bilgisi de gereklidir; bu servisin uygulamada beklenen giriş biçimine uygun olarak tanımlanması gerekir.
6. **Test Et** butonuna basın. Başarılı bağlantı durumunu kontrol edin.
7. Kullanmak istediğiniz diğer servisleri de tanımlayın. Karşılaştırma yapabilmek için en az iki servisten başarılı cevap almanız gerekir.
8. **Kaydet ve Devam Et** butonuna basın.

Bağlantı testinin başarılı olması, her modelin kullanım kotasının veya model erişiminin yeterli olduğu anlamına gelmez. Anahtarları paylaşmayın; teslim paketinde hazır kişisel API anahtarı bulunmaz.

### Sık karşılaşılan sorunlar

| Sorun | Çözüm |
| --- | --- |
| Program açılmıyor | ZIP dosyasını tamamen çıkartın, işletim sistemi ve işlemci mimarisini kontrol edin. Kaynak koddan çalıştırıyorsanız uygun SDK'yı yükleyin. |
| NuGet paketleri eksik | İnternet bağlantısını kontrol edin ve paketleri geri yükleyin. |
| HTTP 401 / 403 | API anahtarını, hesabın erişim izinlerini ve sağlayıcı ayarlarını kontrol edin. |
| HTTP 404 | Modelin ve API adresinin erişilebilirliğini kontrol edin. |
| HTTP 429 | Kullanım kotasını ve istek sınırlarını kontrol edin. |
| Karşılaştırma butonu aktif değil | En az iki modelin başarılı cevap verdiğinden emin olun. |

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
