# Çoklu Yapay Zekâ Fikir Karşılaştırma

Düzce Üniversitesi Bilgisayar Mühendisliği Bölümü BM442 Görsel Programlama dersi kapsamında geliştirilen, farklı yapay zekâ servislerinin aynı soruya verdiği cevapları bir araya getiren ve karşılaştıran bir Windows Forms masaüstü uygulamasıdır.

## Projenin amacı

Proje, farklı büyük dil modellerinin cevaplarını tek bir ekranda incelemeyi, ortak ve farklı görüşleri belirlemeyi ve kullanıcıya karşılaştırmalı bir özet sunmayı amaçlar. Kullanıcı, kendi API anahtarlarını tanımlayarak kullanacağı servisleri seçebilir.

## Özellikler

- Seçilen yapay zekâ servislerine eş zamanlı soru gönderme
- Model cevaplarını ayrı alanlarda ve yanıt süreleriyle birlikte görüntüleme
- Uzlaşı, çelişki ve genel özet analizi
- API anahtarı ekleme, test etme ve güvenli yerel saklama
- SQLite ile sorgu geçmişini, cevapları ve analiz özetlerini saklama
- Geçmiş sorguları arama, filtreleme, inceleme ve silme
- Karşılaştırma sonuçlarını ve sorgu detaylarını TXT olarak dışa aktarma
- Sorgu detaylarını panoya kopyalama
- Uygulama içi yardım ve kullanım kılavuzu

## Desteklenen API servisleri

