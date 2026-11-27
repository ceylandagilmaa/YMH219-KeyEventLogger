using System.Drawing.Imaging;
using KeyEventLogger.Forms;
using KeyEventLogger.Models;
using KeyEventLogger.Services;

namespace KeyEventLogger;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        if (args.Length > 0 && (args[0] == "--generate-screenshots" || args[0] == "-s"))
        {
            GenerateScreenshots();
            return;
        }

        try
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Key Event Logger Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// GitHub README için gerçek form ekran görüntüleri üretir.
    /// </summary>
    public static void GenerateScreenshots()
    {
        string screenshotDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "screenshots");
        if (!Directory.Exists(screenshotDir))
        {
            string projectRoot = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
            screenshotDir = Path.Combine(projectRoot, "screenshots");
            Directory.CreateDirectory(screenshotDir);
        }

        // Formu oluştur
        using var form = new MainForm();
        form.Show(); // GDI tutamaçlarını oluştur

        // Servise eriş ve örnek veri yükle
        var serviceField = typeof(MainForm).GetField("_loggerService", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var service = serviceField?.GetValue(form) as ILoggerService;

        if (service != null)
        {
            service.StartRecording();

            // Örnek tuş basımları simüle et
            string sampleWord = "Merhaba Dunya!";
            DateTime now = DateTime.Now;

            foreach (char c in sampleWord)
            {
                string keyName = char.IsLetterOrDigit(c) ? c.ToString().ToUpper() : (c == ' ' ? "Space" : "OemQuestion");
                int code = (int)c;

                service.LogEvent(new KeyEventRecord(KeyEventType.KeyDown, keyName, code, false, char.IsUpper(c), false, c));
                service.LogEvent(new KeyEventRecord(KeyEventType.KeyPress, c.ToString(), code, character: c));
                service.LogEvent(new KeyEventRecord(KeyEventType.KeyUp, keyName, code, false, char.IsUpper(c), false));
            }

            // Ekstra kontrol tuşları
            service.LogEvent(new KeyEventRecord(KeyEventType.KeyDown, "Return", 13));
            service.LogEvent(new KeyEventRecord(KeyEventType.KeyDown, "ControlKey", 17, ctrl: true));
            service.LogEvent(new KeyEventRecord(KeyEventType.KeyDown, "S", 83, ctrl: true));
            service.LogEvent(new KeyEventRecord(KeyEventType.KeyUp, "S", 83, ctrl: true));
            service.LogEvent(new KeyEventRecord(KeyEventType.KeyUp, "ControlKey", 17));
        }

        Application.DoEvents();

        // 1. EKRAN GÖRÜNTÜSÜ: Aktif Kayıt ve Olay Listesi
        using (Bitmap bmp1 = new Bitmap(form.Width, form.Height))
        {
            form.DrawToBitmap(bmp1, new Rectangle(0, 0, form.Width, form.Height));
            string path1 = Path.Combine(screenshotDir, "active_logging.png");
            bmp1.Save(path1, ImageFormat.Png);
            Console.WriteLine($"[BAŞARILI] Aktif Kayıt ekran görüntüsü kaydedildi: {path1}");
        }

        // Durdur ve 2. EKRAN GÖRÜNTÜSÜ: İstatistikler ve Filtre
        service?.StopRecording();
        var txtFilterField = typeof(MainForm).GetField("_txtFilter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var txtFilter = txtFilterField?.GetValue(form) as TextBox;
        if (txtFilter != null)
        {
            txtFilter.Text = "Space";
        }
        Application.DoEvents();

        using (Bitmap bmp2 = new Bitmap(form.Width, form.Height))
        {
            form.DrawToBitmap(bmp2, new Rectangle(0, 0, form.Width, form.Height));
            string path2 = Path.Combine(screenshotDir, "statistics_export.png");
            bmp2.Save(path2, ImageFormat.Png);
            Console.WriteLine($"[BAŞARILI] İstatistik & Filtre ekran görüntüsü kaydedildi: {path2}");
        }

        form.Close();
    }
}
