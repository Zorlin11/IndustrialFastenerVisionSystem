using IndustrialFastenerVisionSystem.Models;
using IndustrialFastenerVisionSystem.Models.Defects;
using OpenCvSharp;
using Point = OpenCvSharp.Point;

namespace IndustrialFastenerVisionSystem.Renderers
{
    /// <summary>
    /// 图像绘制服务。
    /// 负责检测轮廓、中心轴、尺寸信息、特征曲线以及缺陷定位框的可视化。
    /// </summary>
    public class ImageRenderer
    {
        // ==================== 轮廓与中心轴绘制 ====================

        /// <summary>
        /// 绘制工件最大轮廓、最小外接旋转矩形和中心点。
        /// </summary>
        public Mat DrawContour(
            Mat originalImage,
            OpenCvSharp.Point[] contour,
            RotatedRect rect,
            OpenCvSharp.Point center)
        {
            if (originalImage == null || contour == null)
                return null;

            Mat result = originalImage.Clone();

            // 绘制最大轮廓
            Cv2.DrawContours(
                result,
                new[] { contour },
                -1,
                Scalar.LimeGreen,
                2);

            // 绘制最小外接旋转矩形
            Point2f[] vertices = rect.Points();

            for (int i = 0; i < 4; i++)
            {
                Cv2.Line(
                    result,
                    (OpenCvSharp.Point)vertices[i],
                    (OpenCvSharp.Point)vertices[(i + 1) % 4],
                    Scalar.Red,
                    2);
            }

            // 绘制中心点
            Cv2.Circle(
                result,
                center,
                5,
                Scalar.Blue,
                -1);

            return result;
        }


        // ==================== 尺寸与中心轴绘制 ====================

        /// <summary>
        /// 在图像上绘制中心轴。
        /// </summary>
        /// <param name="image">输入图像。</param>
        /// <param name="dims">尺寸测量结果。</param>
        /// <param name="axis">中心轴检测结果。</param>
        /// <returns>绘制后的图像。</returns>
        public Mat DrawDimensions(
            Mat image,
            DimensionResult dims,
            CenterAxisResult axis = null)
        {
            if (image == null || dims == null)
                return image;

            Mat result = image.Clone();

            // 绘制中心轴
            if (axis != null)
            {
                Cv2.Line(
                    result,
                    axis.StartPoint,
                    axis.EndPoint,
                    Scalar.Cyan,
                    2,
                    LineTypes.AntiAlias);
            }

            return result;
        }


        // ==================== 螺杆特征波形图 ====================

