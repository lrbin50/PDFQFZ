using System;

namespace PDFQFZ.Library
{
    internal static class PreviewPanelLayout
    {
        public static int GetCollapsedClientWidth(int previewLeft, int margin)
        {
            return Math.Max(1, previewLeft - margin);
        }

        public static bool ShouldShowPreviewPanel(int stampType, int seamStampType)
        {
            // 骑缝章预览已支持所有页/奇数页/偶数页/随意骑缝章，
            // 只要选择了任意一种骑缝章就展开预览区；seamStampType=1 表示不加骑缝章。
            return stampType != 0 || seamStampType != 1;
        }
    }
}
