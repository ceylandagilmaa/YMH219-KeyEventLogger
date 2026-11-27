namespace KeyEventLogger.Models;

/// <summary>
/// Tek bir klavye olayına (tuşa basma veya bırakma) ait tüm detayları saklayan model sınıfı.
/// Kapsülleme (Encapsulation) ilkesini uygular.
/// </summary>
public class KeyEventRecord
{
    public DateTime Timestamp { get; set; }
    public KeyEventType EventType { get; set; }
    public string KeyName { get; set; } = string.Empty;
    public int KeyCode { get; set; }
    public bool IsControl { get; set; }
    public bool IsShift { get; set; }
    public bool IsAlt { get; set; }
    public char? Character { get; set; }

    public KeyEventRecord()
    {
        Timestamp = DateTime.Now;
    }

    public KeyEventRecord(KeyEventType eventType, string keyName, int keyCode, bool ctrl = false, bool shift = false, bool alt = false, char? character = null)
    {
        Timestamp = DateTime.Now;
        EventType = eventType;
        KeyName = keyName;
        KeyCode = keyCode;
        IsControl = ctrl;
        IsShift = shift;
        IsAlt = alt;
        Character = character;
    }

    /// <summary>
    /// Aktif olan değiştirici tuşları (Ctrl, Alt, Shift) metin olarak birleştirir.
    /// </summary>
    public string GetModifiersText()
    {
        List<string> mods = new List<string>();
        if (IsControl) mods.Add("Ctrl");
        if (IsAlt) mods.Add("Alt");
        if (IsShift) mods.Add("Shift");
        return mods.Count > 0 ? string.Join("+", mods) : "Yok";
    }

    /// <summary>
    /// Dosyaya (.txt) kaydedilmek üzere standart biçimlendirilmiş tek satırlık log metni üretir.
    /// </summary>
    public string ToFormattedLog()
    {
        string timeStr = Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff");
        string modStr = GetModifiersText();
        string charInfo = Character.HasValue ? $" [Karakter: '{Character.Value}']" : "";
        return $"[{timeStr}] [{EventType,-8}] Tuş: {KeyName,-12} (Kod: {KeyCode,3}) Modifiers: {modStr}{charInfo}";
    }

    public override string ToString()
    {
        return $"[{Timestamp:HH:mm:ss.fff}] {EventType}: {KeyName} (Kod: {KeyCode})";
    }
}
