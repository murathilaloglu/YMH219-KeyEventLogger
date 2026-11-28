using System;
using System.Collections.Generic;
using System.Linq;
using YMH219_KeyEventLogger.Models;

namespace YMH219_KeyEventLogger.Services
{
    /// <summary>
    /// Klavye olaylarının kaydını, durumunu ve istatistiklerini yöneten servis sınıfı.
    /// Güvenlik kuralı: Yalnızca uygulamanın kendi penceresi aktifken çağrılır.
    /// </summary>
    public class KeyLoggerService
    {
        private readonly List<KeyLogEntry> _entries = new List<KeyLogEntry>();
        private readonly Dictionary<string, int> _keyFrequency = new Dictionary<string, int>();

        public bool IsRecording { get; private set; } = false;
        public IReadOnlyList<KeyLogEntry> Entries => _entries.AsReadOnly();
        public int TotalKeyEvents => _entries.Count;
        public int TotalKeyPresses => _entries.Count(e => e.EventType == KeyEventType.KeyDown);

        public event Action<KeyLogEntry>? OnEntryLogged;
        public event Action<bool>? OnRecordingStateChanged;
        public event Action? OnLogsCleared;

        public void StartRecording()
        {
            if (!IsRecording)
            {
                IsRecording = true;
                OnRecordingStateChanged?.Invoke(true);
            }
        }

        public void StopRecording()
        {
            if (IsRecording)
            {
                IsRecording = false;
                OnRecordingStateChanged?.Invoke(false);
            }
        }

        public void LogEvent(KeyLogEntry entry)
        {
            if (!IsRecording) return;

            _entries.Add(entry);

            // Yalnızca KeyDown için frekans istatistiği tutalım
            if (entry.EventType == KeyEventType.KeyDown)
            {
                if (_keyFrequency.ContainsKey(entry.KeyName))
                    _keyFrequency[entry.KeyName]++;
                else
                    _keyFrequency[entry.KeyName] = 1;
            }

            OnEntryLogged?.Invoke(entry);
        }

        public void Clear()
        {
            _entries.Clear();
            _keyFrequency.Clear();
            OnLogsCleared?.Invoke();
        }

        public List<KeyValuePair<string, int>> GetTopKeys(int count = 5)
        {
            return _keyFrequency.OrderByDescending(kv => kv.Value).Take(count).ToList();
        }
    }
}