        /// <summary>
        /// 绘制螺杆三项特征的综合波形图。
        /// 包含平均灰度、标准差和梯度三条曲线。
        /// </summary>
        public Mat DrawShaftProfileChart(
            List<ShaftRowFeature> features)
        {
            const int width = 1000;
            const int height = 600;
            const int margin = 60;

            // 创建深灰色画布
            Mat chart = new Mat(
                height,
                width,
                MatType.CV_8UC3,
                new Scalar(30, 30, 30));

            if (features == null || features.Count == 0)
                return chart;

            int plotWidth = width - margin * 2;
            int plotHeight = height - margin * 2;

            // 获取三项特征的最大值
            double maxMean = features.Max(f => f.Mean);
            double maxStdDev = features.Max(f => f.StdDev);
            double maxGradient = features.Max(f => f.Gradient);

            // 使用统一的纵轴范围
            double globalMax = Math.Max(
                maxMean,
                Math.Max(maxStdDev, maxGradient));

            double globalMin = 0;

            if (globalMax - globalMin < 1)
                globalMax = globalMin + 1;

            // 绘制坐标轴
            Scalar axisColor = new Scalar(150, 150, 150);
            Scalar gridColor = new Scalar(60, 60, 60);

            Cv2.Line(
                chart,
                new Point(margin, margin),
                new Point(margin, height - margin),
                axisColor,
                2);

            Cv2.Line(
                chart,
                new Point(margin, height - margin),
                new Point(width - margin, height - margin),
                axisColor,
                2);

            // 绘制横向网格线和纵轴刻度
            for (int i = 1; i <= 5; i++)
            {
                int y = height - margin - (i * plotHeight / 5);

                Cv2.Line(
                    chart,
                    new Point(margin, y),
                    new Point(width - margin, y),
                    gridColor,
                    1);

                double value = globalMin +
                    (globalMax - globalMin) * i / 5;

                Cv2.PutText(
                    chart,
                    value.ToString("F0"),
                    new Point(margin - 40, y + 5),
                    HersheyFonts.HersheySimplex,
                    0.5,
                    axisColor,
                    1);
            }

            // 绘制图例
            Cv2.PutText(
                chart,
                "Mean (Blue)",
                new Point(width - 250, 30),
                HersheyFonts.HersheySimplex,
                0.6,
                Scalar.DodgerBlue,
                2);

            Cv2.PutText(
                chart,
                "StdDev (Green)",
                new Point(width - 250, 60),
                HersheyFonts.HersheySimplex,
                0.6,
                Scalar.LimeGreen,
                2);

            Cv2.PutText(
                chart,
                "Gradient (Yellow)",
                new Point(width - 250, 90),
                HersheyFonts.HersheySimplex,
                0.6,
                Scalar.Yellow,
                2);

            // 绘制三项特征曲线
            for (int i = 0; i < features.Count - 1; i++)
            {
                int x1 = margin +
                    (int)((double)i / features.Count * plotWidth);

                int x2 = margin +
                    (int)((double)(i + 1) / features.Count * plotWidth);

                // 平均灰度曲线坐标
                int y1Mean = height - margin -
                    (int)((features[i].Mean - globalMin) /
                    (globalMax - globalMin) * plotHeight);

                int y2Mean = height - margin -
                    (int)((features[i + 1].Mean - globalMin) /
                    (globalMax - globalMin) * plotHeight);

                // 标准差曲线坐标
                int y1Std = height - margin -
                    (int)((features[i].StdDev - globalMin) /
                    (globalMax - globalMin) * plotHeight);

                int y2Std = height - margin -
                    (int)((features[i + 1].StdDev - globalMin) /
                    (globalMax - globalMin) * plotHeight);

                // 梯度曲线坐标
                int y1Gradient = height - margin -
                    (int)((features[i].Gradient - globalMin) /
                    (globalMax - globalMin) * plotHeight);

                int y2Gradient = height - margin -
                    (int)((features[i + 1].Gradient - globalMin) /
                    (globalMax - globalMin) * plotHeight);

                // 绘制三条曲线
                Cv2.Line(
                    chart,
                    new Point(x1, y1Mean),
                    new Point(x2, y2Mean),
                    Scalar.DodgerBlue,
                    2,
                    LineTypes.AntiAlias);

                Cv2.Line(
                    chart,
                    new Point(x1, y1Std),
                    new Point(x2, y2Std),
                    Scalar.LimeGreen,
                    2,
                    LineTypes.AntiAlias);

                Cv2.Line(
                    chart,
                    new Point(x1, y1Gradient),
                    new Point(x2, y2Gradient),
                    Scalar.Yellow,
                    2,
                    LineTypes.AntiAlias);
            }

            return chart;
        }


        /// <summary>
        /// 绘制上下分离的三条特征曲线，并高亮异常区域。
        /// </summary>
        /// <param name="features">螺杆逐行特征数据。</param>
        /// <param name="anomalies">异常区域的起止 Y 坐标。</param>
        public Mat DrawSeparatedProfileChart(
            List<ShaftRowFeature> features,
            List<(int StartY, int EndY)>? anomalies = null)
        {
            const int width = 900;
            const int height = 750;

            // 创建深灰色画布
            Mat chart = new Mat(
                height,
                width,
                MatType.CV_8UC3,
                new Scalar(30, 30, 30));

            if (features == null || features.Count == 0)
                return chart;

            // 图表布局参数
            const int plotHeight = 200;
            const int marginLeft = 60;
            const int marginRight = 30;

            int plotWidth = width - marginLeft - marginRight;

            // 提取三项特征数据
            var meanData = features.Select(f => f.Mean).ToArray();
            var stdDevData = features.Select(f => f.StdDev).ToArray();
            var gradientData = features.Select(f => f.Gradient).ToArray();

            // 绘制三张独立的特征图
            DrawSingleChart(
                chart,
                meanData,
                30,
                plotHeight,
                plotWidth,
                marginLeft,
                "Mean Gray",
                Scalar.DodgerBlue);

            DrawSingleChart(
                chart,
                stdDevData,
                290,
                plotHeight,
                plotWidth,
                marginLeft,
                "StdDev",
                Scalar.LimeGreen);

            DrawSingleChart(
                chart,
                gradientData,
                550,
                plotHeight,
                plotWidth,
                marginLeft,
                "Gradient",
                Scalar.Yellow);

            // 绘制异常区域
            if (anomalies != null && anomalies.Count > 0)
            {
                int baseY = features[0].Y;

                foreach (var (startY, endY) in anomalies)
                {
                    // 将图像 Y 坐标转换为特征数组索引
                    int startIndex = startY - baseY;
                    int endIndex = endY - baseY;

                    if (startIndex >= 0 && endIndex < features.Count)
                    {
                        int x1 = marginLeft +
                            (int)((double)startIndex / features.Count * plotWidth);

                        int x2 = marginLeft +
                            (int)((double)endIndex / features.Count * plotWidth);

                        // 在三张特征图上标记异常位置
                        for (int i = 0; i < 3; i++)
                        {
                            int topOffset = 30 + i * 260;

                            Cv2.Rectangle(
                                chart,
                                new Point(x1, topOffset),
                                new Point(x2, topOffset + plotHeight),
                                new Scalar(0, 0, 255),
                                1);
                        }
                    }
                }
            }

            return chart;
        }


