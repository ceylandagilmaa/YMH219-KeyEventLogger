using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Klavye olaylarını dinleme ve yönetme servisi için soyut arayüz (Abstraction).
/// </summary>
public interface ILoggerService
{
    /// <summary>
    /// Loglama işleminin aktif olup olmadığını belirtir.
    /// </summary>
    bool IsRecording { get; }

    /// <summary>
    /// Toplam kaydedilen olay sayısı.
    /// </summary>
    int RecordCount { get; }

    /// <summary>
    /// İstatistik nesnesi.
    /// </summary>
    KeyStatistics Statistics { get; }

    /// <summary>
    /// Olay kaydını başlatır.
    /// </summary>
    void StartRecording();

    /// <summary>
    /// Olay kaydını durdurur.
    /// </summary>
    void StopRecording();

    /// <summary>
    /// Yeni bir tuş olayını kaydeder.
    /// </summary>
    void LogEvent(KeyEventRecord record);

    /// <summary>
    /// Tüm kayıtları ve istatistikleri temizler.
    /// </summary>
    void Clear();

    /// <summary>
    /// Mevcut tüm kayıtları döndürür.
    /// </summary>
    IReadOnlyList<KeyEventRecord> GetRecords();

    /// <summary>
    /// Belirli bir anahtar kelime veya tarih filtresine uyan kayıtları döndürür.
    /// </summary>
    IEnumerable<KeyEventRecord> FilterRecords(string? searchKey, DateTime? startDate, DateTime? endDate);

    /// <summary>
    /// Yeni bir olay kaydedildiğinde tetiklenen olay (Event/Observer Pattern).
    /// </summary>
    event Action<KeyEventRecord>? OnKeyLogged;

    /// <summary>
    /// Kayıt durumu (Başladı/Durduruldu) değiştiğinde tetiklenen olay.
    /// </summary>
    event Action<bool>? OnRecordingStateChanged;
}
