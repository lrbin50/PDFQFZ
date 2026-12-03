using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace PDFQFZ.Library
{
    /// <summary>
    /// 预览区工具按钮的矢量图标。图标只用于预览控件，不参与实际盖章输出。
    /// </summary>
    internal static class PreviewToolIcons
    {
        private const int IconSize = 16;

        public static Image CreateZoomIn()
        {
            return Draw(delegate(Graphics g, Pen pen)
            {
                DrawMagnifier(g, pen);
                g.DrawLine(pen, 4f, 6.5f, 7f, 6.5f);
                g.DrawLine(pen, 5.5f, 5f, 5.5f, 8f);
            });
        }

        public static Image CreateZoomOut()
        {
            return Draw(delegate(Graphics g, Pen pen)
            {
                DrawMagnifier(g, pen);
                g.DrawLine(pen, 4f, 6.5f, 7f, 6.5f);
            });
        }

        public static Image CreateFit()
        {
            return Draw(delegate(Graphics g, Pen pen)
            {
                // 四个角的直角括号
                g.DrawLine(pen, 2f, 5f, 2f, 2f);
                g.DrawLine(pen, 2f, 2f, 5f, 2f);
                g.DrawLine(pen, 11f, 2f, 14f, 2f);
                g.DrawLine(pen, 14f, 2f, 14f, 5f);
                g.DrawLine(pen, 2f, 11f, 2f, 14f);
                g.DrawLine(pen, 2f, 14f, 5f, 14f);
                g.DrawLine(pen, 11f, 14f, 14f, 14f);
                g.DrawLine(pen, 14f, 14f, 14f, 11f);
                // 中间的小页面
                g.DrawRectangle(pen, 5.5f, 5.5f, 5f, 5f);
            });
        }

        public static Image CreatePan()
        {
            return Draw(delegate(Graphics g, Pen pen)
            {
                g.DrawLine(pen, 8f, 1.8f, 8f, 14.2f);
                g.DrawLine(pen, 1.8f, 8f, 14.2f, 8f);
                g.DrawLine(pen, 8f, 1.8f, 6.2f, 3.6f);
                g.DrawLine(pen, 8f, 1.8f, 9.8f, 3.6f);
                g.DrawLine(pen, 8f, 14.2f, 6.2f, 12.4f);
                g.DrawLine(pen, 8f, 14.2f, 9.8f, 12.4f);
                g.DrawLine(pen, 1.8f, 8f, 3.6f, 6.2f);
                g.DrawLine(pen, 1.8f, 8f, 3.6f, 9.8f);
                g.DrawLine(pen, 14.2f, 8f, 12.4f, 6.2f);
                g.DrawLine(pen, 14.2f, 8f, 12.4f, 9.8f);
            });
        }

        private static void DrawMagnifier(Graphics g, Pen pen)
        {
            g.DrawEllipse(pen, 2f, 2f, 6.5f, 6.5f);
            g.DrawLine(pen, 7.4f, 7.4f, 13.5f, 13.5f);
        }

        private static Image Draw(Action<Graphics, Pen> drawAction)
        {
            Bitmap bitmap = new Bitmap(IconSize, IconSize);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (Pen pen = new Pen(Color.FromArgb(70, 70, 70), 1.3f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    drawAction(g, pen);
                }
            }
            return bitmap;
        }
    }
}