        /// <summary>
        /// 绘制单条特征曲线及其坐标轴。
        /// </summary>
        private void DrawSingleChart(
            Mat canvas,
            double[] data,
            int offsetY,
            int plotHeight,
            int plotWidth,
            int marginLeft,
            string title,
            Scalar color)
        {
            // 1. 获取数据范围
            double maxValue = data.Max();
            double minValue = data.Min();

            if (maxValue - minValue < 1)
                maxValue = minValue + 1;

            // 2. 绘制背景框和网格
            Scalar gridColor = new Scalar(60, 60, 60);

            Cv2.Rectangle(
                canvas,
                new Point(marginLeft, offsetY),
                new Point(marginLeft + plotWidth, offsetY + plotHeight),
                gridColor,
                1);

            // 绘制辅助刻度线
            for (int i = 1; i <= 3; i++)
            {
                int y = offsetY + (plotHeight * i / 4);

                Cv2.Line(
                    canvas,
                    new Point(marginLeft, y),
                    new Point(marginLeft + plotWidth, y),
                    gridColor,
                    1);
            }

            // 3. 绘制标题和最大值标注
            Cv2.PutText(
                canvas,
                title,
                new Point(marginLeft, offsetY - 10),
                HersheyFonts.HersheySimplex,
                0.6,
                color,
                2);

            Cv2.PutText(
                canvas,
                $"Max: {maxValue:F1}",
                new Point(marginLeft + plotWidth - 80, offsetY + 15),
                HersheyFonts.HersheySimplex,
                0.4,
                color,
                1);

            // 4. 绘制特征折线
            for (int i = 0; i < data.Length - 1; i++)
            {
                int x1 = marginLeft +
                    (int)((double)i / data.Length * plotWidth);

                int x2 = marginLeft +
                    (int)((double)(i + 1) / data.Length * plotWidth);

                // 数据值越大，屏幕坐标越靠上
                int y1 = offsetY + plotHeight -
                    (int)((data[i] - minValue) /
                    (maxValue - minValue) * plotHeight);

                int y2 = offsetY + plotHeight -
                    (int)((data[i + 1] - minValue) /
                    (maxValue - minValue) * plotHeight);

                Cv2.Line(
                    canvas,
                    new Point(x1, y1),
                    new Point(x2, y2),
                    color,
                    2,
                    LineTypes.AntiAlias);
            }
        }


        // ==================== 螺杆划痕绘制 ====================

        /// <summary>
        /// 绘制螺杆划痕定位框。
        /// </summary>
        public void DrawShaftDefects(
            Mat image,
            List<Rect> defectRects)
        {
            if (image == null || image.Empty() ||
                defectRects == null || defectRects.Count == 0)
            {
                return;
            }

            foreach (var rect in defectRects)
            {
                // 绘制红色缺陷框
                Cv2.Rectangle(
                    image,
                    rect,
                    Scalar.Red,
                    2);

                // 绘制缺陷标签
                Cv2.PutText(
                    image,
                    "Shaft Scratch",
                    new Point(
                        rect.X,
                        Math.Max(rect.Y - 8, 20)),
                    HersheyFonts.HersheySimplex,
                    0.5,
                    Scalar.Red,
                    1);
            }
        }


