using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Klavye olaylarının kaydını, durumunu ve filtrelemesini yöneten servis sınıfı.
/// ILoggerService arayüzünü uygular.
/// </summary>
public class KeyLoggerManager : ILoggerService
{
    private readonly List<KeyEventRecord> _records = new();
    private readonly KeyStatistics _statistics = new();
    private bool _isRecording = false;

    public bool IsRecording => _isRecording;
    public int RecordCount => _records.Count;
    public KeyStatistics Statistics => _statistics;

    public event Action<KeyEventRecord>? OnKeyLogged;
    public event Action<bool>? OnRecordingStateChanged;

    public void StartRecording()
    {
        if (!_isRecording)
        {
            _isRecording = true;
            OnRecordingStateChanged?.Invoke(true);
        }
    }

    public void StopRecording()
    {
        if (_isRecording)
        {
            _isRecording = false;
            OnRecordingStateChanged?.Invoke(false);
        }
    }

    public void LogEvent(KeyEventRecord record)
    {
        // Kayıt aktif değilse yok say
        if (!_isRecording) return;

        _records.Add(record);

        // Yalnızca KeyDown anında istatistiğe tuş sayımı yap (çift sayımı engeller)
        if (record.EventType == KeyEventType.KeyDown)
        {
            _statistics.RecordKeyPress(record.KeyName);
        }

        OnKeyLogged?.Invoke(record);
    }

    public void Clear()
    {
        _records.Clear();
        _statistics.Reset();
    }

    public IReadOnlyList<KeyEventRecord> GetRecords()
    {
        return _records.AsReadOnly();
    }

    /// <summary>
    /// Kayıtları tuş adı veya tarih aralığına göre filtreler (İsteğe bağlı föy geliştirmesi).
    /// </summary>
    public IEnumerable<KeyEventRecord> FilterRecords(string? searchKey, DateTime? startDate, DateTime? endDate)
    {
        IEnumerable<KeyEventRecord> query = _records;

        if (!string.IsNullOrWhiteSpace(searchKey))
        {
            query = query.Where(r => r.KeyName.Contains(searchKey, StringComparison.OrdinalIgnoreCase) ||
                                     r.EventType.ToString().Contains(searchKey, StringComparison.OrdinalIgnoreCase));
        }

        if (startDate.HasValue)
        {
            query = query.Where(r => r.Timestamp >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(r => r.Timestamp <= endDate.Value);
        }

        return query.ToList();
    }
}