| API sağlayıcısı | API anahtarı / yönetim sayfası |
| --- | --- |
| Google Gemini | [Google AI Studio](https://aistudio.google.com/apikey) |
| Groq | [Groq Console](https://console.groq.com/keys) |
| OpenRouter | [OpenRouter](https://openrouter.ai/settings/keys) |
| Cloudflare Workers AI | [Cloudflare Dashboard](https://dash.cloudflare.com/) |
| Cohere | [Cohere Dashboard](https://dashboard.cohere.com/api-keys) |

Ana ekran beş servis seçeneği sunar. Her servis için geçerli API anahtarı ve ilgili modele erişim gerekir. Bütün anahtarların tanımlanması zorunlu değildir. Soru göndermek için en az bir servis, karşılaştırma yapmak için ise en az iki başarılı model cevabı gereklidir.

Ücretsiz kullanım hakları, ücretler, model erişimi ve istek kotaları sağlayıcıya ve hesap planına göre değişebilir.

## Kullanılan teknolojiler

- C# ve .NET 11 (`net11.0-windows`)
- Windows Forms
- SQLite / Microsoft.Data.Sqlite
- REST API, HTTP ve JSON
- HttpClient ve System.Text.Json
- DPAPI (Windows Data Protection API)
- Asenkron programlama (async/await)
- Git ve GitHub

## Kurulum ve başka bir bilgisayarda çalıştırma

Uygulama Windows masaüstü sistemleri için geliştirilmiştir. Yapay zekâ servislerine soru göndermek ve karşılaştırma yapmak için internet bağlantısı ve kullanıcının kendi API anahtarları gerekir.

### Yöntem 1 — Yayımlanmış uygulama ile çalıştırma (önerilen)

Bu yöntem, teslim paketinde Windows x64 için self-contained olarak yayımlanmış uygulama bulunduğunda kullanılabilir.

1. Teslim ZIP dosyasını bilgisayarınıza indirin.
2. ZIP dosyasının tamamını bir klasöre çıkartın. Uygulamayı ZIP içinden doğrudan açmayın.
3. Çıkartılan teslim klasöründeki `Windows_Uygulamasi` klasörünü açın.
4. `CokluYapayZekaFikirKarsilastirma.exe` dosyasını çift tıklayarak başlatın.
5. Uygulamanın yanındaki DLL, JSON ve diğer bağımlılık dosyalarını silmeyin, taşımayın veya EXE dosyasından ayırmayın.
6. Açılan **API Ayarları** ekranından kullanacağınız servislerin anahtarlarını tanımlayın ve **Kaydet ve Devam Et** butonuna basın.

Self-contained paket gerekli .NET çalışma zamanı dosyalarını içerir. Uyumlu Windows x64 sisteminde Visual Studio veya ayrı bir .NET SDK kurulumu gerekmez. İlk açılışta kişisel API anahtarları girilmelidir. Uygulama yerel veritabanını kendisi oluşturur; ayrıca SQLite sunucusu kurulması gerekmez.

EXE çalışmazsa aşağıdaki kaynak koddan çalıştırma yöntemini kullanabilirsiniz.

### Yöntem 2 — Kaynak koddan çalıştırma

**Gereksinimler**

- Uyumlu Windows işletim sistemi
- [Visual Studio Community](https://visualstudio.microsoft.com/vs/community/) ve **.NET masaüstü geliştirme** iş yükü
- Projenin `net11.0-windows` hedefini destekleyen [.NET 11 SDK](https://dotnet.microsoft.com/download)
- NuGet paketlerini geri yüklemek ve API servislerini kullanmak için internet erişimi
- Kullanılacak servislere ait API anahtarları

**Adımlar**

1. Teslim paketindeki `Kaynak_Kodlar` klasörünü kullanın. Alternatif olarak GitHub deposunda **Code → Download ZIP** seçeneğiyle kaynak kodu indirin ve ZIP dosyasının tamamını çıkartın. Git kuruluysa şu komutla da indirebilirsiniz:

   ```bash
   git clone https://github.com/nepatiess/CokluYapayZekaFikirKarsilastirma.git
   ```

2. `CokluYapayZekaFikirKarsilastirma.slnx` çözüm dosyasını Visual Studio ile açın.
3. NuGet paketlerinin geri yüklenmesini bekleyin. Gerekirse Çözüm Gezgini'nde çözüme sağ tıklayarak **NuGet Paketlerini Geri Yükle** seçeneğini kullanın.
4. Windows Forms projesini başlangıç projesi olarak seçin.
5. **Derle → Çözümü Derle** seçeneğiyle projeyi derleyin.
6. **F5** veya **Ctrl+F5** ile uygulamayı başlatın.
7. API Ayarları ekranından kendi API anahtarlarınızı tanımlayın.

### Windows x64 çalıştırılabilir paketini oluşturma

Windows üzerinde uygun SDK yüklüyken, Visual Studio'da Developer PowerShell'i açın ve uygulamanın `.csproj` dosyasının bulunduğu klasörde şu komutu çalıştırın:

```powershell
dotnet publish .\CokluYapayZekaFikirKarsilastirma.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -p:PublishTrimmed=false -o ./publish
```

Oluşan `publish` klasöründeki EXE ve diğer dosyaları birlikte paketleyin. EXE dosyasını tek başına taşımayın. API anahtarlarını, yerel ayar dosyalarını veya kişisel sorgu geçmişini dağıtım paketine eklemeyin. Teslim etmeden önce paketi mümkünse farklı bir Windows x64 bilgisayarında veya temiz bir Windows kullanıcı hesabında deneyin.

## API anahtarı edinme ve tanımlama

1. Desteklenen API servisleri tablosundaki ilgili sayfayı açın.
2. Sağlayıcının sitesine kendi hesabınızla giriş yapın veya yeni hesap oluşturun.
3. API anahtarı yönetim bölümünden yeni bir anahtar oluşturun. Model erişimini, kotayı ve varsa ücret koşullarını kontrol edin.
4. Uygulamanın **API Ayarları** ekranında anahtarı ilgili alana yapıştırın.
5. Cloudflare Workers AI kullanıyorsanız API Token ile birlikte 32 karakterli onaltılık Account ID bilgisi de gerekir. **Test Et** butonuna basıldığında açılan pencereye Account ID bilgisini girin.
6. İlgili sağlayıcı için **Test Et** butonuna basarak bağlantı durumunu kontrol edin.
7. Kullanmak istediğiniz diğer servisleri de tanımlayın.
8. **Kaydet ve Devam Et** butonuna basın.

Bağlantı testinin başarılı olması, her modelin kullanım kotasının veya model erişiminin yeterli olduğunu garanti etmez. Hazır kişisel API anahtarları teslim paketine dahil edilmemiş olmalıdır. Anahtarlarınızı kimseyle paylaşmayın.

## Kullanım

1. Ana ekrandaki soru alanına sorunuzu yazın.
2. Kullanmak istediğiniz servisleri seçin ve **Modellere Sor** butonuna basın.
3. Modellerin cevaplarını ve yanıt sürelerini inceleyin.
4. En az iki başarılı cevap alındıktan sonra **Cevapları Karşılaştır** butonuna basın ve analiz işlemini onaylayın.
5. Uzlaşı, çelişki, özet ve görüş tablosunu inceleyin. İsterseniz sonucu TXT olarak dışa aktarın.
6. Analiz işlemini tekrar çalıştırmak için karşılaştırma ekranındaki **Yenile** butonunu kullanın.
7. **Sorgu Geçmişi** menüsünden kayıtlı sorgulara ve analiz özetlerine ulaşın. Kayıtları arayabilir, filtreleyebilir, inceleyebilir veya silebilirsiniz.
8. Yeni bir soru sormak için ana ekrandaki **Temizle** butonunu kullanın.

## Uygulama ekranları

| Form | Açıklama |
| --- | --- |
| AnaEkranForm | Soru girişi, servis seçimi, model cevapları ve yanıt sürelerinin görüntülenmesi |
| ApiAyarlariForm | API anahtarlarının girilmesi, maskelenmesi, test edilmesi ve kaydedilmesi |
| KarsilastirmaForm | Uzlaşı, çelişki, genel özet ve görüş tablosu; analizi yenileme ve dışa aktarma |
| GecmisForm | Sorgu geçmişini listeleme, arama, filtreleme ve silme |
| SorguDetayForm | Kayıtlı model cevaplarını ve analiz özetlerini inceleme, kopyalama ve dışa aktarma |
| YardimForm | Kullanım kılavuzu, API bağlantıları, sık sorulan sorular ve proje bilgileri |

## Proje yapısı

```text
CokluYapayZekaFikirKarsilastirma/
├── Models/
├── Services/
├── Program.cs
├── AnaEkranForm.cs
├── ApiAyarlariForm.cs
├── KarsilastirmaForm.cs
├── GecmisForm.cs
├── SorguDetayForm.cs
├── YardimForm.cs
├── Formlara ait .Designer.cs ve .resx dosyaları
├── CokluYapayZekaFikirKarsilastirma.csproj
├── CokluYapayZekaFikirKarsilastirma.slnx
└── README.md
```

- **Models:** API ayarları, model cevapları, sorgular ve karşılaştırma sonuçları için veri sınıfları.
- **Services:** API bağlantıları, bağlantı testleri, anahtar yönetimi, karşılaştırma ve veritabanı işlemleri.
- **Formlar:** Kullanıcı arayüzü ve olay tabanlı işlemler.
- **Program.cs:** Uygulamanın başlangıç noktası.

## Veri saklama ve güvenlik

API anahtarları kaynak kodda sabit olarak tutulmaz. Ayarlar, DPAPI (`DataProtectionScope.CurrentUser`) ile Windows kullanıcı hesabına bağlı olarak korunur ve `apisettings.dat` dosyasında saklanır.

Sorgular, model cevapları, uzlaşı, çelişki ve genel özet bilgileri yerel SQLite veritabanında saklanır. Veritabanı dosyasına aynı DPAPI koruması uygulanmaz.

Yerel dosyalar aşağıdaki klasörde oluşturulur:

```text
%LOCALAPPDATA%\CokluYapayZekaFikirKarsilastirma\
├── apisettings.dat
└── history.db
```

- Başka bir Windows kullanıcı hesabında API anahtarları yeniden tanımlanmalıdır.
- Sorular seçilen API sağlayıcılarına, karşılaştırma sırasında başarılı model cevapları da analiz yapan servise gönderilir.
- Hassas kişisel verileri veya gizli bilgileri yapay zekâ servislerine göndermeyin.
- API anahtarlarını, kişisel ayarları ve sorgu geçmişini GitHub'a veya teslim paketine eklemeyin.

## Sık karşılaşılan sorunlar

| Sorun | Çözüm |
| --- | --- |
| EXE açılmıyor | ZIP dosyasını tamamen çıkartın. EXE ve bağımlılık dosyalarının birlikte bulunduğunu, Windows ve işlemci mimarisinin uygun olduğunu kontrol edin. Gerekirse kaynak koddan çalıştırın. |
| NuGet paketleri eksik | İnternet bağlantısını kontrol edin ve NuGet paketlerini geri yükleyin. |
| Uygun .NET SDK bulunamadı | Projenin hedefini destekleyen .NET 11 SDK'yı ve Visual Studio .NET masaüstü geliştirme iş yükünü yükleyin. |
| HTTP 401 / 403 | API anahtarını ve hesabın erişim izinlerini kontrol edin. |
| HTTP 404 | Modelin ve API adresinin kullanılabilir olduğunu kontrol edin. |
| HTTP 429 | Kullanım kotasını ve istek sınırlarını kontrol edin. |
| HTTP 503 | API servisi geçici olarak kullanılamıyor olabilir. Bir süre bekleyip işlemi tekrar deneyin. Analiz ekranında Yenile kullanılabilir. |
| Karşılaştırma butonu aktif değil | En az iki başarılı model cevabı bulunduğundan ve sorunun değiştirilmediğinden emin olun. |
| Analiz sonucu eksik veya ham JSON olarak görünüyor | Model beklenen JSON biçimine uymamış olabilir. Yenile ile analizi tekrar deneyin. |
| API anahtarları başka bilgisayarda görünmüyor | Anahtarlar Windows kullanıcı hesabına bağlı olarak korunur. Yeni bilgisayarda yeniden tanımlayın. |

## Sınırlılıklar

- Yapay zekâ servisleri hatalı, eksik veya beklenmeyen biçimde cevap üretebilir. Modellerin aynı görüşte olması doğruluk kanıtı değildir.
- İnternet bağlantısına, API servislerinin erişilebilirliğine ve hesap kotalarına ihtiyaç duyulur.
- Karşılaştırma ve analizi yenileme işlemleri ek API kullanımı oluşturur.
- API sağlayıcıları model isimlerini, desteklenen uç noktaları veya erişim koşullarını zamanla değiştirebilir.
- Windows x64 yayın paketi diğer işlemci mimarileri veya işletim sistemleri için uygun olmayabilir.

## Geliştiriciler

**Düzce Üniversitesi – Mühendislik Fakültesi, Bilgisayar Mühendisliği Bölümü**

- **Ders:** BM442 Görsel Programlama
- **Ders sorumlusu:** Prof. Dr. Serdar Biroğul
- **Akademik yıl:** 2026-2027 Güz Dönemi
- **Proje türü:** Final projesi
- **Geliştiriciler:** Zeynep Koz ve Ömer Faruk Dilek