        // ==================== 头部划痕绘制 ====================

        /// <summary>
        /// 绘制螺栓头部划痕定位框。
        /// </summary>
        public void DrawHeadDefects(
            Mat image,
            List<Rect> defectRects)
        {
            if (image == null || image.Empty() ||
                defectRects == null || defectRects.Count == 0)
            {
                return;
            }

            foreach (var rect in defectRects)
            {
                // 向外扩展 5 像素，避免框过于贴近缺陷边缘
                Rect paddedRect = new Rect(
                    rect.X - 5,
                    rect.Y - 5,
                    rect.Width + 10,
                    rect.Height + 10);

                // 绘制红色缺陷框
                Cv2.Rectangle(
                    image,
                    paddedRect,
                    Scalar.Red,
                    2);

                // 绘制缺陷标签
                Cv2.PutText(
                    image,
                    "Head Scratch",
                    new Point(
                        rect.X,
                        Math.Max(rect.Y - 8, 20)),
                    HersheyFonts.HersheySimplex,
                    0.5,
                    Scalar.Red,
                    1);
            }
        }


        // ==================== 螺杆脏污绘制 ====================

        /// <summary>
        /// 绘制螺杆脏污定位框。
        /// </summary>
        public void DrawShaftContamination(
            Mat image,
            List<Rect> contaminationRects)
        {
            if (image == null || image.Empty() ||
                contaminationRects == null ||
                contaminationRects.Count == 0)
            {
                return;
            }

            System.Diagnostics.Debug.WriteLine(
                $"DrawShaftContamination 收到定位框：{contaminationRects.Count}");

            foreach (var rect in contaminationRects)
            {
                // 绘制橙黄色定位框
                Cv2.Rectangle(
                    image,
                    rect,
                    new Scalar(0, 165, 255),
                    2);

                // 绘制缺陷标签
                Cv2.PutText(
                    image,
                    "Shaft Contamination",
                    new Point(
                        rect.X,
                        Math.Max(rect.Y - 8, 20)),
                    HersheyFonts.HersheySimplex,
                    0.5,
                    new Scalar(0, 165, 255),
                    1);
            }
        }


        // ==================== 头部脏污绘制 ====================

        /// <summary>
        /// 绘制螺栓头部脏污定位框。
        /// </summary>
        public void DrawHeadContamination(
            Mat image,
            List<Rect> contaminationRects)
        {
            if (image == null || image.Empty() ||
                contaminationRects == null ||
                contaminationRects.Count == 0)
            {
                return;
            }

            foreach (var rect in contaminationRects)
            {
                // 向外扩展 3 像素
                Rect paddedRect = new Rect(
                    rect.X - 3,
                    rect.Y - 3,
                    rect.Width + 6,
                    rect.Height + 6);

                // 使用黄色定位框，与头部划痕区分
                Cv2.Rectangle(
                    image,
                    paddedRect,
                    new Scalar(0, 255, 255),
                    2);

                // 绘制缺陷标签
                Cv2.PutText(
                    image,
                    "Head Contamination",
                    new Point(
                        rect.X,
                        Math.Max(rect.Y - 8, 20)),
                    HersheyFonts.HersheySimplex,
                    0.5,
                    new Scalar(0, 255, 255),
                    1);
            }
        }


        // ==================== 工件宽度变化曲线 ====================

