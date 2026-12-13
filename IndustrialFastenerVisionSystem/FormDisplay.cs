
using IndustrialFastenerVisionSystem.Models;
using IndustrialFastenerVisionSystem.Models.Defects;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace IndustrialFastenerVisionSystem
{
    public partial class Form1
    {
        // ============================================================
        // 一、基础图像显示
        // ============================================================

        /// <summary>
        /// 将 OpenCV Mat 图像转换为 Bitmap 并显示。
        /// 自动释放 PictureBox 中原有的图像，避免内存泄漏。
        /// </summary>
        private void UpdatePictureBox(PictureBox pb, Mat mat)
        {
            if (mat == null || mat.Empty())
                return;

            pb.Image?.Dispose();
            pb.Image = BitmapConverter.ToBitmap(mat);
        }


        /// <summary>
        /// 清空所有检测结果和调试图像。
        /// </summary>
        private void ClearAllResultImages()
        {
            pictureBoxBinary.Image?.Dispose();
            pictureBoxBinary.Image = null;

            pictureBoxContour.Image?.Dispose();
            pictureBoxContour.Image = null;

            pictureBoxRotated.Image?.Dispose();
            pictureBoxRotated.Image = null;

            pictureBoxWidthProfile.Image?.Dispose();
            pictureBoxWidthProfile.Image = null;

            pictureBoxProfile.Image?.Dispose();
            pictureBoxProfile.Image = null;
        }


        // ============================================================
        // 二、高级调试页面图像更新
        // ============================================================

        /// <summary>
        /// 更新高级调试页面的图像。
        /// 包括宽度分析曲线、二值图和最大轮廓图。
        /// </summary>
        private void UpdateDebugImages(InspectionResult result)
        {
            // 1. 更新宽度分析曲线
            if (result.WidthProfile != null)
            {
                using Mat widthChart = _renderer.DrawWidthProfileChart(
                    result.WidthProfile);

                UpdatePictureBox(pictureBoxWidthProfile, widthChart);
            }

            // 2. 生成并显示二值图
            using Mat binary = _imageService.Preprocess(originalImage);

            if (binary == null || binary.Empty())
                return;

            UpdatePictureBox(pictureBoxBinary, binary);

            // 3. 提取最大轮廓及对应掩膜
            var (maxContour, objectMask, boundingRect) =
                _imageService.GetMaxContourInfo(binary);

            using (objectMask)
            {
                if (maxContour == null || objectMask.Empty())
                    return;

                // 在原始图像副本上绘制最大轮廓
                using Mat contourImage = originalImage.Clone();

                Cv2.DrawContours(
                    contourImage,
                    new[] { maxContour },
                    -1,
                    new Scalar(0, 255, 0),
                    2);

                UpdatePictureBox(pictureBoxContour, contourImage);
            }
        }


        // ============================================================
        // 三、最终检测结果图像更新
        // ============================================================

        /// <summary>
        /// 更新最终检测结果图像。
        /// 绘制尺寸标注、划痕定位框和脏污定位框。
        /// </summary>
        private void UpdateInspectionImage(InspectionResult result)
        {
            Mat displayMat = result.FinalImage;

            // 1. 绘制尺寸标注
            if (result.Dimensions != null)
            {
                var axis = _axisService.DetectCenterAxis(
                    result.FinalMask);

                displayMat = _renderer.DrawDimensions(
                    result.FinalImage,
                    result.Dimensions,
                    axis);
            }

            // 2. 判断是否存在表面缺陷
            if (result.HasSurfaceDefect ||
                (result.ShaftContaminationRects?.Count ?? 0) > 0 ||
                (result.HeadContaminationResult?.Regions.Count ?? 0) > 0)
            {
                // 创建独立副本，避免修改检测结果中的原始图像
                displayMat = displayMat.Clone();

                // 绘制螺杆划痕和头部划痕
                _renderer.DrawShaftDefects(
                    displayMat,
                    result.ShaftDefectRects);

                _renderer.DrawHeadDefects(
                    displayMat,
                    result.HeadDefectRects);

                // 绘制头部脏污
                _renderer.DrawHeadContamination(
                    displayMat,
                    result.HeadContaminationResult?.Regions
                        .Select(r => r.OriginalBoundingBox)
                        .ToList() ?? new List<OpenCvSharp.Rect>());

                // 绘制螺杆脏污
                _renderer.DrawShaftContamination(
                    displayMat,
                    result.ShaftContaminationRects);
            }

            // 显示最终检测图像
            UpdatePictureBox(pictureBoxRotated, displayMat);

            // 只释放独立创建的显示图像，不释放流水线结果图像
            if (!ReferenceEquals(displayMat, result.FinalImage))
                displayMat.Dispose();
        }


        // ============================================================
        // 四、螺杆特征曲线更新
        // ============================================================

        /// <summary>
        /// 更新螺杆特征曲线图。
        /// 同时显示螺杆轮廓数据和划痕检测区域。
        /// </summary>
        private void UpdateShaftProfileChart(InspectionResult result)
        {
            if (result.ShaftProfileData == null ||
                result.ShaftProfileData.Count == 0)
                return;

            // 绘制螺杆特征曲线
            Mat chartMat = _renderer.DrawSeparatedProfileChart(
                result.ShaftProfileData,
                result.ShaftScratchRegions);

            try
            {
                UpdatePictureBox(pictureBoxProfile, chartMat);
            }
            finally
            {
                // 释放绘图过程中创建的 Mat
                chartMat.Dispose();
            }
        }


        // ============================================================
        // 五、检测结果面板更新
        // ============================================================

        /// <summary>
        /// 更新右侧检测结果面板。
        /// 包括最终分类、中心轴角度、尺寸及各类缺陷信息。
        /// </summary>
        private void UpdateInspectionResultPanel(InspectionResult result)
        {
            // 获取划痕检测数量
            int shaftCount = result.ShaftScratchRegions?.Count ?? 0;
            int headCount = result.HeadDefectRects?.Count ?? 0;


            // --------------------------------------------------------
            // 1. 最终检测分类
            // --------------------------------------------------------

            string defectTypeText = result.GeometryDefectType switch
            {
                GeometryDefectType.Normal => "正常",
                GeometryDefectType.Lacking => "缺少螺栓头",
                GeometryDefectType.OverCoupling => "过度耦合",
                GeometryDefectType.Conflict => "检测结果冲突",
                GeometryDefectType.Scratch => "表面缺陷",
                _ => "未知检测结果"
            };

            lblFinalResult.Text = defectTypeText;
            lblInspectionStatusBar.Text = $"最近检测：{defectTypeText}";

            // 根据检测结果设置显示颜色
            switch (result.GeometryDefectType)
            {
                case GeometryDefectType.Normal:
                    lblFinalResult.ForeColor = Color.DarkGreen;
                    lblFinalResult.BackColor = Color.FromArgb(220, 245, 225);
                    break;

                case GeometryDefectType.Scratch:
                case GeometryDefectType.Lacking:
                case GeometryDefectType.OverCoupling:
                case GeometryDefectType.Conflict:
                    lblFinalResult.ForeColor = Color.DarkRed;
                    lblFinalResult.BackColor = Color.FromArgb(255, 215, 215);
                    break;

                default:
                    lblFinalResult.ForeColor = Color.Gray;
                    lblFinalResult.BackColor = Color.WhiteSmoke;
                    break;
            }


            // --------------------------------------------------------
            // 2. 中心轴角度
            // --------------------------------------------------------

            lblCenterAxis.Text =
                $"中心轴角度：{result.CenterAxisAngle:F3}°";


            // --------------------------------------------------------
            // 3. 几何测量结果
            // --------------------------------------------------------

            if (result.Dimensions != null)
            {
                var dims = result.Dimensions;

                lblDimensions.Text =
                    $"总长度：{dims.TotalLengthPx:F1} px\n" +
                    $"头部宽度：{(dims.HasValidHeadMeasurement ? $"{dims.HeadWidthPx:F1} px" : "N/A")}\n" +
                    $"螺杆直径：{dims.ShaftWidthPx:F1} px\n" +
                    $"螺杆长度：{dims.ShaftLengthPx:F1} px";
            }
            else
            {
                lblDimensions.Text = "尺寸测量失败";
            }


            // --------------------------------------------------------
            // 4. 几何缺陷检测结果
            // --------------------------------------------------------

            bool lackingDetected =
                result.LackingResult?.Success == true &&
                result.LackingResult.IsLacking;

            bool overCouplingDetected =
                result.OverCouplingResult?.Success == true &&
                result.OverCouplingResult.IsOverCoupling;

            if (lackingDetected || overCouplingDetected)
            {
                lblGeometryResult.Text = "几何缺陷：发现异常";
                lblGeometryResult.ForeColor = Color.DarkRed;
            }
            else if (result.LackingResult?.Success == true &&
                     result.OverCouplingResult?.Success == true)
            {
                lblGeometryResult.Text = "几何缺陷：未发现";
                lblGeometryResult.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblGeometryResult.Text = "几何缺陷：检测失败";
                lblGeometryResult.ForeColor = Color.Gray;
            }


            // --------------------------------------------------------
            // 5. 螺杆划痕检测结果
            // --------------------------------------------------------

            lblShaftDefect.Text = shaftCount > 0
                ? $"螺杆划痕：发现 {shaftCount} 处"
                : "螺杆划痕：未发现";

            lblShaftDefect.ForeColor = shaftCount > 0
                ? Color.DarkRed
                : Color.DarkGreen;


            // --------------------------------------------------------
            // 6. 头部划痕检测结果
            // --------------------------------------------------------

            lblHeadDefect.Text = headCount > 0
                ? $"头部划痕：发现 {headCount} 处"
                : "头部划痕：未发现";

            lblHeadDefect.ForeColor = headCount > 0
                ? Color.DarkRed
                : Color.DarkGreen;


            // --------------------------------------------------------
            // 7. 螺杆脏污检测结果
            // --------------------------------------------------------

            int contaminationCount =
                result.ShaftContaminationRegions?.Count ?? 0;

            lblShaftContamination.Text = contaminationCount > 0
                ? $"螺杆脏污：发现 {contaminationCount} 处"
                : "螺杆脏污：未发现";

            lblShaftContamination.ForeColor = contaminationCount > 0
                ? Color.DarkRed
                : Color.DarkGreen;


            // --------------------------------------------------------
            // 8. 头部脏污检测结果
            // --------------------------------------------------------

            int headContaminationCount =
                result.HeadContaminationResult?.Regions.Count ?? 0;

            lblHeadContamination.Text = headContaminationCount > 0
                ? $"头部脏污：发现 {headContaminationCount} 处"
                : "头部脏污：未发现";

            lblHeadContamination.ForeColor = headContaminationCount > 0
                ? Color.DarkRed
                : Color.DarkGreen;
        }


        // ============================================================
        // 六、PLC 通信界面显示
        // ============================================================

        /// <summary>
        /// 向 PLC 通信日志窗口追加一条带时间戳的日志。
        /// </summary>
        private void AddCommunicationLog(string message)
        {
            string log = $"[{DateTime.Now:HH:mm:ss}] {message}";

            rtbCommunicationLog.AppendText(log + Environment.NewLine);

            // 自动滚动到最新日志
            rtbCommunicationLog.SelectionStart =
                rtbCommunicationLog.TextLength;

            rtbCommunicationLog.ScrollToCaret();
        }


        /// <summary>
        /// 根据 PLC 寄存器地址和值，返回对应的中文状态描述。
        /// </summary>
        private string GetPlcRegisterDescription(int address, ushort value)
        {
            switch (address)
            {
                // 地址 0：检测完成信号
                case 0:
                    return value == 1 ? "检测完成" : "未完成";

                // 地址 1：总体检测结果
                case 1:
                    return value switch
                    {
                        0 => "无结果",
                        1 => "检测正常",
                        2 => "存在缺陷",
                        _ => "未知结果"
                    };

                // 地址 2：具体缺陷类型
                case 2:
                    return value switch
                    {
                        0 => "无缺陷",
                        1 => "缺少螺栓头",
                        2 => "过度耦合",
                        3 => "表面划痕",
                        4 => "表面脏污",
                        5 => "划痕和脏污",
                        6 => "几何缺陷与表面缺陷",
                        _ => "未知结果"
                    };

                default:
                    return "未知寄存器";
            }
        }


        /// <summary>
        /// 更新 PLC 寄存器表格中的数值、描述和更新时间。
        /// </summary>
        private void UpdatePlcRegisterDisplay(ushort[] values)
        {
            int count = Math.Min(
                values.Length,
                dgvPlcRegisters.Rows.Count);

            for (int i = 0; i < count; i++)
            {
                // 更新寄存器当前值
                dgvPlcRegisters.Rows[i].Cells["colValue"].Value = values[i];

                // 更新寄存器状态描述
                dgvPlcRegisters.Rows[i].Cells["colDescription"].Value =
                    GetPlcRegisterDescription(i, values[i]);

                // 更新最后读取时间
                dgvPlcRegisters.Rows[i].Cells["colUpdateTime"].Value =
                    DateTime.Now.ToString("HH:mm:ss");
            }
        }


        // ============================================================
        // 七、历史检测记录显示与交互
        // ============================================================

        /// <summary>
        /// 从数据库读取历史检测记录并绑定到表格。
        /// </summary>
        private void LoadHistoryRecords()
        {
            try
            {
                // 获取全部历史检测记录
                var records = _databaseService.GetAllRecords();

                // 绑定数据源
                dgvHistoryRecords.AutoGenerateColumns = false;
                dgvHistoryRecords.DataSource = null;
                dgvHistoryRecords.DataSource = records;

                // 设置表格字体
                dgvHistoryRecords.Font = new Font("微软雅黑", 9F);

                // 设置表头字体
                dgvHistoryRecords.ColumnHeadersDefaultCellStyle.Font =
                    new Font("微软雅黑", 9F, FontStyle.Bold);

                // 设置表头高度
                dgvHistoryRecords.ColumnHeadersHeight = 45;

                // 设置表头和数据居中显示
                dgvHistoryRecords.ColumnHeadersDefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dgvHistoryRecords.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                // 更新窗体标题中的历史记录数量
                Text = $"工业紧固件视觉检测系统 v1.0 - 历史记录：{records.Count} 条";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"读取历史检测记录失败：{ex.Message}",
                    "数据库错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// 根据历史记录的检测分类设置表格行颜色。
        /// </summary>
        private void dgvHistoryRecords_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            // 忽略表头
            if (e.RowIndex < 0)
                return;

            // 获取当前行对应的检测记录
            var record = dgvHistoryRecords.Rows[e.RowIndex]
                .DataBoundItem as InspectionRecord;

            if (record == null)
                return;

            Color backColor;
            Color foreColor = Color.Black;

            // 根据检测分类设置背景颜色
            switch (record.GeometryDefectType)
            {
                case "Normal":
                    backColor = Color.FromArgb(220, 245, 225);
                    break;

                case "Lacking":
                    backColor = Color.FromArgb(255, 235, 205);
                    break;

                case "OverCoupling":
                case "Scratch":
                    backColor = Color.FromArgb(255, 215, 215);
                    break;

                case "Conflict":
                    backColor = Color.FromArgb(235, 220, 250);
                    break;

                default:
                    backColor = Color.FromArgb(235, 235, 235);
                    break;
            }

            e.CellStyle.BackColor = backColor;
            e.CellStyle.ForeColor = foreColor;
        }


        /// <summary>
        /// 双击历史记录时显示检测详情，并尝试打开对应的原始图片。
        /// </summary>
        private void dgvHistoryRecords_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            // 忽略表头双击
            if (e.RowIndex < 0)
                return;

            // 获取当前选中的检测记录
            var record = dgvHistoryRecords.Rows[e.RowIndex]
                .DataBoundItem as InspectionRecord;

            if (record == null)
                return;

            // 将检测结果转换为中文
            string defectType = record.GeometryDefectType switch
            {
                "Normal" => "正常",
                "Lacking" => "缺少螺栓头",
                "OverCoupling" => "过度耦合",
                "Conflict" => "检测结果冲突",
                _ => "未知"
            };

            // 整理检测记录详情
            string info =
                $"记录编号：{record.Id}\n" +
                $"图片名称：{record.ImageName}\n" +
                $"检测时间：{record.InspectionTime:yyyy-MM-dd HH:mm:ss}\n" +
                $"检测结果：{defectType}\n\n" +
                $"中心轴倾角：{record.CenterAxisAngle:F3}°\n" +
                $"工件总长度：{record.TotalLengthPx:F1} px\n" +
                $"头部宽度：{(record.HasValidHeadMeasurement ? $"{record.HeadWidthPx:F1} px" : "无效 / N/A")}\n" +
                $"螺杆直径：{record.ShaftWidthPx:F1} px\n" +
                $"螺杆长度：{record.ShaftLengthPx:F1} px\n\n" +
                $"缺少螺栓头：{(record.IsLacking ? "是" : "否")}\n" +
                $"过度耦合：{(record.IsOverCoupling ? "是" : "否")}";

            MessageBox.Show(
                info,
                "历史检测记录详情",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // 检查原始图片路径是否有效
            if (string.IsNullOrWhiteSpace(record.ImagePath) ||
                !System.IO.File.Exists(record.ImagePath))
            {
                MessageBox.Show(
                    "原始图片不存在或图片路径无效！",
                    "图片读取提示",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // 使用系统默认图片查看器打开原始图片
            try
            {
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = record.ImagePath,
                        UseShellExecute = true
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开原始图片失败：{ex.Message}");
            }
        }
    }
}
