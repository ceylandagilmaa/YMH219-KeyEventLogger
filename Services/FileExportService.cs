using System.Text;
using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Olay kayıtlarını ve istatistik raporunu .txt dosyasına aktarmaktan sorumlu servis.
/// StreamWriter ve dosya yönetimi (File I/O) gereksinimlerini karşılar.
/// </summary>
public class FileExportService
{
    /// <summary>
    /// Verilen kayıtları ve istatistik özetini belirtilen dosya yoluna .txt formatında kaydeder.
    /// </summary>
    public void ExportToTextFile(string filePath, IEnumerable<KeyEventRecord> records, KeyStatistics stats)
    {
        using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
        using (StreamWriter writer = new StreamWriter(fs, Encoding.UTF8))
        {
            writer.WriteLine("================================================================================");
            writer.WriteLine("               YMH219 - KEY EVENT LOGGER RAPOR DOSYASI                          ");
            writer.WriteLine("================================================================================");
            writer.WriteLine($"Rapor Tarihi         : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            writer.WriteLine($"Toplam Kaydedilen Olay: {records.Count()}");
            writer.WriteLine($"Toplam Tuş Basımı     : {stats.TotalKeyPresses}");
            
            var topKey = stats.GetMostFrequentKey();
            writer.WriteLine($"En Sık Basılan Tuş   : {topKey.Key} ({topKey.Count} kez)");
            writer.WriteLine("--------------------------------------------------------------------------------");
            writer.WriteLine("EN ÇOK BASILAN TUŞLAR (İSTATİSTİK):");
            foreach (var kv in stats.GetTopKeys(10))
            {
                writer.WriteLine($" - {kv.Key,-15} : {kv.Value,4} kez basıldı");
            }
            writer.WriteLine("================================================================================");
            writer.WriteLine("AYRINTILI OLAY GÜNLÜĞÜ (CHRONOLOGICAL EVENT LOG):");
            writer.WriteLine("--------------------------------------------------------------------------------");

            foreach (var record in records)
            {
                writer.WriteLine(record.ToFormattedLog());
            }

            writer.WriteLine("================================================================================");
            writer.WriteLine("                    RAPOR SONU - YMH219 EĞİTSEL KEYLOGGER                      ");
            writer.WriteLine("================================================================================");
        }
    }
}
