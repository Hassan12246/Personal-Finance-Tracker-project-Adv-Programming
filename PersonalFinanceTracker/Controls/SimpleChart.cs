using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PersonalFinanceTracker.Controls
{
    public enum ChartType { Bar, Pie, Line }

    public class SimpleChart : UserControl
    {
        private readonly Color[] _palette =
        {
            Color.FromArgb(79, 70, 229),
            Color.FromArgb(16, 185, 129),
            Color.FromArgb(244, 114, 22),
            Color.FromArgb(225, 29, 72),
            Color.FromArgb(14, 165, 233),
            Color.FromArgb(168, 85, 247),
            Color.FromArgb(234, 179, 8),
            Color.FromArgb(20, 184, 166)
        };

        public string Title { get; set; } = "Chart";
        public ChartType Type { get; set; } = ChartType.Bar;
        public Color AccentColor { get; set; } = Color.FromArgb(79, 70, 229);
        public Dictionary<string, double> Data { get; set; } = new Dictionary<string, double>();

        public SimpleChart()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            Padding = new Padding(10);
        }

        public void SetData(string title, ChartType type, Dictionary<string, double> data)
        {
            Title = title;
            Type = type;
            Data = data ?? new Dictionary<string, double>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (var titleFont = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold))
            using (var titleBrush = new SolidBrush(Color.FromArgb(31, 41, 55)))
                g.DrawString(Title, titleFont, titleBrush, 12, 10);

            using (var accent = new SolidBrush(AccentColor))
                g.FillRectangle(accent, 12, 30, 34, 3);

            if (Data == null || Data.Count == 0)
            {
                using (var f = new Font("Segoe UI", 9f))
                    g.DrawString("No data to display", f, Brushes.Gray, 14, 44);
                return;
            }

            if (Type == ChartType.Bar) DrawBars(g);
            else if (Type == ChartType.Pie) DrawPie(g);
            else DrawLine(g);
        }

        private void DrawBars(Graphics g)
        {
            int top = 48, bottom = Height - 42, left = 52, right = Width - 18;
            int plotHeight = bottom - top, plotWidth = right - left;
            if (plotHeight <= 0 || plotWidth <= 0) return;

            double max = 0;
            foreach (var v in Data.Values) if (v > max) max = v;
            if (max <= 0) max = 1;

            using (var axis = new Pen(Color.FromArgb(214, 219, 226)))
            {
                g.DrawLine(axis, left, top, left, bottom);
                g.DrawLine(axis, left, bottom, right, bottom);
            }

            int count = Data.Count;
            float slot = (float)plotWidth / count;
            float barWidth = Math.Min(slot * 0.6f, 70f);
            int i = 0;

            using (var labelFont = new Font("Segoe UI", 8f))
            using (var valueFont = new Font("Segoe UI", 8f, FontStyle.Bold))
            {
                foreach (var pair in Data)
                {
                    float barHeight = (float)(pair.Value / max) * (plotHeight - 12);
                    float x = left + i * slot + (slot - barWidth) / 2f;
                    float y = bottom - barHeight;

                    using (var brush = new LinearGradientBrush(
                        new RectangleF(x, y, barWidth, barHeight <= 0 ? 1 : barHeight),
                        _palette[i % _palette.Length],
                        ControlPaint.Light(_palette[i % _palette.Length]),
                        LinearGradientMode.Vertical))
                        g.FillRectangle(brush, x, y, barWidth, barHeight);

                    string valueText = FormatShort(pair.Value);
                    SizeF vs = g.MeasureString(valueText, valueFont);
                    g.DrawString(valueText, valueFont, Brushes.DimGray, x + barWidth / 2f - vs.Width / 2f, y - vs.Height - 1);

                    SizeF ls = g.MeasureString(pair.Key, labelFont);
                    g.DrawString(pair.Key, labelFont, Brushes.Black, x + barWidth / 2f - ls.Width / 2f, bottom + 4);
                    i++;
                }
            }
        }

        private void DrawPie(Graphics g)
        {
            double total = 0;
            foreach (var v in Data.Values) total += v;
            if (total <= 0) return;

            int top = 48;
            int size = Math.Min(Width - 170, Height - top - 18);
            if (size < 20) size = 20;
            var rect = new Rectangle(20, top, size, size);

            float start = 0f;
            int i = 0;
            int legendX = rect.Right + 18, legendY = top;

            using (var legendFont = new Font("Segoe UI", 8.5f))
            {
                foreach (var pair in Data)
                {
                    float sweep = (float)(pair.Value / total) * 360f;
                    Color color = _palette[i % _palette.Length];
                    using (var brush = new SolidBrush(color))
                        g.FillPie(brush, rect, start, sweep);
                    g.DrawPie(Pens.White, rect, start, sweep);

                    using (var lb = new SolidBrush(color))
                        g.FillRectangle(lb, legendX, legendY, 11, 11);
                    double pct = pair.Value / total * 100.0;
                    g.DrawString(pair.Key + "  " + pct.ToString("0") + "%", legendFont, Brushes.Black, legendX + 16, legendY - 2);

                    start += sweep;
                    legendY += 21;
                    i++;
                }
            }
        }

        private void DrawLine(Graphics g)
        {
            int top = 50, bottom = Height - 42, left = 56, right = Width - 20;
            int plotHeight = bottom - top, plotWidth = right - left;
            if (plotHeight <= 0 || plotWidth <= 0) return;

            double max = double.MinValue, min = double.MaxValue;
            foreach (var v in Data.Values)
            {
                if (v > max) max = v;
                if (v < min) min = v;
            }
            if (min > 0) min = 0;
            if (max < 0) max = 0;
            if (Math.Abs(max - min) < 0.0001) max = min + 1;

            using (var axis = new Pen(Color.FromArgb(214, 219, 226)))
            {
                g.DrawLine(axis, left, top, left, bottom);
                g.DrawLine(axis, left, bottom, right, bottom);
            }

            int count = Data.Count;
            var points = new List<PointF>();
            var keys = new List<string>(Data.Keys);
            float stepX = count > 1 ? (float)plotWidth / (count - 1) : 0f;

            for (int i = 0; i < count; i++)
            {
                double value = Data[keys[i]];
                float ratio = (float)((value - min) / (max - min));
                float x = left + (count > 1 ? i * stepX : plotWidth / 2f);
                float y = bottom - ratio * plotHeight;
                points.Add(new PointF(x, y));
            }

            using (var linePen = new Pen(AccentColor, 2.5f))
            {
                linePen.LineJoin = LineJoin.Round;
                if (points.Count > 1)
                    g.DrawLines(linePen, points.ToArray());
            }

            using (var labelFont = new Font("Segoe UI", 7.5f))
            using (var valueFont = new Font("Segoe UI", 7.5f, FontStyle.Bold))
            using (var pointBrush = new SolidBrush(AccentColor))
            {
                for (int i = 0; i < points.Count; i++)
                {
                    var p = points[i];
                    g.FillEllipse(pointBrush, p.X - 4, p.Y - 4, 8, 8);
                    g.FillEllipse(Brushes.White, p.X - 1.5f, p.Y - 1.5f, 3, 3);

                    string vt = FormatShort(Data[keys[i]]);
                    SizeF vs = g.MeasureString(vt, valueFont);
                    g.DrawString(vt, valueFont, Brushes.DimGray, p.X - vs.Width / 2f, p.Y - vs.Height - 6);

                    SizeF ls = g.MeasureString(keys[i], labelFont);
                    g.DrawString(keys[i], labelFont, Brushes.Black, p.X - ls.Width / 2f, bottom + 4);
                }
            }
        }

        private static string FormatShort(double value)
        {
            double abs = Math.Abs(value);
            if (abs >= 1000000) return (value / 1000000.0).ToString("0.#") + "M";
            if (abs >= 1000) return (value / 1000.0).ToString("0.#") + "k";
            return value.ToString("0.##");
        }
    }
}
