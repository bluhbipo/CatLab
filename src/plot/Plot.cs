namespace CatLab.catlab.plot;
using System;
using System.Drawing;
using System.Windows.Forms;
using CatLab;
using System.IO;

public static class Plotting
{
    public static void Plot(double[] t, Matrix[] y)
    {
        Application.Run(new PlotForm(t, y));
    }

    private class PlotForm : Form
    {
        double[] t;
        Matrix[] y;
        Bitmap bmp;
        Random rng = new Random();
        Font axisFont = new Font("Consolas", 10);
        private int HorizontalMargin = 50;
        private int TopMargin = 25;
        double plotWidth;
        double plotHeight;

        double minX, maxX, minY, maxY;

        public PlotForm(double[] t, Matrix[] y)
        {
            this.t = t;
            this.y = y;

            Width = 500;
            Height = 500;

            bmp = new Bitmap(Width, Height);
            BackColor = PlotColors.BACKGROUND;
            Text = "Catlab Plot of "+y[0].Content.Length+" series";
            MinimumSize = new Size(240, 135);
            string root = AppDomain.CurrentDomain.BaseDirectory;

            Icon = new Icon(
                Path.Combine(root, "resources/bapycat64.ico")
            );
            

            ComputePlotGeometry();
            ComputeBounds();
            DrawPlot();

            
            
            Paint += OnPaint;
            Resize += OnResize;
        }
        
        void OnResize(object sender, EventArgs e)
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;
            
            bmp.Dispose();

            bmp = new Bitmap(ClientSize.Width, ClientSize.Height);

            HorizontalMargin = (int)(0.1d * bmp.Width);
            TopMargin = (int)(0.05d * bmp.Height);

            ComputePlotGeometry();
            ComputeBounds();
            DrawPlot();

            Invalidate();
        }

        void ComputeBounds()
        {
            minX = maxX = t[0];

            minY = double.PositiveInfinity;
            maxY = double.NegativeInfinity;

            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] < minX) minX = t[i];
                if (t[i] > maxX) maxX = t[i];
            }

            for (int j = 0; j < y.Length; j++)
            {
                var series = y[j].Content;

                for (int i = 0; i < series.Length; i++)
                {
                    double v = series[i].Real;

                    if (v < minY) minY = v;
                    if (v > maxY) maxY = v;
                }
            }
            minY = Math.Floor(minY);
            maxY = Math.Ceiling(maxY);
                
        }

        int MapX(double v)
        {
            return HorizontalMargin +
                   (int)((v - minX) / (maxX - minX) * plotWidth);
        }

        int MapY(double v)
        {
            return TopMargin +
                   (int)((1.0 - (v - minY) / (maxY - minY)) * plotHeight);
        }

        void DrawPlot()
        {
            DrawAxes();
            
            int dims = y[0].Content.Length;

            for (int k = 0; k < dims; k++)
            {
                Color c = Color.FromArgb(
                    rng.Next(50, 200),
                    rng.Next(50, 200),
                    rng.Next(50, 200)
                );

                for (int i = 1; i < Math.Min(t.Length, y.Length); i++)
                {
                    if (y[i].Content.Length <= k || y[i - 1].Content.Length <= k)
                        continue;

                    double x0 = t[i - 1];
                    double x1 = t[i];

                    double y0 = y[i - 1].Content[k].Real;
                    double y1 = y[i].Content[k].Real;

                    int xStart = MapX(x0);
                    int yStart = MapY(y0);

                    int xEnd = MapX(x1);
                    int yEnd = MapY(y1);

                    DrawLine(xStart, yStart, xEnd, yEnd, c);
                }
            }
        }
        void ComputePlotGeometry()
        {
            plotWidth = bmp.Width - 2 * HorizontalMargin;
            plotHeight = -40 + 10 * Math.Sqrt(plotWidth);
        }
        
        void DrawAxes()
        {
            using Graphics g = Graphics.FromImage(bmp);
            

            Pen axisPen = new Pen(PlotColors.DARKER, 1);
            Pen gridPen = new Pen(PlotColors.DARK, 1);

            Brush brush = new SolidBrush(PlotColors.CONTENT);
            g.FillRectangle(brush, HorizontalMargin, TopMargin, (int)plotWidth, (int)plotHeight);

            int ticks = 10;

            // vertical grid + X labels
            for (int i = 0; i <= ticks; i++)
            {
                double tVal = minX + (maxX - minX) * i / ticks;

                int x = HorizontalMargin + (int)(i * (plotWidth / ticks));

                g.DrawLine(gridPen, x, TopMargin, x, TopMargin + (int)plotHeight);

                g.DrawString(
                    tVal.ToString("0.##"),
                    axisFont,
                    Brushes.Black,
                    x + 2,
                    TopMargin+(int)plotHeight
                );
            }

            // horizontal grid + Y labels
            for (int i = 0; i <= ticks; i++)
            {
                double yVal = maxY - (maxY - minY) * i / ticks;

                int y = TopMargin + (int)(i * (plotHeight / ticks));

                g.DrawLine(gridPen, HorizontalMargin, y,
                    HorizontalMargin + (int)plotWidth, y);

                g.DrawString(
                    yVal.ToString("0.##"),
                    axisFont,
                    Brushes.Black,
                    2,
                    y - 6
                );
            }

            // axes
            g.DrawLine(axisPen,
                HorizontalMargin,
                TopMargin + (int)plotHeight,
                HorizontalMargin + (int)plotWidth,
                TopMargin + (int)plotHeight);

            g.DrawLine(axisPen,
                HorizontalMargin,
                TopMargin,
                HorizontalMargin,
                TopMargin + (int)plotHeight);

            axisPen.Dispose();
            gridPen.Dispose();
        }
        
        void DrawLine(int x0, int y0, int x1, int y1, Color c)
        {
            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);

            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;

            int err = dx - dy;

            while (true)
            {
                if (x0 >= 0 && x0 < bmp.Width && y0 >= 0 && y0 < bmp.Height)
                    bmp.SetPixel(x0, y0, c);

                if (x0 == x1 && y0 == y1) break;

                int e2 = 2 * err;

                if (e2 > -dy)
                {
                    err -= dy;
                    x0 += sx;
                }

                if (e2 < dx)
                {
                    err += dx;
                    y0 += sy;
                }
            }
        }

        void OnPaint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImageUnscaled(bmp, 0, 0);
        }
    }
}