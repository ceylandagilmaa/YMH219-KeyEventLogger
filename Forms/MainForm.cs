using System.Drawing;
using KeyEventLogger.Models;
using KeyEventLogger.Services;

namespace KeyEventLogger.Forms;

/// <summary>
/// Key Event Logger ana penceresi (Windows Forms).
/// Yalnızca pencere aktifken (in-focus) klavye olaylarını yakalar (Güvenlik sınırına tam uyumlu).
/// </summary>
public class MainForm : Form
{
    private readonly ILoggerService _loggerService;
    private readonly FileExportService _exportService;

    // Arayüz Bileşenleri
    private Panel _headerPanel = null!;
    private Label _lblTitle = null!;
    private Label _lblStatusBadge = null!;
    private Label _lblSecurityNotice = null!;

    private Button _btnStart = null!;
    private Button _btnStop = null!;
    private Button _btnClear = null!;
    private Button _btnExport = null!;

    private ListView _lvEvents = null!;
    private TextBox _txtFilter = null!;
    private Label _lblFilter = null!;

    private GroupBox _gbStats = null!;
    private Label _lblTotalEvents = null!;
    private Label _lblTotalKeys = null!;
    private Label _lblTopKey = null!;
    private ListBox _lbTopKeys = null!;

    private GroupBox _gbTypingArea = null!;
    private TextBox _txtTypingTest = null!;

    public MainForm()
    {
        _loggerService = new KeyLoggerManager();
        _exportService = new FileExportService();

        InitializeComponent();
        SetupEvents();
        UpdateStatusUI(false);
    }

    private void InitializeComponent()
    {
        Text = "YMH219 - Key Event Logger (Eğitsel Klavye Olayı Yakalayıcı)";
        ClientSize = new Size(880, 620);
        MinimumSize = new Size(840, 580);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        KeyPreview = true; // Yalnızca bu form açıkken tuş olaylarını yakala!

        // 1. ÜST BAŞLIK VE DURUM PANELİ
        _headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 80,
            BackColor = Color.FromArgb(33, 43, 54),
            Padding = new Padding(15, 10, 15, 10)
        };

        _lblTitle = new Label
        {
            Text = "KEY EVENT LOGGER — Klavye Olayı ve Zaman Günlüğü",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(15, 12)
        };

        _lblSecurityNotice = new Label
        {
            Text = "🛡️ Güvenlik Sınırı: Olaylar yalnızca bu uygulama penceresi odaktayken yakalanır (Global Hook içermez).",
            ForeColor = Color.FromArgb(176, 190, 197),
            Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
            AutoSize = true,
            Location = new Point(16, 44)
        };

        _lblStatusBadge = new Label
        {
            Text = "● DURDURULDU",
            ForeColor = Color.White,
            BackColor = Color.FromArgb(211, 47, 47),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(160, 36),
            Location = new Point(ClientSize.Width - 185, 20),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        _headerPanel.Controls.Add(_lblTitle);
        _headerPanel.Controls.Add(_lblSecurityNotice);
        _headerPanel.Controls.Add(_lblStatusBadge);
        Controls.Add(_headerPanel);

        // 2. BUTONLAR ÇUBUĞU
        Panel actionPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 55,
            BackColor = Color.FromArgb(238, 242, 246),
            Padding = new Padding(15, 8, 15, 8)
        };

        _btnStart = CreateStyledButton("▶  Kaydı Başlat", Color.FromArgb(46, 125, 50), 15, 8);
        _btnStop = CreateStyledButton("⏹  Durdur", Color.FromArgb(198, 40, 40), 160, 8);
        _btnClear = CreateStyledButton("🗑  Listeyi Temizle", Color.FromArgb(69, 90, 100), 290, 8);
        _btnExport = CreateStyledButton("💾  .txt Olarak Kaydet", Color.FromArgb(21, 101, 192), 435, 8, 175);

        actionPanel.Controls.Add(_btnStart);
        actionPanel.Controls.Add(_btnStop);
        actionPanel.Controls.Add(_btnClear);
        actionPanel.Controls.Add(_btnExport);
        Controls.Add(actionPanel);

        // 3. SAĞ PANEL: İSTATİSTİKLER & TEST YAZMA ALANI
        Panel rightPanel = new Panel
        {
            Dock = DockStyle.Right,
            Width = 270,
            Padding = new Padding(10, 10, 15, 10),
            BackColor = Color.FromArgb(245, 247, 250)
        };