        /// <summary>
        /// 绘制整个工件的单边宽度变化曲线。
        /// 横向表示工件长度，纵向表示工件宽度。
        /// 根据头部方向调整曲线的横向显示顺序。
        /// </summary>
        public Mat DrawWidthProfileChart(WidthProfile profile)
        {
            const int width = 1000;
            const int height = 600;

            const int marginLeft = 90;
            const int marginRight = 45;
            const int marginTop = 65;
            const int marginBottom = 75;

            // 创建浅色画布
            Mat chart = new Mat(
                height,
                width,
                MatType.CV_8UC3,
                new Scalar(250, 250, 250));

            var widths = profile.RowWidths;

            if (widths == null || widths.Count < 2)
                return chart;

            // 获取有效宽度数据
            var validWidths = widths
                .Where(w => w > 0)
                .ToList();

            if (validWidths.Count < 2)
                return chart;

            double maxWidth = validWidths.Max();

            if (maxWidth <= 0)
                return chart;

            // 判断头部位于原始数据的哪一端
            int checkCount = Math.Max(1, widths.Count / 5);

            double firstAverage = widths
                .Take(checkCount)
                .Where(w => w > 0)
                .DefaultIfEmpty(0)
                .Average();

            double lastAverage = widths
                .Skip(widths.Count - checkCount)
                .Where(w => w > 0)
                .DefaultIfEmpty(0)
                .Average();

            bool headAtTop = firstAverage > lastAverage;

            // 计算绘图区尺寸
            int plotWidth = width - marginLeft - marginRight;
            int plotHeight = height - marginTop - marginBottom;

            int right = width - marginRight;
            int bottom = height - marginBottom;

            // 绘制绘图区背景
            Cv2.Rectangle(
                chart,
                new Point(marginLeft, marginTop),
                new Point(right, bottom),
                Scalar.White,
                -1);

            // 绘制坐标网格和刻度
            for (int i = 0; i <= 5; i++)
            {
                int x = marginLeft + i * plotWidth / 5;
                int y = bottom - i * plotHeight / 5;

                double rowValue = i * (widths.Count - 1) / 5.0;
                double widthValue = i * maxWidth / 5.0;

                // 垂直网格线
                Cv2.Line(
                    chart,
                    new Point(x, marginTop),
                    new Point(x, bottom),
                    new Scalar(230, 230, 230),
                    1);

                // 水平网格线
                Cv2.Line(
                    chart,
                    new Point(marginLeft, y),
                    new Point(right, y),
                    new Scalar(230, 230, 230),
                    1);

                // 横轴刻度
                Cv2.PutText(
                    chart,
                    $"{rowValue:F0}",
                    new Point(x - 12, bottom + 25),
                    HersheyFonts.HersheySimplex,
                    0.45,
                    new Scalar(70, 70, 70),
                    1);

                // 纵轴刻度
                Cv2.PutText(
                    chart,
                    $"{widthValue:F0}",
                    new Point(45, y + 5),
                    HersheyFonts.HersheySimplex,
                    0.45,
                    new Scalar(70, 70, 70),
                    1);
            }

            // 绘制坐标轴
            Cv2.Line(
                chart,
                new Point(marginLeft, marginTop),
                new Point(marginLeft, bottom),
                new Scalar(60, 60, 60),
                2);

            Cv2.Line(
                chart,
                new Point(marginLeft, bottom),
                new Point(right, bottom),
                new Scalar(60, 60, 60),
                2);

            // 绘制单边宽度曲线
            List<Point> segment = new();

            for (int i = 0; i < widths.Count; i++)
            {
                // 遇到无效行时结束当前曲线段
                if (widths[i] <= 0)
                {
                    if (segment.Count >= 2)
                    {
                        Cv2.Polylines(
                            chart,
                            new[] { segment.ToArray() },
                            false,
                            new Scalar(210, 105, 30),
                            2,
                            LineTypes.AntiAlias);
                    }

                    segment.Clear();
                    continue;
                }

                // 根据头部方向调整横向显示顺序
                int displayIndex = headAtTop
                    ? i
                    : widths.Count - 1 - i;

                int x = marginLeft +
                    (int)(displayIndex / (double)(widths.Count - 1) * plotWidth);

                int y = bottom -
                    (int)(widths[i] / maxWidth * plotHeight);

                segment.Add(new Point(x, y));
            }

            // 绘制最后一段有效曲线
            if (segment.Count >= 2)
            {
                Cv2.Polylines(
                    chart,
                    new[] { segment.ToArray() },
                    false,
                    new Scalar(210, 105, 30),
                    2,
                    LineTypes.AntiAlias);
            }

            // 绘制图表标题
            Cv2.PutText(
                chart,
                "Bolt Width Profile",
                new Point(370, 35),
                HersheyFonts.HersheySimplex,
                0.8,
                new Scalar(35, 35, 35),
                2);

            // 绘制横轴标题
            Cv2.PutText(
                chart,
                "Image Row (Y)",
                new Point(440, height - 18),
                HersheyFonts.HersheySimplex,
                0.55,
                new Scalar(50, 50, 50),
                1);

            // 绘制纵轴标题
            Cv2.PutText(
                chart,
                "Width (px)",
                new Point(15, 20),
                HersheyFonts.HersheySimplex,
                0.45,
                new Scalar(50, 50, 50),
                1);

            return chart;
        }
    }
}
