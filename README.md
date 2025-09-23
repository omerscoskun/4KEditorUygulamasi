
# EditorDesk — Editör Başvuru Takip Uygulaması

Basit, hızlı ve yerel çalışan bir WinForms masaüstü uygulaması.

Editörler gelen başvuruları ekle / düzenle / sil, karar ver (Kabul / Revize / Red / Boş), ara & filtrele ve başvuruya ait dosyayı aç işlemlerini tek ekrandan yapar.

Veriler Excel dosyasında saklanır. 
## ✨ Özellikler

- Başvuru ekle / düzenle / sil

- Karar verme: Kabul / Revize / Red / Boş

- Arama (yazar, e-posta, başlık) & karar filtresi

- Dosya ekle & aç (PDF/DOC/DOCX/EPUB/…)

- Tarih ve not alanları, notlarda tooltip

- Renkli karar rozetleri (opsiyonel)

- Kayıtlar GUID ile benzersiz kimliklenir

- (İsteğe bağlı) CSV dışa aktarım

**Not:** Kalıcılık için Excel kullanıldığı için tek kullanıcı veya tek-yazıcı kullanım önerilir (bkz. “Çok Kullanıcı & Güvenlik”).


## 🧱 Mimarî

Katmanlı yapı (SOLID, test edilebilirlik):

```bash

EditorDesk.sln
│
├─ src/
│  ├─ EditorDesk.App            (WinForms UI)
│  ├─ EditorDesk.Application    (use-case/business)
│  ├─ EditorDesk.Domain         (saf modeller/enums/arayüzler)
│  └─ EditorDesk.Infrastructure (Excel & ayarlar)
│
└─ tests/
   └─ EditorDesk.Tests          (opsiyonel)

```

- Domain: Submission, Decision ve ISubmissionRepository

- Application: SubmissionService ve SubmissionDto

- Infrastructure: ClosedXmlSubmissionRepository (Excel/ClosedXML), LocalSettingsManager

- App: WinForms formlar + DI/Host başlatma

## 🔧 Gereksinimler

- Windows + Visual Studio 2022 (WinForms Designer için)

- .NET 8.0 (veya 6.0) – windows

- NuGet paketleri:

        ClosedXML

        Microsoft.Extensions.Hosting

        Microsoft.Extensions.DependencyInjection

.csproj içinde:

```xml
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
```
    
## 📦 Kurulum & Çalıştırma

**1.** Repoyu aç → EditorDesk.sln yükle.

**2.** Startup Project: EditorDesk.App

**3.** Build → Run (F5)

**Yayınlama (tek dosya .exe):**

```bash
  dotnet publish src/EditorDesk.App -c Release -r win-x64 ^
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:SelfContained=true -p:DebugType=None
```
**Çıktı:** src/EditorDesk.App/bin/Release/net8.0-windows/win-x64/publish/EditorDesk.App.exe


## ⚙️ Yapılandırma

- Varsayılan veri klasörü: Belgeler/EditorlukBasvurulari/

- Excel dosyası: basvurular.xlsx, Sayfa: Submissions.

- Yol ayarı settings.json içinde tutulur (uygulama kökünde). SettingsForm (varsa) veya koddan LocalSettingsManager.SetDataFolder(...).

Excel Şeması:

| Sıra | Kolon       | Tip           | Açıklama                      |
| ---: | ----------- | ------------- | ----------------------------- |
|    1 | Id          | string (GUID) | Benzersiz kimlik              |
|    2 | AuthorName  | string        | Yazar adı                     |
|    3 | AuthorEmail | string        | E-posta                       |
|    4 | Title       | string        | Eser başlığı                  |
|    5 | SubmittedAt | DateTime      | Başvuru zamanı                |
|    6 | Decision    | string (enum) | Accepted/Revise/Rejected/None |
|    7 | DecisionAt  | DateTime?     | Karar zamanı (None ise boş)   |
|    8 | Notes       | string        | Editör notu                   |
|    9 | FilePath    | string        | Yerel dosya yolu              |

## 🖱️ Kullanım

### LoginForm

- LoginForm.cs içerisinde default olarak username = "YOUR USERNAME", password = "YOURPASSWORD" gelir. Bunları dilediğiniz gibi değiştirebilirsiniz.

- Gerekli bilgilerin doldurulmasının ardından uygulama açılır.

### MainForm

- Yeni → ApplicationForm açılır (ekle)

- Düzenle (çift tık veya buton) → mevcut kaydı düzenle

- Sil → satırı kaldır

