using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace PDFQFZ.Library
{
    /// <summary>
    /// 骑缝章预览切片结果。坐标/尺寸均为 PDF 页面 point 单位（原点左下）。
    /// Image 的所有权归调用方，用完后需 Dispose。
    /// </summary>
    internal sealed class SeamStampSlice
    {
        public Bitmap Image { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
    }

    /// <summary>
    /// 仅用于预览：复刻 PDFWatermark 中骑缝章的页列表、切图分配、旋转与定位算法，
    /// 使预览效果与实际盖章输出保持一致。不改动任何实际盖章逻辑。
    /// </summary>
    internal static class SeamStampPreviewCalculator
    {
        /// <summary>
        /// 构建参与骑缝章的页码列表（1-based）。
        /// qfzType: 0=所有页, 1=不加, 2=单页(奇数), 3=双页(偶数)。
        /// </summary>
        public static List<int> BuildSeamPages(int pageCount, int qfzType)
        {
            List<int> pages = new List<int>();
            if (pageCount <= 0 || qfzType == 1)
            {
                return pages;
            }

            if (qfzType == 2)
            {
                for (int i = 1; i <= pageCount; i += 2)
                {
                    pages.Add(i);
                }
                return pages;
            }

            if (qfzType == 3)
            {
                for (int i = 2; i <= pageCount; i += 2)
                {
                    pages.Add(i);
                }
                return pages;
            }

            for (int i = 1; i <= pageCount; i++)
            {
                pages.Add(i);
            }
            return pages;
        }

        /// <summary>
        /// 计算当前页对应的骑缝章切片及摆放位置。
        /// processedStamp 为已处理（白透明/透明度/旋转）的完整印章图。
        /// </summary>
        public static SeamStampSlice GetSlice(
            Bitmap processedStamp, float xzbl,
            IList<int> seamPages, int currentPage,
            int maxfgs, int wzType, int wz,
            int sizeMm, float pageWidth, float pageHeight)
        {
            if (processedStamp == null || seamPages == null || seamPages.Count <= 1)
            {
                return null;
            }

            int pageCount = seamPages.Count;
            int max = maxfgs < 1 ? 1 : maxfgs;
            int ss = pageCount / max + 1;
            int sy = pageCount - ss * max / 2;
            int sys = sy / ss;
            int syy = sy % ss;
            int pp = max / 2 + sys;
            int startIndex = 0;
            Bitmap slice = null;
            Bitmap[] pieces = null;

            try
            {
                for (int i = 0; i < ss; i++)
                {
                    int tmp = pp;
                    if (i < syy)
                    {
                        tmp++;
                    }
                    if (tmp < 1)
                    {
                        continue;
                    }

                    pieces = SplitImage(processedStamp, tmp);
                    for (int y = 0; y < tmp; y++)
                    {
                        int pageIndex = startIndex + y;
                        if (pageIndex >= pageCount)
                        {
                            break;
                        }
                        if (seamPages[pageIndex] != currentPage)
                        {
                            continue;
                        }

                        slice = new Bitmap(pieces[y]);
                        break;
                    }

                    if (pieces != null)
                    {
                        foreach (Bitmap piece in pieces)
                        {
                            if (piece != null)
                            {
                                piece.Dispose();
                            }
                        }
                        pieces = null;
                    }

                    if (slice != null)
                    {
                        break;
                    }

                    startIndex += tmp;
                }

                if (slice == null)
                {
                    return null;
                }

                // 骑缝章位于上/下时，切片需旋转 90 度（与实际盖章一致）
                if (wzType == 0 || wzType == 1)
                {
                    Bitmap rotated = Rotate90(slice);
                    slice.Dispose();
                    slice = rotated;
                }

                float sfbl = (100f * sizeMm * xzbl * 72f) / (25.4f * processedStamp.Width);
                float imageW = slice.Width * sfbl / 100f;
                float imageH = slice.Height * sfbl / 100f;
                if (imageW > pageWidth)
                {
                    imageW = pageWidth;
                }
                if (imageH > pageHeight)
                {
                    imageH = pageHeight;
                }

                float xPos = 0f;
                float yPos = 0f;
                if (wzType == 3) // 右
                {
                    xPos = pageWidth - imageW;
                    yPos = (pageHeight - imageH) * (100 - wz) / 100f;
                }
                else if (wzType == 2) // 左
                {
                    xPos = 0f;
                    yPos = (pageHeight - imageH) * (100 - wz) / 100f;
                }
                else if (wzType == 1) // 下
                {
                    xPos = (pageWidth - imageW) * wz / 100f;
                    yPos = 0f;
                }
                else // 上
                {
                    xPos = (pageWidth - imageW) * wz / 100f;
                    yPos = pageHeight - imageH;
                }

                return new SeamStampSlice
                {
                    Image = slice,
                    X = xPos,
                    Y = yPos,
                    Width = imageW,
                    Height = imageH
                };
            }
            catch
            {
                if (slice != null)
                {
                    slice.Dispose();
                }
                return null;
            }
            finally
            {
                if (pieces != null)
                {
                    foreach (Bitmap piece in pieces)
                    {
                        if (piece != null)
                        {
                            piece.Dispose();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 复刻 Form1.subImages：第一片占 1/3 宽，其余平分，自右向左切分。
        /// </summary>
        private static Bitmap[] SplitImage(Bitmap img, int n)
        {
            Bitmap[] result = new Bitmap[n];
            int height = img.Height;
            int width = img.Width;
            int firstWidth = width / 3;
            int restWidth = (width - firstWidth) / n;
            int remainWidth = width;

            for (int i = 0; i < n; i++)
            {
                int sliceWidth;
                if (i == n - 1)
                {
                    sliceWidth = remainWidth;
                }
                else if (i == 0)
                {
                    sliceWidth = firstWidth;
                }
                else
                {
                    sliceWidth = restWidth;
                }

                Bitmap piece = new Bitmap(Math.Max(1, sliceWidth), Math.Max(1, height));
                using (Graphics g = Graphics.FromImage(piece))
                {
                    g.DrawImage(
                        img,
                        new Rectangle(0, 0, piece.Width, piece.Height),
                        new Rectangle(width - remainWidth, 0, sliceWidth, height),
                        GraphicsUnit.Pixel);
                }
                result[i] = piece;
                remainWidth -= sliceWidth;
            }
            return result;
        }

        private static Bitmap Rotate90(Bitmap src)
        {
            Bitmap dst = new Bitmap(Math.Max(1, src.Height), Math.Max(1, src.Width));
            using (Graphics g = Graphics.FromImage(dst))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.TranslateTransform(dst.Width / 2f, dst.Height / 2f);
                g.RotateTransform(90);
                g.DrawImage(src, -src.Width / 2f, -src.Height / 2f, src.Width, src.Height);
            }
            return dst;
        }
    }
}
