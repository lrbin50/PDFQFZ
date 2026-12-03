#if PDFIUM_ONLY
using System;
using System.Drawing;
using PdfiumViewer;

namespace O2S.Components.PDFRender4NET
{
    /// <summary>
    /// PdfiumOnly 构建时的兼容层：用 PdfiumViewer 提供与 O2S PDFFile 相同的调用接口。
    /// Form1.cs 无需改动；此文件仅在 /p:PdfiumOnly=true 时编译。
    /// </summary>
    internal sealed class PDFFile : IDisposable
    {
        private readonly PdfiumViewer.PdfDocument _document;

        private PDFFile(PdfiumViewer.PdfDocument document)
        {
            _document = document;
        }

        public static PDFFile Open(string path)
        {
            return new PDFFile(PdfiumViewer.PdfDocument.Load(path));
        }

        public int PageCount
        {
            get { return _document.PageCount; }
        }

        public Bitmap GetPageImage(int pageIndex, int dpi)
        {
            var size = _document.PageSizes[pageIndex];
            int width = (int)Math.Ceiling(size.Width * dpi / 72f);
            int height = (int)Math.Ceiling(size.Height * dpi / 72f);
            if (width < 1) width = 1;
            if (height < 1) height = 1;

            using (Image image = _document.Render(
                pageIndex, width, height, dpi, dpi, PdfRenderFlags.Annotations))
            {
                return new Bitmap(image);
            }
        }

        public void Dispose()
        {
            if (_document != null)
            {
                _document.Dispose();
            }
        }
    }
}
#endif
