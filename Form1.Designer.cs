namespace YMH219NotepadApp;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    private MenuStrip menuStrip1 = null!;
    private ToolStripMenuItem mnuDosya = null!;
    private ToolStripMenuItem mnuYeniNot = null!;
    private ToolStripMenuItem mnuKaydet = null!;
    private ToolStripMenuItem mnuDisaAktar = null!;
    private ToolStripMenuItem mnuCikis = null!;
    private ToolStripMenuItem mnuDuzen = null!;
    private ToolStripMenuItem mnuSil = null!;
    private ToolStripMenuItem mnuHakkinda = null!;

    private SplitContainer splitContainer1 = null!;
    private TextBox txtAra = null!;
    private ComboBox cmbKategoriFiltre = null!;
    private ListBox lstNotlar = null!;
    private Label lblNotSayisi = null!;

    private Label lblBaslik = null!;
    private TextBox txtBaslik = null!;
    private Label lblKategori = null!;
    private ComboBox cmbKategori = null!;
    private ToolStrip toolStripBicim = null!;
    private ToolStripButton btnKalin = null!;
    private ToolStripButton btnItalik = null!;
    private ToolStripButton btnAltiCizili = null!;
    private RichTextBox rtbIcerik = null!;
    private Label lblTarihler = null!;

    private FlowLayoutPanel pnlButonlar = null!;
    private Button btnYeni = null!;
    private Button btnKaydet = null!;
    private Button btnSil = null!;
    private Button btnDisaAktar = null!;

    private StatusStrip statusStrip1 = null!;
    private ToolStripStatusLabel lblDurum = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        menuStrip1 = new MenuStrip();
        mnuDosya = new ToolStripMenuItem("Dosya");
        mnuYeniNot = new ToolStripMenuItem("Yeni Not", null, BtnYeni_Click) { ShortcutKeys = Keys.Control | Keys.N };
        mnuKaydet = new ToolStripMenuItem("Kaydet", null, BtnKaydet_Click) { ShortcutKeys = Keys.Control | Keys.S };
        mnuDisaAktar = new ToolStripMenuItem("Dışa Aktar (.txt)", null, BtnDisaAktar_Click) { ShortcutKeys = Keys.Control | Keys.E };
        mnuCikis = new ToolStripMenuItem("Çıkış", null, MnuCikis_Click);
        mnuDuzen = new ToolStripMenuItem("Düzen");
        mnuSil = new ToolStripMenuItem("Seçili Notu Sil", null, BtnSil_Click) { ShortcutKeys = Keys.Delete };
        mnuHakkinda = new ToolStripMenuItem("Hakkında", null, MnuHakkinda_Click);

        mnuDosya.DropDownItems.AddRange(new ToolStripItem[] { mnuYeniNot, mnuKaydet, mnuDisaAktar, new ToolStripSeparator(), mnuCikis });
        mnuDuzen.DropDownItems.Add(mnuSil);
        menuStrip1.Items.AddRange(new ToolStripItem[] { mnuDosya, mnuDuzen, mnuHakkinda });

        splitContainer1 = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 300,
            FixedPanel = FixedPanel.Panel1
        };

        // Sol Panel (Arama, Kategori Filtresi, Liste)
        var pnlSolUst = new Panel { Dock = DockStyle.Top, Height = 72, Padding = new Padding(8) };
        txtAra = new TextBox { Dock = DockStyle.Top, PlaceholderText = "Notlarda ara (başlık veya içerik)..." };
        txtAra.TextChanged += Filtre_Degisti;

        cmbKategoriFiltre = new ComboBox { Dock = DockStyle.Bottom, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbKategoriFiltre.Items.AddRange(new object[] { "Tümü", "Genel", "Ders", "İş", "Kişisel", "Fikir" });
        cmbKategoriFiltre.SelectedIndex = 0;
        cmbKategoriFiltre.SelectedIndexChanged += Filtre_Degisti;

        pnlSolUst.Controls.Add(txtAra);
        pnlSolUst.Controls.Add(cmbKategoriFiltre);

        lstNotlar = new ListBox
        {
            Dock = DockStyle.Fill,
            IntegralHeight = false,
            Font = new Font("Segoe UI", 9.5f),
            BorderStyle = BorderStyle.FixedSingle
        };
        lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;

        lblNotSayisi = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 24,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 0, 0),
            ForeColor = Color.DimGray,
            Text = "0 not"
        };

        splitContainer1.Panel1.Controls.Add(lstNotlar);
        splitContainer1.Panel1.Controls.Add(pnlSolUst);
        splitContainer1.Panel1.Controls.Add(lblNotSayisi);

        // Sağ Panel (Başlık, Kategori, Biçimlendirme, İçerik, Tarihler, Butonlar)
        var pnlSag = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };

        var pnlBaslikSatiri = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 60,
            ColumnCount = 2,
            RowCount = 2
        };
        pnlBaslikSatiri.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
        pnlBaslikSatiri.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

        lblBaslik = new Label { Text = "Not Başlığı", AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
        lblKategori = new Label { Text = "Kategori", AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
        txtBaslik = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10.5f) };
        cmbKategori = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbKategori.Items.AddRange(new object[] { "Genel", "Ders", "İş", "Kişisel", "Fikir" });
        cmbKategori.SelectedIndex = 0;

        pnlBaslikSatiri.Controls.Add(lblBaslik, 0, 0);
        pnlBaslikSatiri.Controls.Add(lblKategori, 1, 0);
        pnlBaslikSatiri.Controls.Add(txtBaslik, 0, 1);
        pnlBaslikSatiri.Controls.Add(cmbKategori, 1, 1);

        toolStripBicim = new ToolStrip { Dock = DockStyle.Top, GripStyle = ToolStripGripStyle.Hidden };
        btnKalin = new ToolStripButton("K") { Font = new Font("Segoe UI", 9f, FontStyle.Bold), ToolTipText = "Kalın" };
        btnItalik = new ToolStripButton("İ") { Font = new Font("Segoe UI", 9f, FontStyle.Italic), ToolTipText = "İtalik" };
        btnAltiCizili = new ToolStripButton("A") { Font = new Font("Segoe UI", 9f, FontStyle.Underline), ToolTipText = "Altı Çizili" };
        btnKalin.Click += BtnKalin_Click;
        btnItalik.Click += BtnItalik_Click;
        btnAltiCizili.Click += BtnAltiCizili_Click;
        toolStripBicim.Items.AddRange(new ToolStripItem[] { btnKalin, btnItalik, btnAltiCizili });

        rtbIcerik = new RichTextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5f),
            BorderStyle = BorderStyle.FixedSingle
        };

        lblTarihler = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 24,
            ForeColor = Color.DimGray,
            TextAlign = ContentAlignment.MiddleLeft,
            Text = "Oluşturma: -  |  Düzenleme: -"
        };

        pnlButonlar = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 44,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 6, 0, 0)
        };

        btnYeni = new Button { Text = "Yeni Not", Width = 100, Height = 32 };
        btnKaydet = new Button { Text = "Kaydet", Width = 100, Height = 32, BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnSil = new Button { Text = "Sil", Width = 90, Height = 32 };
        btnDisaAktar = new Button { Text = ".txt Dışa Aktar", Width = 120, Height = 32 };

        btnYeni.Click += BtnYeni_Click;
        btnKaydet.Click += BtnKaydet_Click;
        btnSil.Click += BtnSil_Click;
        btnDisaAktar.Click += BtnDisaAktar_Click;

        pnlButonlar.Controls.AddRange(new Control[] { btnYeni, btnKaydet, btnSil, btnDisaAktar });

        pnlSag.Controls.Add(rtbIcerik);
        pnlSag.Controls.Add(toolStripBicim);
        pnlSag.Controls.Add(pnlBaslikSatiri);
        pnlSag.Controls.Add(lblTarihler);
        pnlSag.Controls.Add(pnlButonlar);

        splitContainer1.Panel2.Controls.Add(pnlSag);

        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel("Hazır");
        statusStrip1.Items.Add(lblDurum);

        ClientSize = new Size(920, 580);
        MinimumSize = new Size(720, 460);
        MainMenuStrip = menuStrip1;
        Text = "YMH219 - Not Defteri Uygulaması";
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(splitContainer1);
        Controls.Add(menuStrip1);
        Controls.Add(statusStrip1);
    }
}
