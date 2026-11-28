using System;
using System.Drawing;
using System.Windows.Forms;
using YMH219_KeyEventLogger.Models;
using YMH219_KeyEventLogger.Services;

namespace YMH219_KeyEventLogger
{
    public partial class Form1 : Form
    {
        private readonly KeyLoggerService _loggerService;

        public Form1()
        {
            InitializeComponent();
            _loggerService = new KeyLoggerService();
            _loggerService.OnEntryLogged += LoggerService_OnEntryLogged;
            _loggerService.OnRecordingStateChanged += LoggerService_OnRecordingStateChanged;
            _loggerService.OnLogsCleared += LoggerService_OnLogsCleared;
            UpdateUiState();
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            _loggerService.StartRecording();
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            _loggerService.StopRecording();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Tüm klavye kayıtları ve istatistikler silinsin mi?",
                "Kayıtları Temizle",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _loggerService.Clear();
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (_loggerService.Entries.Count == 0)
            {
                MessageBox.Show(
                    "Kaydedilecek herhangi bir klavye olayı bulunmuyor.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"KeyEventLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                sfd.Title = "Klavye Günlük Kayıtlarını Kaydet";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        LogExporter.ExportToTextFile(
                            sfd.FileName,
                            _loggerService.Entries,
                            _loggerService.GetTopKeys(10));

                        MessageBox.Show(
                            $"Kayıtlar başarıyla kaydedildi:\n{sfd.FileName}",
                            "Başarılı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Dosya kaydedilirken hata oluştu:\n{ex.Message}",
                            "Hata",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (_loggerService.IsRecording)
            {
                _loggerService.LogEvent(new KeyLogEntry(KeyEventType.KeyDown, e.KeyData));
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (_loggerService.IsRecording)
            {
                _loggerService.LogEvent(new KeyLogEntry(KeyEventType.KeyUp, e.KeyData));
            }
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (_loggerService.IsRecording)
            {
                _loggerService.LogEvent(new KeyLogEntry(e.KeyChar));
            }
        }

        private void LoggerService_OnEntryLogged(KeyLogEntry entry)
        {
            var item = new ListViewItem(entry.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            item.SubItems.Add(entry.EventType.ToString());
            item.SubItems.Add(entry.KeyName);
            item.SubItems.Add(entry.KeyCode.ToString());
            item.SubItems.Add(entry.GetModifiersText());

            // Olay türüne göre renklendirme
            if (entry.EventType == KeyEventType.KeyDown)
                item.ForeColor = Color.DarkBlue;
            else if (entry.EventType == KeyEventType.KeyUp)
                item.ForeColor = Color.Gray;
            else
                item.ForeColor = Color.DarkGreen;

            lvLogs.Items.Add(item);
            lvLogs.EnsureVisible(lvLogs.Items.Count - 1);

            UpdateStatsDisplay();
        }

        private void LoggerService_OnRecordingStateChanged(bool isRecording)
        {
            UpdateUiState();
        }

        private void LoggerService_OnLogsCleared()
        {
            lvLogs.Items.Clear();
            UpdateStatsDisplay();
        }

        private void UpdateUiState()
        {
            bool rec = _loggerService.IsRecording;
            btnStart.Enabled = !rec;
            btnStop.Enabled = rec;

            if (rec)
            {
                lblStatusBadge.Text = "🔴 KAYIT AKTİF";
                lblStatusBadge.BackColor = Color.FromArgb(40, 167, 69);
                statusText.Text = "Kayıt yapılıyor... Form penceresinde klavye tuşlarına basabilirsiniz.";
            }
            else
            {
                lblStatusBadge.Text = "⏹️ DURDURULDU";
                lblStatusBadge.BackColor = Color.FromArgb(220, 53, 69);
                statusText.Text = "Kayıt duraklatıldı. Başlat'a basarak devam edebilirsiniz.";
            }
        }

        private void UpdateStatsDisplay()
        {
            lblTotalEvents.Text = $"Toplam Olay Sayısı: {_loggerService.TotalKeyEvents}";
            lblTotalPresses.Text = $"Tuş Basma Sayısı: {_loggerService.TotalKeyPresses}";
            statusCount.Text = $"Toplam Kayıt: {_loggerService.TotalKeyEvents}";

            lbTopKeys.Items.Clear();
            var topKeys = _loggerService.GetTopKeys(10);
            foreach (var kv in topKeys)
            {
                lbTopKeys.Items.Add($"{kv.Key,-12} : {kv.Value} kez");
            }
        }
    }
}
