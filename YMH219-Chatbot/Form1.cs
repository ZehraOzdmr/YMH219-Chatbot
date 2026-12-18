namespace YMH219_Chatbot;

public partial class Form1 : Form
{
    private readonly ChatServisi _servis = new();
    private Font _kalinYazi = null!;

    private RichTextBox _sohbetKutu = null!;
    private TextBox _girisKutu = null!;
    private Button _gonderDugme = null!;
    private Button _temizleDugme = null!;
    private StatusStrip _durumCubugu = null!;
    private ToolStripStatusLabel _durumEtiket = null!;
    private ToolStripProgressBar _ilerleme = null!;

    public Form1()
    {
        InitializeComponent();
        BuildUi();
    }

    private void BuildUi()
    {
        Text = $"Sohbet Botu – {_servis.Model} (Ollama)";
        Font = new Font("Segoe UI", 11F);
        ClientSize = new Size(900, 650);
        MinimumSize = new Size(600, 450);
        StartPosition = FormStartPosition.CenterScreen;

        _kalinYazi = new Font(Font, FontStyle.Bold);

        // --- Sohbet alanı ---
        _sohbetKutu = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BackColor = SystemColors.Window,
            BorderStyle = BorderStyle.FixedSingle
        };

        // --- Mesaj yazma satırı ---
        _girisKutu = new TextBox
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right
        };

        _gonderDugme = new Button
        {
            Text = "Gönder",
            AutoSize = true,
            MinimumSize = new Size(120, 40),
            Anchor = AnchorStyles.None,
            Margin = new Padding(6, 3, 3, 3)
        };

        _temizleDugme = new Button
        {
            Text = "Geçmişi Temizle",
            AutoSize = true,
            MinimumSize = new Size(120, 40),
            Anchor = AnchorStyles.None,
            Margin = new Padding(3)
        };

        var alt = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 3,
            RowCount = 1
        };
        alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        alt.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        alt.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        alt.Controls.Add(_girisKutu, 0, 0);
        alt.Controls.Add(_gonderDugme, 1, 0);
        alt.Controls.Add(_temizleDugme, 2, 0);

        // --- Ana yerleşim ---
        var kok = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 1,
            RowCount = 2
        };
        kok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        kok.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        kok.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kok.Controls.Add(_sohbetKutu, 0, 0);
        kok.Controls.Add(alt, 0, 1);

        // --- Durum çubuğu ---
        _durumEtiket = new ToolStripStatusLabel("Hazır")
        {
            Spring = true,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _ilerleme = new ToolStripProgressBar
        {
            Style = ProgressBarStyle.Marquee,
            MarqueeAnimationSpeed = 30,
            Width = 140,
            Visible = false
        };
        _durumCubugu = new StatusStrip { Dock = DockStyle.Bottom };
        _durumCubugu.Items.Add(_durumEtiket);
        _durumCubugu.Items.Add(_ilerleme);

        Controls.Add(kok);
        Controls.Add(_durumCubugu);

        // --- Olaylar ---
        AcceptButton = _gonderDugme;   // Enter tuşu da gönderir
        _gonderDugme.Click += GonderDugme_Click;
        _temizleDugme.Click += TemizleDugme_Click;
        Shown += (_, _) =>
        {
            SohbeteEkle("Bot", "Merhaba! Ben senin için geliştirilmiş bir asistanım. Nasıl yardımcı olabilirim", Color.DarkGreen);
            _girisKutu.Focus();
        };
        FormClosed += (_, _) =>
        {
            _servis.Dispose();
            _kalinYazi.Dispose();
        };
    }

    private async void GonderDugme_Click(object? sender, EventArgs e)
    {
        string metin = _girisKutu.Text.Trim();
        if (metin.Length == 0)
        {
            DurumGoster("Lütfen bir mesaj yazın.", hata: true);
            return;
        }

        _girisKutu.Clear();
        SohbeteEkle("Sen", metin, Color.RoyalBlue);
        MesgulModu(true);
        DurumGoster("Bot yazıyor...");

        try
        {
            // await: bot cevap hazırlarken pencere donmaz
            string yanit = await _servis.GonderAsync(metin);
            SohbeteEkle("Bot", yanit, Color.DarkGreen);
            DurumGoster("Hazır");
        }
        catch (ChatHatasi ex)
        {
            SohbeteEkle("Sistem", ex.Message, Color.Firebrick);
            DurumGoster(ex.Message, hata: true);
            _girisKutu.Text = metin;   // tekrar denemek için mesaj geri gelsin
        }
        catch (Exception ex)
        {
            string mesaj = "Beklenmeyen bir hata oluştu: " + ex.Message;
            SohbeteEkle("Sistem", mesaj, Color.Firebrick);
            DurumGoster(mesaj, hata: true);
            _girisKutu.Text = metin;
        }
        finally
        {
            MesgulModu(false);
            _girisKutu.Focus();
        }
    }

    private void TemizleDugme_Click(object? sender, EventArgs e)
    {
        _servis.GecmisiTemizle();
        _sohbetKutu.Clear();
        SohbeteEkle("Sistem", "Konuşma geçmişi temizlendi. Yeni bir sohbet başlayabilirsin.", Color.Gray);
        DurumGoster("Konuşma geçmişi temizlendi.");
        _girisKutu.Focus();
    }

    private void SohbeteEkle(string kim, string metin, Color renk)
    {
        _sohbetKutu.SelectionStart = _sohbetKutu.TextLength;
        _sohbetKutu.SelectionLength = 0;

        _sohbetKutu.SelectionFont = _kalinYazi;
        _sohbetKutu.SelectionColor = renk;
        _sohbetKutu.AppendText(kim + ": ");

        _sohbetKutu.SelectionFont = _sohbetKutu.Font;
        _sohbetKutu.SelectionColor = _sohbetKutu.ForeColor;
        _sohbetKutu.AppendText(metin + Environment.NewLine + Environment.NewLine);

        _sohbetKutu.SelectionStart = _sohbetKutu.TextLength;
        _sohbetKutu.ScrollToCaret();
    }

    private void MesgulModu(bool mesgul)
    {
        _gonderDugme.Enabled = !mesgul;
        _temizleDugme.Enabled = !mesgul;
        _girisKutu.ReadOnly = mesgul;
        _ilerleme.Visible = mesgul;
        _gonderDugme.Text = mesgul ? "Bekleniyor..." : "Gönder";
    }

    private void DurumGoster(string mesaj, bool hata = false)
    {
        _durumEtiket.Text = mesaj;
        _durumEtiket.ForeColor = hata ? Color.Firebrick : SystemColors.ControlText;
    }
}