- Karar Ver → DecisionDialog (veya ApplicationForm içi karar alanı)

- Ara → yazar/e-posta/başlık içerir’e göre filtreler

- Karar filtresi → Hepsi / Kabul / Revize / Red / Boş

- UI Türkçe ↔ Enum İngilizce eşleşmesi:

        Kabul → Accepted, Revize → Revise, Red → Rejected, Boş → None

### ApplicationForm

- Zorunlu alanlar: Yazar Adı, Eser Adı + E-mail ya da Telefon Numarası girilmesi zorunludur.

**Not:** E-mail doğru formatta girilmezse hata verir. Aynı şekilde telefon numarası da Türkiye'ye ait bir numara değilse hata verir.  

- Dosya seç: ... → Aç butonu dosya varsa aktif

- Kaydet: yeni kayıt veya güncelleme

- İptal: kapat


## 🧪 Test Kontrol Listesi

İlk çalıştırmada basvurular.xlsx oluşuyor mu?

Ekle → Düzenle → Sil akışı sonrası Excel’de satırlar doğru mu?

Karar verince Decision & DecisionAt doğru yazılıyor mu?

Arama & filtre kombinasyonları doğru mu?

Dosya Aç sadece mevcut dosyada aktif mi?

Excel açıkken kaydet → kullanıcıya “dosya açık” uyarısı çıkıyor mu?


## 🛡️ Çok Kullanıcı & Güvenlik

Uygulama Excel kullandığı için eşzamanlı çok-yazıcı senaryolarda dosya kilit/çatışma sorunları yaşanır. Önerilen yol:

- Tek-yazıcı modeli (tek kişi yazsın, diğerleri okusun)

- Uzak erişim için:

    Bulut + E2E şifreleme: OneDrive/Dropbox + Cryptomator kasası
    (güvenli paylaşım, ama gerçek zamanlı ortak yazım yok)

    veya P2P senkron: Syncthing + tek-yazıcı kuralı

- Tam eşzamanlı çok kullanıcılı yazım gerekiyorsa:
    SQLite/PostgreSQL + küçük bir Web API’ye geçiş önerilir.


## 🧰 Sorun Giderme

**1. Grid boş görünüyor**

- dgvSubmissions.AutoGenerateColumns=false ise kolonların DataPropertyName değerleri SubmissionDto ile aynı olmalı.

- Hızlı test için geçici olarak AutoGenerateColumns=true yap.

**2. Designer açılmıyor (CS0518 / System.Void)**

- *Designer.cs dosyaları yalnızca UI kurulum kodu içermeli.

- Event bağlarını ApplicationForm.cs ctor’unda, InitializeComponent() sonrası yap.

- bin/, obj/, .vs/ klasörlerini sil → Clean → Rebuild.

- Proje yolunda Türkçe/özel karakter varsa ASCII bir dizine taşıyıp deneyin.

- .csproj: <UseWindowsForms>true</UseWindowsForms>, hedef net8.0-windows.

- VS 2022 güncel olsun.

**3. Application.Run çakışması**

- using System.Windows.Forms; ekle, EditorDesk.Application namespace’iyle karışmasın.

**4. Aç butonu hep pasif**

- txtFilePath.TextChanged → RefreshOpenFileButton() bağlı mı?

- RefreshOpenFileButton() içinde:

```chsarp
var p = Environment.ExpandEnvironmentVariables(txtFilePath.Text?.Trim().Trim('"') ?? "");
btnOpenFile.Enabled = !string.IsNullOrWhiteSpace(p) && File.Exists(p);
```

**5. Excel kilitli**

- Dosya açıkken SaveAs hata verir; kullanıcıyı uyar:

```chsarp
try { wb.SaveAs(settings.ExcelPath); }
catch (IOException ex) when ((ex.HResult & 0xFFFF) == 0x20)
{ MessageBox.Show("Excel dosyası açık. Lütfen kapatıp tekrar deneyin."); }
```


## 🗺️ Yol Haritası (öneriler)

- CSV/Excel dışa aktarım butonu (filtreli listeyi dışa aktar)

- Yedekleme (.zip): basvurular_YYYYMMDD_HHMM.zip

- Raporlama: karar dağılımı / zaman serisi grafik (WinForms Chart)

- SQLite deposu (aynı arayüzle, Excel yerine)

- Web API + çok kullanıcılı erişim

- Şema sürümü: Excel’e SchemaVersion meta ekle, otomatik yükseltme

## License

[MIT License](https://choosealicense.com/licenses/mit/)

Copyright (c) [2025] [Ömer Sait Coşkun]

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
