using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace PDFQFZ
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
#if PDFIUM_ONLY
            // Costura.Fody 把 PdfiumViewer.dll 内嵌后，Assembly.Location 为空字符串。
            // PdfiumViewer.NativeMethods 的静态构造会调用 Path.GetDirectoryName(Location)，
            // 从而抛出 ArgumentException("路径的形式不合法")。
            // 在第一次触碰 PdfiumViewer 前注册解析器，显式给出随程序分发的原生库路径。
            PdfiumViewer.PdfiumResolver.Resolve += (sender, e) =>
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string nativeDir = System.IO.Path.Combine(
                    baseDir, IntPtr.Size == 4 ? "x86" : "x64");
                string dll = System.IO.Path.Combine(nativeDir, "pdfium.dll");
                if (System.IO.File.Exists(dll))
                {
                    e.PdfiumFileName = dll;
                }
            };
#endif
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1(args));
        }
    }
}
