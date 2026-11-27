# YMH219 - Not Defteri Uygulaması (YMH219-NotepadApp)

**Ders:** Nesne Tabanlı Programlama (YMH 219)  
**Konu:** Dosya İşlemleri (File I/O) ve Serileştirme (JSON Serialization)

## Proje Amacı ve Kısa Açıklama
Bu proje, kullanıcıların başlık, kategori ve içerikten oluşan notlar oluşturabildiği, düzenleyebildiği, silebildiği ve arama/filtreleme yapabildiği bir **C# / .NET Windows Forms** masaüstü not defteri uygulamasıdır. Notlar `System.Text.Json` kullanılarak `notlar.json` dosyasına serileştirilir ve uygulama her açıldığında otomatik olarak geri yüklenir.

## Kullanılan Teknolojiler
- **Dil:** C#
- **Çatı (Framework):** .NET 11.0 (Windows Forms)
- **Serileştirme:** `System.Text.Json`
- **Dosya İşlemleri:** `System.IO` (`File`, `StreamReader`, `StreamWriter`)
- **IDE:** Visual Studio / .NET CLI

*(Harici NuGet paketi gerekmemektedir; tüm kütüphaneler .NET SDK ile birlikte gelir.)*

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/<kullanici-adi>/YMH219-NotepadApp.git
   cd YMH219-NotepadApp
   ```
2. Projeyi Visual Studio ile `YMH219NotepadApp.csproj` dosyasından açın veya terminal üzerinden çalıştırın:
   ```bash
   dotnet build
   dotnet run
   ```

## Uygulamanın Temel Özellikleri
- **Not Ekleme, Düzenleme ve Silme:** Başlık, kategori ve zengin metin içeriği ile not yönetimi.
- **Otomatik JSON Kalıcılığı:** Notlar her kaydetme ve silme işleminde `notlar.json` dosyasına kaydedilir, uygulama açılışında otomatik yüklenir.
- **Düz Metin (.txt) Dışa Aktarma:** Seçili notu `.txt` formatında dışa aktarma.
- **Arama ve Kategori Filtreleme:** Başlık/içerik üzerinden anlık arama ve kategoriye göre filtreleme.
- **Basit Metin Biçimlendirme:** `RichTextBox` üzerinden Kalın, İtalik ve Altı Çizili biçimlendirme.
- **Tarih Takibi:** Her notun oluşturma ve son düzenleme tarihi otomatik tutulur.
- **Hata Yönetimi:** Eksik veya bozuk JSON dosyası durumlarında kullanıcıya anlaşılır uyarılar gösterilir.

## Ekran Görüntüleri
> Not: Uygulamayı çalıştırdıktan sonra ekran görüntülerini `screenshots/ekran1.png` ve `screenshots/ekran2.png` olarak ekleyebilirsiniz.

![Ana Ekran](screenshots/ekran1.png)
![Not Düzenleme ve Filtreleme](screenshots/ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Biçimlendirilmiş metinler (Kalın/İtalik/Altı Çizili) JSON içinde düz metin (`Text`) olarak saklanır; RTF formatı bir sonraki sürümde eklenebilir.
- `notlar.json` dosyası uygulamanın çalıştığı dizinde oluşturulur.

## Öğrenci Bilgileri
- **Ad Soyad:** [Adınız Soyadınız]
- **Öğrenci Numarası:** [Öğrenci Numaranız]
