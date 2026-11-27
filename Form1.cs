using YMH219NotepadApp.Models;
using YMH219NotepadApp.Services;

namespace YMH219NotepadApp;

public partial class Form1 : Form
{
    private readonly NotServisi _notServisi = new();
    private Not? _seciliNot;

    public Form1()
    {
        InitializeComponent();
        Load += Form1_Load;
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        var (basarili, mesaj) = _notServisi.Yukle();
        ListeyiGuncelle();
        DurumGuncelle(mesaj);

        if (!basarili)
        {
            MessageBox.Show(mesaj, "Yükleme Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ListeyiGuncelle()
    {
        string arama = txtAra.Text;
        string kategori = cmbKategoriFiltre.SelectedItem?.ToString() ?? "Tümü";
        var filtrelenmis = _notServisi.Ara(arama, kategori);

        lstNotlar.BeginUpdate();
        lstNotlar.DataSource = null;
        lstNotlar.DataSource = filtrelenmis;
        lstNotlar.EndUpdate();

        lblNotSayisi.Text = $"{filtrelenmis.Count} not listeleniyor (Toplam: {_notServisi.Notlar.Count})";
    }

    private void LstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstNotlar.SelectedItem is Not not)
        {
            _seciliNot = not;
            txtBaslik.Text = not.Baslik;
            rtbIcerik.Text = not.Icerik;
            cmbKategori.SelectedItem = cmbKategori.Items.Contains(not.Kategori) ? not.Kategori : "Genel";
            lblTarihler.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}  |  Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        }
    }

    private void BtnYeni_Click(object? sender, EventArgs e)
    {
        _seciliNot = null;
        lstNotlar.ClearSelected();
        txtBaslik.Clear();
        rtbIcerik.Clear();
        cmbKategori.SelectedIndex = 0;
        lblTarihler.Text = "Oluşturma: Yeni not  |  Düzenleme: -";
        txtBaslik.Focus();
        DurumGuncelle("Yeni not oluşturuluyor...");
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBaslik.Text) && string.IsNullOrWhiteSpace(rtbIcerik.Text))
        {
            MessageBox.Show("Lütfen en azından bir başlık veya içerik girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string kategori = cmbKategori.SelectedItem?.ToString() ?? "Genel";

        if (_seciliNot is null)
        {
            _seciliNot = _notServisi.Ekle(txtBaslik.Text, rtbIcerik.Text, kategori);
        }
        else
        {
            _notServisi.Guncelle(_seciliNot.Id, txtBaslik.Text, rtbIcerik.Text, kategori);
        }

        var (basarili, mesaj) = _notServisi.Kaydet();
        ListeyiGuncelle();
        lstNotlar.SelectedItem = _seciliNot;
        DurumGuncelle(mesaj);

        if (!basarili)
        {
            MessageBox.Show(mesaj, "Kaydetme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnSil_Click(object? sender, EventArgs e)
    {
        if (_seciliNot is null)
        {
            MessageBox.Show("Lütfen silmek için bir not seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var onay = MessageBox.Show(
            $"'{_seciliNot.Baslik}' başlıklı notu silmek istediğinize emin misiniz?",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes) return;

        _notServisi.Sil(_seciliNot.Id);
        var (basarili, mesaj) = _notServisi.Kaydet();
        BtnYeni_Click(sender, e);
        ListeyiGuncelle();
        DurumGuncelle(basarili ? "Not silindi ve değişiklikler kaydedildi." : mesaj);
    }

    private void BtnDisaAktar_Click(object? sender, EventArgs e)
    {
        if (_seciliNot is null)
        {
            MessageBox.Show("Lütfen dışa aktarmak için bir not seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = string.IsNullOrWhiteSpace(_seciliNot.Baslik) ? "not.txt" : $"{_seciliNot.Baslik}.txt"
        };

        if (sfd.ShowDialog() != DialogResult.OK) return;

        var (basarili, mesaj) = _notServisi.TxtDisaAktar(_seciliNot, sfd.FileName);
        DurumGuncelle(mesaj);

        MessageBox.Show(mesaj, basarili ? "Başarılı" : "Hata",
            MessageBoxButtons.OK,
            basarili ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }

    private void BicimDegistir(FontStyle stil)
    {
        Font mevcut = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
        FontStyle yeniStil = mevcut.Style.HasFlag(stil)
            ? mevcut.Style & ~stil
            : mevcut.Style | stil;

        rtbIcerik.SelectionFont = new Font(mevcut.FontFamily, mevcut.Size, yeniStil);
        rtbIcerik.Focus();
    }

    private void Filtre_Degisti(object? sender, EventArgs e) => ListeyiGuncelle();
    private void MnuCikis_Click(object? sender, EventArgs e) => Close();
    private void BtnKalin_Click(object? sender, EventArgs e) => BicimDegistir(FontStyle.Bold);
    private void BtnItalik_Click(object? sender, EventArgs e) => BicimDegistir(FontStyle.Italic);
    private void BtnAltiCizili_Click(object? sender, EventArgs e) => BicimDegistir(FontStyle.Underline);

    private void MnuHakkinda_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(
            "YMH 219 - Nesne Tabanlı Programlama\nNot Defteri Uygulaması (File I/O + JSON Serileştirme)",
            "Hakkında",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void DurumGuncelle(string mesaj)
    {
        lblDurum.Text = $"{mesaj} ({DateTime.Now:HH:mm:ss})";
    }
}