        // İstatistik Kutusu
        _gbStats = new GroupBox
        {
            Text = "📊 Tuş İstatistikleri (Bonus)",
            Dock = DockStyle.Top,
            Height = 290,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        _lblTotalEvents = new Label { Text = "Toplam Olay: 0", Location = new Point(15, 28), AutoSize = true, Font = new Font("Segoe UI", 9f) };
        _lblTotalKeys = new Label { Text = "Tuş Basımı: 0", Location = new Point(15, 55), AutoSize = true, Font = new Font("Segoe UI", 9f) };
        _lblTopKey = new Label { Text = "En Sık Tuş: -", Location = new Point(15, 82), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(21, 101, 192) };

        Label lblTopHeader = new Label { Text = "En Çok Basılan İlk 5 Tuş:", Location = new Point(15, 115), AutoSize = true, Font = new Font("Segoe UI", 8.5f, FontStyle.Italic) };
        _lbTopKeys = new ListBox
        {
            Location = new Point(15, 140),
            Size = new Size(220, 130),
            Font = new Font("Consolas", 9f),
            IntegralHeight = false
        };

        _gbStats.Controls.Add(_lblTotalEvents);
        _gbStats.Controls.Add(_lblTotalKeys);
        _gbStats.Controls.Add(_lblTopKey);
        _gbStats.Controls.Add(lblTopHeader);
        _gbStats.Controls.Add(_lbTopKeys);
        rightPanel.Controls.Add(_gbStats);

        // Test Yazma Alanı
        _gbTypingArea = new GroupBox
        {
            Text = "⌨️ Tuş Test Alanı (Buraya Yazın)",
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        _txtTypingTest = new TextBox
        {
            Multiline = true,
            Dock = DockStyle.Fill,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 10f),
            PlaceholderText = "Buraya tıklayıp klavyenizden rastgele bir şeyler yazabilirsiniz. Olaylar sol tarafta anlık akacaktır..."
        };
        _gbTypingArea.Controls.Add(_txtTypingTest);
        rightPanel.Controls.Add(_gbTypingArea);
        Controls.Add(rightPanel);

        // 4. SOL / ORTA PANEL: OLAY GÜNLÜĞÜ VE ARAMA
        Panel centerPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(15, 10, 5, 10)
        };

