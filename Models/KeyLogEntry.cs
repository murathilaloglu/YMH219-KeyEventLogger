using System;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger.Models
{
    public enum KeyEventType
    {
        KeyDown,
        KeyUp,
        KeyPress
    }

    /// <summary>
    /// Form üzerinde gerçekleşen tek bir klavye olayını temsil eden veri modeli.
    /// </summary>
    public class KeyLogEntry
    {
        public DateTime Timestamp { get; set; }
        public KeyEventType EventType { get; set; }
        public string KeyName { get; set; }
        public int KeyCode { get; set; }
        public bool Shift { get; set; }
        public bool Control { get; set; }
        public bool Alt { get; set; }

        public KeyLogEntry(KeyEventType eventType, Keys keyData)
        {
            Timestamp = DateTime.Now;
            EventType = eventType;
            Keys keyCodeOnly = keyData & Keys.KeyCode;
            KeyName = keyCodeOnly.ToString();
            KeyCode = (int)keyCodeOnly;
            Shift = (keyData & Keys.Shift) == Keys.Shift;
            Control = (keyData & Keys.Control) == Keys.Control;
            Alt = (keyData & Keys.Alt) == Keys.Alt;
        }

        public KeyLogEntry(char keyChar)
        {
            Timestamp = DateTime.Now;
            EventType = KeyEventType.KeyPress;
            KeyName = char.IsControl(keyChar) ? $"<Control: {(int)keyChar}>" : keyChar.ToString();
            KeyCode = keyChar;
            Shift = false;
            Control = false;
            Alt = false;
        }

        public string GetModifiersText()
        {
            var list = new System.Collections.Generic.List<string>();
            if (Control) list.Add("Ctrl");
            if (Shift) list.Add("Shift");
            if (Alt) list.Add("Alt");
            return list.Count > 0 ? string.Join(" + ", list) : "Yok";
        }

        public override string ToString()
        {
            return $"[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{EventType}] Tuş: {KeyName} (Kod: {KeyCode}) | Değiştirici: {GetModifiersText()}";
        }
    }
}
