using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using YMH219_KeyEventLogger.Models;

namespace YMH219_KeyEventLogger.Services
{
    /// <summary>
    /// Kaydedilen klavye olaylarını yerel metin dosyasına (.txt) dışa aktaran servis.
    /// </summary>
    public static class LogExporter
    {
        public static void ExportToTextFile(string filePath, IReadOnlyList<KeyLogEntry> entries, List<KeyValuePair<string, int>> topKeys)
        {
            var sb = new StringBuilder();
            sb.AppendLine("================================================================================");
            sb.AppendLine("                 YMH219 - EĞİTSEL KEY EVENT LOGGER GÜNLÜK RAPORU                ");
            sb.AppendLine("================================================================================");
            sb.AppendLine($"Öğrenci: Mustafa Murat Hilaloğlu (240541025)");
            sb.AppendLine($"Ders:    Nesne Tabanlı Programlama (YMH 219)");
            sb.AppendLine($"Tarih:   {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Kapsam:  Eğitsel amaçlıdır. Yalnızca aktif form penceresi olayları kaydedilmiştir.");
            sb.AppendLine("--------------------------------------------------------------------------------");
            sb.AppendLine($"Toplam Olay Sayısı: {entries.Count}");
            sb.AppendLine();
            sb.AppendLine("--- EN ÇOK KULLANILAN TUŞLAR ---");
            if (topKeys.Count == 0)
            {
                sb.AppendLine("Kayıtlı istatistik bulunmuyor.");
            }
            else
            {
                foreach (var item in topKeys)
                {
                    sb.AppendLine($"  * Tuş: {item.Key,-15} Sayı: {item.Value}");
                }
            }
            sb.AppendLine("--------------------------------------------------------------------------------");
            sb.AppendLine(string.Format("{0,-24} | {1,-10} | {2,-15} | {3,-8} | {4,-15}", "Zaman Damgası", "Olay Türü", "Tuş Adı", "Tuş Kodu", "Değiştiriciler"));
            sb.AppendLine(new string('-', 80));

            foreach (var entry in entries)
            {
                sb.AppendLine(string.Format("{0,-24:yyyy-MM-dd HH:mm:ss.fff} | {1,-10} | {2,-15} | {3,-8} | {4,-15}",
                    entry.Timestamp,
                    entry.EventType,
                    entry.KeyName,
                    entry.KeyCode,
                    entry.GetModifiersText()));
            }

            sb.AppendLine("================================================================================");
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }
}
