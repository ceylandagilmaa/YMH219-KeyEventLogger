# YMH219 - Key Event Logger (Eğitsel Klavye Olay Günlüğü)

Bu proje, **Nesne Tabanlı Programlama (YMH 219)** dersi ek uygulama ödevi kapsamında C# ve .NET (Windows Forms) kullanılarak geliştirilmiş bir **Eğitsel Key Event Logger** masaüstü uygulamasıdır. Uygulama; klavye olaylarının (`KeyDown`, `KeyUp`, `KeyPress`) yakalanması, olayların zaman damgasıyla listelenmesi, tuş istatistiklerinin analizi ve logların `.txt` dosyasına aktarılması işlevlerini nesne yönelimli mimari prensiplerine uygun olarak yerine getirir.

---

## 🛡️ Kapsam ve Güvenlik Sınırı Uyarısı

> **ÖNEMLİ GÜVENLİK BİLGİSİ**: Bu proje, ödev föyünde belirtilen güvenlik ve etik sınırlarına %100 sadık kalınarak geliştirilmiştir. Bir casus/kötü amaçlı yazılım **değildir**. 
> - Yalnızca bu form penceresi aktif ve odaktayken (`In-Focus`) tuş olaylarını yakalar.
> - Sistem genelinde küresel kanca (Global Keyboard Hook), arka planda gizli çalışma, başlangıçta otomatik başlama, parola/kimlik bilgisi toplama veya ağ üzerinden veri aktarma kesinlikle **içermez**.

---

## 📸 Ekran Görüntüleri

| 1. Aktif Kayıt ve Canlı Olay Günlüğü | 2. Tuş İstatistikleri ve Arama Filtresi |
| :---: | :---: |
| ![Active Logging](screenshots/active_logging.png) | ![Statistics & Filter](screenshots/statistics_export.png) |

---

## 🛠️ Kullanılan Teknoloji ve NuGet Paketleri

- **Programlama Dili**: C# (.NET 10.0 / Windows Forms)
- **Arayüz Çerçevesi**: Windows Forms (`System.Windows.Forms`)
- **Dosya İşlemleri**: `System.IO` (`StreamWriter`, `FileStream`, UTF-8 Kodlama)
- **Veri Yapıları & LINQ**: `System.Collections.Generic`, `System.Linq`
- **Ek Paketler**: Harici üçüncü parti bağımlılık olmaksızın saf .NET BCL kütüphaneleri ile hafif ve güvenli yapı.

---

## 🚀 Uygulamanın Temel Özellikleri

- **Asgari Gereksinimler**:
  - Uygulama penceresi odaktayken basılan her tuşun adı, zamanı (`HH:mm:ss.fff`), olay türü (`KeyDown`/`KeyUp`/`KeyPress`), sanal tuş kodu ve değiştirici tuşlar (`Ctrl`, `Alt`, `Shift`) listelenir.
  - **Başlat** ve **Durdur** butonları ile dinleme durumu anlık kontrol edilir.
  - Formun sağ üst köşesinde belirgin durum göstergesi rozeti yer alır (`[● KAYIT AKTİF 🟢]` / `[● DURDURULDU 🔴]`).
  - **Temizle** butonu ile ekrandaki tüm kayıtlar ve istatistikler sıfırlanabilir.
  - **Dosyaya Kaydet (`.txt`)**: `SaveFileDialog` penceresi ile kullanıcı istediği konuma biçimlendirilmiş tam özet raporu kaydedebilir.

- **İsteğe Bağlı Geliştirmeler (Föy Kapsamında Eksiksiz Eklendi)**:
  - 📊 **Tuş Frekans Analizi & İstatistikleri**: Toplam basılan tuş sayısı, en sık kullanılan tuş ve ilk 5 tuşun basılma adetleri sağ panelde canlı güncellenir.
  - 🔍 **Canlı Arama & Filtreleme**: Olay günlüğünde tuş adı veya olay tipine göre anlık arama yapılabilir.
  - ⌨️ **Dahili Test Yazma Alanı**: Kullanıcının başka bir yere tıklamadan form içinde yazı yazıp olayları canlı gözlemleyebileceği test kutusu.

---

## 🏛️ Nesne Tabanlı Programlama (OOP) Mimarisi

- **Soyutlama (Abstraction)**: `ILoggerService` arayüzü ile arayüz katmanı ve iş mantığı (business logic) birbirinden ayrılmıştır.
- **Kapsülleme (Encapsulation)**: `KeyEventRecord` ve `KeyStatistics` sınıfları verileri `private` alanlarda saklayıp yalnızca kontrollü metot ve özelliklerle dışarı sunar.
- **Tek Sorumluluk Prensibi (SRP)**: Dosyaya yazma işlemleri `FileExportService`, istatistik hesaplama `KeyStatistics`, olay toplama `KeyLoggerManager` sınıflarına paylaştırılmıştır.
- **Olay Güdümlü Tasarım (Event-Driven / Observer)**: `OnKeyLogged` ve `OnRecordingStateChanged` C# event'leri ile asenkron arayüz güncellemeleri tetiklenir.

---

## ⚙️ Kurulum ve Çalıştırma Adımları

1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/ceylandagilmaa/YMH219-KeyEventLogger.git
   cd YMH219-KeyEventLogger
   ```
2. Projeyi derleyin:
   ```bash
   dotnet build
   ```
3. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```
*(Visual Studio kullananlar `YMH219-KeyEventLogger.sln` dosyasına çift tıklayıp `F5` tuşuna basabilir).*

---

## 📌 Bilinen Sınırlamalar / Geliştirme Notları

- Güvenlik ve ödev kuralları gereği, form simge durumuna küçültüldüğünde veya başka bir pencereye tıklandığında tuşlar dinlenmez (bilerek tasarlanmış güvenlik sınırıdır).
- Ekranda aşırı bellek tüketimini önlemek için canlı listede son 500 olay tutulur; ancak dışa aktarma (`.txt`) yapıldığında oturum boyunca basılan tüm olaylar eksiksiz dosyaya dökülür.

---

## 👤 Öğrenci Bilgileri

- **Adı Soyadı**: [Adınız Soyadınız]
- **Öğrenci Numarası**: [Öğrenci Numaranız]
- **Ders**: Nesne Tabanlı Programlama (YMH 219)
- **Dönem**: 2026 Güz
