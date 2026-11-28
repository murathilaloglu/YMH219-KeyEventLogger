# YMH219 - Key Event Logger (Eğitsel Keylogger)

Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında geliştirilmiş bir klavye olay izleme ve analiz masaüstü uygulamasıdır. Proje; form tabanlı olay yönetimi (`KeyDown`, `KeyUp`, `KeyPress`), nesne tabanlı veri modelleme, dosya akışları (`StreamWriter`/`File`) ve istatistiksel analiz yöntemlerini demonstrasyon amacıyla uygular.

---

## 🛡️ Kapsam ve Güvenlik Sınırı (Ethics & Security Notice)

> **ÖNEMLİ:** Bu uygulama gerçek/zararlı bir sistem keylogger'ı **kesinlikle değildir**.
> * Yalnızca uygulamanın kendi penceresi odaktayken (`ActiveForm`) tuş olaylarını yakalar.
> * Global keyboard hook (`SetWindowsHookEx`), arka planda/gizli çalışma, Windows başlangıcında otomatik açılma, parola yakalama veya ağ üzerinden veri gönderme mekanizmaları **içermez**.
> * Tamamen eğitim, hata ayıklama ve klavye etkileşim mekaniklerini anlamaya yönelik geliştirilmiştir.

---

## 👤 Öğrenci Bilgileri

* **Adı Soyadı:** Mustafa Murat Hilaloğlu
* **Öğrenci Numarası:** 240541025
* **Ders:** Nesne Tabanlı Programlama (YMH 219)

---

## 🛠️ Kullanılan Teknolojiler

* **Programlama Dili:** C# 12 / .NET 10.0 (Windows Forms)
* **Kullanıcı Arayüzü:** Windows Forms (`ListView`, `SplitContainer`, `StatusStrip`)
* **Dosya İşlemleri:** `System.IO` (`File`, `StreamWriter`, `SaveFileDialog`)
* **Veri Yapıları & LINQ:** Generic List, Dictionary, LINQ sıralama ve filtreleme

---

## 🌟 Uygulamanın Temel Özellikleri

1. **Gelişmiş Olay Yönetimi ve Çoklu Dinleme:**
   * `KeyDown`: Tuşun aşağı basılma anı ve `Shift`, `Ctrl`, `Alt` gibi değiştirici tuş kombinasyonlarını algılar.
   * `KeyPress`: Basılan tuşun karakter karşılığını (ASCII / Unicode) yakalar.
   * `KeyUp`: Tuşun serbest bırakılma anını yakalar.

2. **Nesne Tabanlı Mimari:**
   * `KeyLogEntry`: Her bir klavye olayının zaman damgası, olay tipi, tuş adı, tuş kodu ve değiştirici tuşlarını kapsülleyen model.
   * `KeyLoggerService`: Kayıt durumu (`IsRecording`), günlük listesi, frekans sözlüğü ve event mekanizmasını (`OnEntryLogged`, `OnRecordingStateChanged`) yöneten servis.
   * `LogExporter`: Toplanan verileri ve özet analizleri formatlı `.txt` raporuna dönüştüren servis.

3. **Görsel Durum Göstergesi:**
   * Kayıt açıkken yeşil `● KAYIT AKTİF` rozeti ve bilgi mesajı, durdurulduğunda kırmızı `■ DURDURULDU` rozeti görüntülenir.

4. **Canlı Tuş İstatistikleri (İsteğe Bağlı Özellik):**
   * Toplam olay ve toplam tuş basma sayaçları.
   * En sık kullanılan ilk 10 tuşun dinamik frekans listesi.

5. **Dışa Aktarma (Export to .txt):**
   * Kullanıcı istediği anda toplanan tüm kayıtları ve istatistik özetini UTF-8 formatında `.txt` dosyası olarak kaydedebilir.

---

## 📸 Ekran Görüntüleri

### 1. Canlı Klavye Olayı Kaydı (Active Logging)
![Aktif Kayıt Ekranı](screenshots/screenshot1_active_logging.png)

### 2. Durdurulmuş Kayıt, İstatistikler ve Dışa Aktarma
![Durdurulmuş Mod ve İstatistikler](screenshots/screenshot2_statistics_export.png)

---

## 🚀 Kurulum ve Çalıştırma Adımları

### Gereksinimler:
* Windows 10/11
* .NET SDK (8.0, 9.0 veya 10.0) ya da Visual Studio 2022+

### Terminalden Çalıştırma:
```bash
# Proje dizinine gidin
cd YMH219-KeyEventLogger

# Projeyi derleyin ve çalıştırın
dotnet run
```

### Visual Studio ile Çalıştırma:
1. `YMH219-KeyEventLogger.csproj` dosyasını Visual Studio ile açın.
2. `F5` tuşuna basarak projeyi başlatın.
3. **Başlat** butonuna tıklayın ve form üzerindeyken klavyenizden tuşlara basarak kayıt akışını gözlemleyin.

---

## 📝 Bilinen Sınırlamalar

* Güvenlik ilkeleri gereği form minimize edildiğinde veya odağını kaybettiğinde olay yakalanmaz.
* Windows işletim sistemine özgü bazı özel medya tuşları klavye sürücüsüne bağlı olarak genel kontrol kodu olarak görüntülenebilir.
