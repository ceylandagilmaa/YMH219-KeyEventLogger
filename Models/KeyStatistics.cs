namespace KeyEventLogger.Models;

/// <summary>
/// Basılan tuşların sıklık analizini ve istatistiklerini tutan sınıf (Föydeki isteğe bağlı geliştirme).
/// </summary>
public class KeyStatistics
{
    private readonly Dictionary<string, int> _frequencies = new(StringComparer.OrdinalIgnoreCase);
    private int _totalKeyPresses;

    public int TotalKeyPresses => _totalKeyPresses;
    public IReadOnlyDictionary<string, int> Frequencies => _frequencies;

    /// <summary>
    /// Yeni bir tuş basımını istatistiğe ekler.
    /// </summary>
    public void RecordKeyPress(string keyName)
    {
        _totalKeyPresses++;
        if (_frequencies.ContainsKey(keyName))
        {
            _frequencies[keyName]++;
        }
        else
        {
            _frequencies[keyName] = 1;
        }
    }

    /// <summary>
    /// En çok basılan tuşu ve kaç defa basıldığını döndürür.
    /// </summary>
    public (string Key, int Count) GetMostFrequentKey()
    {
        if (_frequencies.Count == 0) return ("Henüz Yok", 0);
        var top = _frequencies.OrderByDescending(kv => kv.Value).First();
        return (top.Key, top.Value);
    }

    /// <summary>
    /// En sık basılan ilk N tuşu ve sayılarını sıralı döndürür.
    /// </summary>
    public List<KeyValuePair<string, int>> GetTopKeys(int count = 5)
    {
        return _frequencies
            .OrderByDescending(kv => kv.Value)
            .Take(count)
            .ToList();
    }

    /// <summary>
    /// Tüm istatistikleri sıfırlar.
    /// </summary>
    public void Reset()
    {
        _frequencies.Clear();
        _totalKeyPresses = 0;
    }
}
