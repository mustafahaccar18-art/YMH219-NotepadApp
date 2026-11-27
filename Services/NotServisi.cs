using System.Text;
using System.Text.Json;
using YMH219NotepadApp.Models;

namespace YMH219NotepadApp.Services;

/// <summary>
/// Notların koleksiyon yönetimini, JSON serileştirmesini ve .txt dışa aktarımını sağlar.
/// </summary>
public class NotServisi
{
    private readonly string _dosyaYolu;
    private static readonly JsonSerializerOptions _jsonSecenekleri = new()
    {
        WriteIndented = true
    };

    public List<Not> Notlar { get; private set; } = new();

    public NotServisi(string? dosyaYolu = null)
    {
        _dosyaYolu = dosyaYolu ?? Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "notlar.json");
    }

    /// <summary>
    /// JSON dosyasından notları yükler. Dosya yoksa boş liste ile başlar.
    /// Bozuk dosya durumunda hata mesajı döndürür.
    /// </summary>
    public (bool Basarili, string Mesaj) Yukle()
    {
        try
        {
            if (!File.Exists(_dosyaYolu))
            {
                Notlar = new List<Not>();
                return (true, "Kayıtlı not dosyası bulunamadı, yeni liste oluşturuldu.");
            }

            using var reader = new StreamReader(_dosyaYolu, Encoding.UTF8);
            string json = reader.ReadToEnd();

            if (string.IsNullOrWhiteSpace(json))
            {
                Notlar = new List<Not>();
                return (true, "Not dosyası boş, yeni liste oluşturuldu.");
            }

            var yuklenen = JsonSerializer.Deserialize<List<Not>>(json, _jsonSecenekleri);
            Notlar = yuklenen ?? new List<Not>();
            return (true, $"{Notlar.Count} adet not başarıyla yüklendi.");
        }
        catch (JsonException ex)
        {
            Notlar = new List<Not>();
            return (false, $"Not dosyası bozuk olduğu için okunamadı: {ex.Message}");
        }
        catch (IOException ex)
        {
            Notlar = new List<Not>();
            return (false, $"Dosya okuma hatası: {ex.Message}");
        }
        catch (Exception ex)
        {
            Notlar = new List<Not>();
            return (false, $"Beklenmeyen bir hata oluştu: {ex.Message}");
        }
    }

    /// <summary>
    /// Tüm notları JSON formatında dosyaya serileştirir.
    /// </summary>
    public (bool Basarili, string Mesaj) Kaydet()
    {
        try
        {
            string? dizin = Path.GetDirectoryName(_dosyaYolu);
            if (!string.IsNullOrEmpty(dizin) && !Directory.Exists(dizin))
            {
                Directory.CreateDirectory(dizin);
            }

            string json = JsonSerializer.Serialize(Notlar, _jsonSecenekleri);
            using var writer = new StreamWriter(_dosyaYolu, false, Encoding.UTF8);
            writer.Write(json);

            return (true, "Notlar başarıyla kaydedildi.");
        }
        catch (IOException ex)
        {
            return (false, $"Dosya yazma hatası: {ex.Message}");
        }
        catch (Exception ex)
        {
            return (false, $"Kaydetme sırasında hata oluştu: {ex.Message}");
        }
    }

    public Not Ekle(string baslik, string icerik, string kategori)
    {
        var yeniNot = new Not
        {
            Baslik = baslik.Trim(),
            Icerik = icerik,
            Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori.Trim(),
            OlusturmaTarihi = DateTime.Now,
            DuzenlemeTarihi = DateTime.Now
        };
        Notlar.Insert(0, yeniNot);
        return yeniNot;
    }

    public bool Guncelle(Guid id, string baslik, string icerik, string kategori)
    {
        var mevcut = Notlar.FirstOrDefault(n => n.Id == id);
        if (mevcut is null) return false;

        mevcut.Baslik = baslik.Trim();
        mevcut.Icerik = icerik;
        mevcut.Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori.Trim();
        mevcut.DuzenlemeTarihi = DateTime.Now;
        return true;
    }

    public bool Sil(Guid id)
    {
        var mevcut = Notlar.FirstOrDefault(n => n.Id == id);
        if (mevcut is null) return false;

        Notlar.Remove(mevcut);
        return true;
    }

    public List<Not> Ara(string aramaMetni, string kategori)
    {
        IEnumerable<Not> sorgu = Notlar;

        if (!string.IsNullOrWhiteSpace(kategori) && kategori != "Tümü")
        {
            sorgu = sorgu.Where(n => n.Kategori.Equals(kategori, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
            string aranan = aramaMetni.Trim();
            sorgu = sorgu.Where(n =>
                n.Baslik.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                n.Icerik.Contains(aranan, StringComparison.OrdinalIgnoreCase));
        }

        return sorgu.ToList();
    }

    /// <summary>
    /// Seçili notu düz metin (.txt) dosyası olarak dışa aktarır.
    /// </summary>
    public (bool Basarili, string Mesaj) TxtDisaAktar(Not not, string hedefYol)
    {
        try
        {
            using var writer = new StreamWriter(hedefYol, false, Encoding.UTF8);
            writer.WriteLine($"Başlık: {not.Baslik}");
            writer.WriteLine($"Kategori: {not.Kategori}");
            writer.WriteLine($"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}");
            writer.WriteLine($"Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}");
            writer.WriteLine(new string('-', 40));
            writer.Write(not.Icerik);

            return (true, $"Not '{Path.GetFileName(hedefYol)}' olarak dışa aktarıldı.");
        }
        catch (Exception ex)
        {
            return (false, $"Dışa aktarma hatası: {ex.Message}");
        }
    }
}