        Panel filterPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 35
        };
        _lblFilter = new Label
        {
            Text = "🔍 Kayıt Filtrele:",
            AutoSize = true,
            Location = new Point(0, 6),
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        _txtFilter = new TextBox
        {
            Location = new Point(110, 3),
            Width = 260,
            PlaceholderText = "Tuş adı ara (örn: Space, Enter, A)..."
        };
        filterPanel.Controls.Add(_lblFilter);
        filterPanel.Controls.Add(_txtFilter);
        centerPanel.Controls.Add(filterPanel);

        _lvEvents = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            Font = new Font("Segoe UI", 9f)
        };

        _lvEvents.Columns.Add("Saat", 110);
        _lvEvents.Columns.Add("Olay Türü", 90);
        _lvEvents.Columns.Add("Tuş Adı", 120);
        _lvEvents.Columns.Add("Kod", 60);
        _lvEvents.Columns.Add("Değiştirici", 95);
        _lvEvents.Columns.Add("Karakter", 75);

        centerPanel.Controls.Add(_lvEvents);
        Controls.Add(centerPanel);
    }

    private Button CreateStyledButton(string text, Color bg, int x, int y, int width = 135)
    {
        return new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, 36),
            BackColor = bg,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
    }

    private void SetupEvents()
    {
        // Buton tıklamaları
        _btnStart.Click += (s, e) => _loggerService.StartRecording();
        _btnStop.Click += (s, e) => _loggerService.StopRecording();
        _btnClear.Click += (s, e) => ClearLogs();
        _btnExport.Click += (s, e) => ExportLogs();

        // Filtreleme kutusu
        _txtFilter.TextChanged += (s, e) => RefreshListView();

        // Servis olayları
        _loggerService.OnRecordingStateChanged += UpdateStatusUI;
        _loggerService.OnKeyLogged += Record =>
        {
            // Olay arayüze eklenir
            AddRecordToListView(Record);
            UpdateStatisticsUI();
        };

        // Form Klavye Olayları (Form aktifken çalışır)
        KeyDown += MainForm_KeyDown;
        KeyUp += MainForm_KeyUp;
        KeyPress += MainForm_KeyPress;

        // Test kutusundaki tuşların Form olaylarına da geçmesi için
        _txtTypingTest.KeyDown += MainForm_KeyDown;
        _txtTypingTest.KeyUp += MainForm_KeyUp;
        _txtTypingTest.KeyPress += MainForm_KeyPress;
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (!_loggerService.IsRecording) return;

        var record = new KeyEventRecord(
            KeyEventType.KeyDown,
            e.KeyCode.ToString(),
            (int)e.KeyCode,
            e.Control,
            e.Shift,
            e.Alt
        );
        _loggerService.LogEvent(record);
    }

    private void MainForm_KeyUp(object? sender, KeyEventArgs e)
    {
        if (!_loggerService.IsRecording) return;

        var record = new KeyEventRecord(
            KeyEventType.KeyUp,
            e.KeyCode.ToString(),
            (int)e.KeyCode,
            e.Control,
            e.Shift,
            e.Alt
        );
        _loggerService.LogEvent(record);
    }

    private void MainForm_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!_loggerService.IsRecording) return;

        // Yalnızca okunabilir karakterleri KeyPress olarak da kaydet
        var record = new KeyEventRecord(
            KeyEventType.KeyPress,
            e.KeyChar.ToString(),
            (int)e.KeyChar,
            character: e.KeyChar
        );
        _loggerService.LogEvent(record);
    }

    private void UpdateStatusUI(bool isRecording)
    {
        if (isRecording)
        {
            _lblStatusBadge.Text = "● KAYIT AKTİF";
            _lblStatusBadge.BackColor = Color.FromArgb(46, 125, 50); // Yeşil
            _btnStart.Enabled = false;
            _btnStop.Enabled = true;
        }
        else
        {
            _lblStatusBadge.Text = "● DURDURULDU";
            _lblStatusBadge.BackColor = Color.FromArgb(198, 40, 40); // Kırmızı
            _btnStart.Enabled = true;
            _btnStop.Enabled = false;
        }
    }

    private void AddRecordToListView(KeyEventRecord record)
    {
        // Filtre kontrolü
        string filter = _txtFilter.Text.Trim();
        if (!string.IsNullOrEmpty(filter))
        {
            if (!record.KeyName.Contains(filter, StringComparison.OrdinalIgnoreCase) &&
                !record.EventType.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
        }

        ListViewItem item = new ListViewItem(record.Timestamp.ToString("HH:mm:ss.fff"));
        item.SubItems.Add(record.EventType.ToString());
        item.SubItems.Add(record.KeyName);
        item.SubItems.Add(record.KeyCode.ToString());
        item.SubItems.Add(record.GetModifiersText());
        item.SubItems.Add(record.Character.HasValue ? $"'{record.Character.Value}'" : "-");

        // Olay türüne göre renklendirme
        if (record.EventType == KeyEventType.KeyDown)
        {
            item.ForeColor = Color.FromArgb(21, 101, 192); // Mavi ton
        }
        else if (record.EventType == KeyEventType.KeyUp)
        {
            item.ForeColor = Color.FromArgb(100, 116, 139); // Gri ton
        }
        else
        {
            item.ForeColor = Color.FromArgb(46, 125, 50); // Yeşil ton
        }

        _lvEvents.Items.Insert(0, item); // En yeni olay en üstte görünsün

        // Aşırı bellek birikmesini engellemek için ekranda maksimum 500 satır tut
        if (_lvEvents.Items.Count > 500)
        {
            _lvEvents.Items.RemoveAt(_lvEvents.Items.Count - 1);
        }
    }

    private void RefreshListView()
    {
        _lvEvents.Items.Clear();
        string filter = _txtFilter.Text.Trim();
        var records = _loggerService.FilterRecords(filter, null, null);

        foreach (var record in records.Reverse().Take(500))
        {
            ListViewItem item = new ListViewItem(record.Timestamp.ToString("HH:mm:ss.fff"));
            item.SubItems.Add(record.EventType.ToString());
            item.SubItems.Add(record.KeyName);
            item.SubItems.Add(record.KeyCode.ToString());
            item.SubItems.Add(record.GetModifiersText());
            item.SubItems.Add(record.Character.HasValue ? $"'{record.Character.Value}'" : "-");

            if (record.EventType == KeyEventType.KeyDown) item.ForeColor = Color.FromArgb(21, 101, 192);
            else if (record.EventType == KeyEventType.KeyUp) item.ForeColor = Color.FromArgb(100, 116, 139);
            else item.ForeColor = Color.FromArgb(46, 125, 50);

            _lvEvents.Items.Add(item);
        }
    }

    private void UpdateStatisticsUI()
    {
        var stats = _loggerService.Statistics;
        _lblTotalEvents.Text = $"Toplam Olay: {_loggerService.RecordCount}";
        _lblTotalKeys.Text = $"Tuş Basımı: {stats.TotalKeyPresses}";

        var top = stats.GetMostFrequentKey();
        _lblTopKey.Text = $"En Sık Tuş: {top.Key} ({top.Count}x)";

        _lbTopKeys.Items.Clear();
        foreach (var kv in stats.GetTopKeys(5))
        {
            _lbTopKeys.Items.Add($"{kv.Key,-12} : {kv.Value} kez");
        }
    }

    private void ClearLogs()
    {
        _loggerService.Clear();
        _lvEvents.Items.Clear();
        _txtTypingTest.Clear();
        UpdateStatisticsUI();
    }

    private void ExportLogs()
    {
        var records = _loggerService.GetRecords();
        if (records.Count == 0)
        {
            MessageBox.Show("Dışa aktarılacak kayıt bulunmuyor. Önce biraz tuşa basınız.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog sfd = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"KeyLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt",
            Title = "Klavye Olay Günlüğünü Kaydet"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                _exportService.ExportToTextFile(sfd.FileName, records, _loggerService.Statistics);
                MessageBox.Show($"Kayıtlar başarıyla dosyaya kaydedildi:\n{sfd.FileName}", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya yazılırken bir hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
