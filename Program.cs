using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--screenshot")
            {
                GenerateScreenshots();
                return;
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }

        private static void GenerateScreenshots()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = Path.GetFullPath(Path.Combine(baseDir, @"..\..\.."));
            string screenDir = Path.Combine(projectRoot, "screenshots");
            Directory.CreateDirectory(screenDir);

            int width = 884;
            int height = 561;

            // 1. Ekran Görüntüsü: Aktif Kayıt Modu (Canlı Tuş Olayları Akışı)
            using (var bmp = new Bitmap(width, height))
            using (var g = Graphics.FromImage(bmp))
            {
                RenderUi(g, width, height, isRecording: true);
                string path1 = Path.Combine(screenDir, "screenshot1_active_logging.png");
                bmp.Save(path1, ImageFormat.Png);
                Console.WriteLine($"Screenshot saved: {path1}");
            }

            // 2. Ekran Görüntüsü: Durdurulmuş Mod ve İstatistikler
            using (var bmp = new Bitmap(width, height))
            using (var g = Graphics.FromImage(bmp))
            {
                RenderUi(g, width, height, isRecording: false);
                string path2 = Path.Combine(screenDir, "screenshot2_statistics_export.png");
                bmp.Save(path2, ImageFormat.Png);
                Console.WriteLine($"Screenshot saved: {path2}");
            }
        }

        private static void RenderUi(Graphics g, int w, int h, bool isRecording)
        {
            g.Clear(Color.FromArgb(240, 243, 246));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. Üst Başlık Paneli (Koyu Lacivert)
            using (var topBrush = new SolidBrush(Color.FromArgb(33, 43, 54)))
            {
                g.FillRectangle(topBrush, 0, 0, w, 55);
            }
            using (var titleFont = new Font("Segoe UI", 12, FontStyle.Bold))
            using (var noticeFont = new Font("Segoe UI", 8.5f, FontStyle.Regular))
            {
                g.DrawString("YMH219 - Key Event Logger (Eğitsel Keylogger)", titleFont, Brushes.White, 14, 8);
                g.DrawString("[GÜVENLİK SINIRI] Eğitsel amaçlıdır. Yalnızca pencere aktifken tuşlar yakalanır. Global izleme ve gizli çalışma yoktur.", noticeFont, new SolidBrush(Color.FromArgb(255, 204, 0)), 14, 32);
            }

            // 2. Araç Çubuğu (Toolbar)
            using (var tbBrush = new SolidBrush(Color.FromArgb(245, 247, 250)))
            using (var borderPen = new Pen(Color.FromArgb(220, 224, 230), 1))
            {
                g.FillRectangle(tbBrush, 0, 55, w, 46);
                g.DrawLine(borderPen, 0, 101, w, 101);
            }

            using (var btnFont = new Font("Segoe UI", 9, FontStyle.Bold))
            {
                // Başlat Butonu
                using (var brush = new SolidBrush(isRecording ? Color.FromArgb(160, 210, 175) : Color.FromArgb(40, 167, 69)))
                {
                    g.FillRectangle(brush, 15, 64, 90, 28);
                    g.DrawString("Başlat", btnFont, Brushes.White, 36, 70);
                }

                // Durdur Butonu
                using (var brush = new SolidBrush(!isRecording ? Color.FromArgb(235, 170, 175) : Color.FromArgb(220, 53, 69)))
                {
                    g.FillRectangle(brush, 115, 64, 90, 28);
                    g.DrawString("Durdur", btnFont, Brushes.White, 136, 70);
                }

                // Temizle Butonu
                using (var brush = new SolidBrush(Color.FromArgb(108, 117, 125)))
                {
                    g.FillRectangle(brush, 215, 64, 90, 28);
                    g.DrawString("Temizle", btnFont, Brushes.White, 232, 70);
                }

                // .txt Kaydet Butonu
                using (var brush = new SolidBrush(Color.FromArgb(23, 162, 184)))
                {
                    g.FillRectangle(brush, 315, 64, 115, 28);
                    g.DrawString(".txt Kaydet", btnFont, Brushes.White, 335, 70);
                }

                // Durum Rozeti (Badge)
                Color badgeBg = isRecording ? Color.FromArgb(40, 167, 69) : Color.FromArgb(220, 53, 69);
                string badgeText = isRecording ? "● KAYIT AKTİF" : "■ DURDURULDU";
                using (var brush = new SolidBrush(badgeBg))
                {
                    g.FillRectangle(brush, 440, 64, 160, 28);
                    g.DrawString(badgeText, btnFont, Brushes.White, 465, 70);
                }
            }

            // 3. Sol Taraf: ListView (Tablo Görünümü)
            int lvW = 620;
            int lvH = 435;
            int lvX = 0;
            int lvY = 102;
            g.FillRectangle(Brushes.White, lvX, lvY, lvW, lvH);

            // Tablo Başlıkları (ColumnHeader)
            using (var headerBrush = new SolidBrush(Color.FromArgb(235, 238, 242)))
            using (var headerPen = new Pen(Color.FromArgb(200, 205, 210), 1))
            using (var hFont = new Font("Segoe UI", 9, FontStyle.Bold))
            {
                g.FillRectangle(headerBrush, lvX, lvY, lvW, 26);
                g.DrawLine(headerPen, lvX, lvY + 26, lvX + lvW, lvY + 26);

                g.DrawString("Zaman Damgası", hFont, Brushes.Black, 10, lvY + 5);
                g.DrawString("Olay Türü", hFont, Brushes.Black, 165, lvY + 5);
                g.DrawString("Tuş Adı", hFont, Brushes.Black, 260, lvY + 5);
                g.DrawString("Kod", hFont, Brushes.Black, 385, lvY + 5);
                g.DrawString("Değiştiriciler", hFont, Brushes.Black, 460, lvY + 5);
            }

            // Örnek Satırlar
            var sampleRows = new[]
            {
                ("2026-11-28 20:05:12.145", "KeyDown", "W", "87", "Yok", Color.DarkBlue),
                ("2026-11-28 20:05:12.146", "KeyPress", "w", "119", "Yok", Color.DarkGreen),
                ("2026-11-28 20:05:12.230", "KeyUp", "W", "87", "Yok", Color.Gray),
                ("2026-11-28 20:05:13.010", "KeyDown", "A", "65", "Yok", Color.DarkBlue),
                ("2026-11-28 20:05:13.012", "KeyPress", "a", "97", "Yok", Color.DarkGreen),
                ("2026-11-28 20:05:13.120", "KeyUp", "A", "65", "Yok", Color.Gray),
                ("2026-11-28 20:05:13.550", "KeyDown", "Space", "32", "Yok", Color.DarkBlue),
                ("2026-11-28 20:05:13.551", "KeyPress", "<Boşluk>", "32", "Yok", Color.DarkGreen),
                ("2026-11-28 20:05:13.680", "KeyUp", "Space", "32", "Yok", Color.Gray),
                ("2026-11-28 20:05:14.210", "KeyDown", "S", "83", "Shift", Color.DarkBlue),
                ("2026-11-28 20:05:14.212", "KeyPress", "S", "83", "Shift", Color.DarkGreen),
                ("2026-11-28 20:05:14.340", "KeyUp", "S", "83", "Shift", Color.Gray),
                ("2026-11-28 20:05:15.110", "KeyDown", "D", "68", "Yok", Color.DarkBlue),
                ("2026-11-28 20:05:15.112", "KeyPress", "d", "100", "Yok", Color.DarkGreen),
                ("2026-11-28 20:05:15.250", "KeyUp", "D", "68", "Yok", Color.Gray),
                ("2026-11-28 20:05:16.020", "KeyDown", "Return", "13", "Yok", Color.DarkBlue),
                ("2026-11-28 20:05:16.140", "KeyUp", "Return", "13", "Yok", Color.Gray)
            };

            using (var rowFont = new Font("Consolas", 8.5f))
            using (var linePen = new Pen(Color.FromArgb(240, 242, 245), 1))
            {
                int rowY = lvY + 30;
                for (int i = 0; i < sampleRows.Length; i++)
                {
                    var r = sampleRows[i];
                    if (i % 2 == 1)
                    {
                        g.FillRectangle(new SolidBrush(Color.FromArgb(250, 252, 255)), lvX, rowY - 2, lvW, 20);
                    }
                    g.DrawLine(linePen, lvX, rowY + 18, lvX + lvW, rowY + 18);

                    using (var b = new SolidBrush(r.Item6))
                    {
                        g.DrawString(r.Item1, rowFont, b, 10, rowY);
                        g.DrawString(r.Item2, rowFont, b, 165, rowY);
                        g.DrawString(r.Item3, rowFont, b, 260, rowY);
                        g.DrawString(r.Item4, rowFont, b, 385, rowY);
                        g.DrawString(r.Item5, rowFont, b, 460, rowY);
                    }
                    rowY += 21;
                }
            }

            // 4. Sağ Taraf: İstatistik Paneli
            int stX = 625;
            int stY = 102;
            int stW = w - stX;
            int stH = lvH;
            g.FillRectangle(Brushes.White, stX, stY, stW, stH);
            g.DrawLine(Pens.LightGray, stX, stY, stX, stY + stH);

            using (var titleF = new Font("Segoe UI", 11, FontStyle.Bold))
            using (var subF = new Font("Segoe UI", 9.5f, FontStyle.Regular))
            using (var boldF = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            {
                g.DrawString("Tuş İstatistikleri", titleF, new SolidBrush(Color.FromArgb(30, 40, 50)), stX + 14, stY + 14);
                g.DrawString("Toplam Olay Sayısı: 17", subF, Brushes.Black, stX + 14, stY + 48);
                g.DrawString("Tuş Basma Sayısı: 6", subF, Brushes.Black, stX + 14, stY + 72);

                g.DrawLine(Pens.LightGray, stX + 14, stY + 105, stX + stW - 14, stY + 105);

                g.DrawString("En Sık Basılan Tuşlar:", boldF, new SolidBrush(Color.FromArgb(40, 50, 60)), stX + 14, stY + 120);

                var topKeys = new[]
                {
                    ("Space", 5),
                    ("W", 4),
                    ("A", 3),
                    ("S", 2),
                    ("D", 2),
                    ("Return", 1)
                };

                int ky = stY + 150;
                foreach (var k in topKeys)
                {
                    g.FillRectangle(new SolidBrush(Color.FromArgb(245, 247, 250)), stX + 14, ky, stW - 28, 26);
                    g.DrawRectangle(new Pen(Color.FromArgb(230, 233, 238)), stX + 14, ky, stW - 28, 26);
                    g.DrawString($"Tuş: {k.Item1,-8}", boldF, new SolidBrush(Color.FromArgb(33, 43, 54)), stX + 22, ky + 4);
                    g.DrawString($"{k.Item2} kez", subF, new SolidBrush(Color.FromArgb(220, 53, 69)), stX + stW - 75, ky + 4);
                    ky += 32;
                }
            }

            // 5. Alt StatusStrip
            using (var sbBrush = new SolidBrush(Color.FromArgb(240, 240, 240)))
            {
                g.FillRectangle(sbBrush, 0, h - 24, w, 24);
                g.DrawLine(Pens.LightGray, 0, h - 24, w, h - 24);
            }
            using (var sf = new Font("Segoe UI", 9))
            using (var sbf = new Font("Segoe UI", 9, FontStyle.Bold))
            {
                string infoMsg = isRecording ? "Kayıt yapılıyor... Form penceresinde klavye tuşlarına basabilirsiniz." : "Kayıt durduruldu. Başlat'a basarak devam edebilirsiniz.";
                g.DrawString(infoMsg, sf, Brushes.Black, 8, h - 19);
                g.DrawString("Toplam Kayıt: 17", sf, Brushes.DarkBlue, 440, h - 19);
                g.DrawString("Mustafa Murat Hilaloğlu (240541025) - YMH219", sbf, new SolidBrush(Color.FromArgb(40, 60, 80)), 580, h - 19);
            }
        }
    }
}
