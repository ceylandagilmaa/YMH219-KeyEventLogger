namespace KeyEventLogger.Models;

/// <summary>
/// Yakalanan klavye olayının türünü belirten numaralandırma.
/// </summary>
public enum KeyEventType
{
    /// <summary>
    /// Klavyede bir tuşa basıldığı an (Aşağı inme hareketi).
    /// </summary>
    KeyDown,

    /// <summary>
    /// Basılı tutulan bir tuşun bırakıldığı an (Yukarı kalkma hareketi).
    /// </summary>
    KeyUp,

    /// <summary>
    /// Karakter üreten bir tuşa basıldığında oluşan metin olayı.
    /// </summary>
    KeyPress
}
