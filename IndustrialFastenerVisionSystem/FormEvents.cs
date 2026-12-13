using IndustrialFastenerVisionSystem.Models;
using IndustrialFastenerVisionSystem.Models.Defects;
using OpenCvSharp;
using System.Net;

namespace IndustrialFastenerVisionSystem
{
    public partial class Form1 : Form
    {
        // ============================================================
        // 一、图像加载
        // ============================================================

        /// <summary>
        /// 加载待检测的紧固件图像。
        /// </summary>
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "图像文件|*.jpg;*.jpeg;*.png;*.bmp;*.tif;*.tiff"
            };

            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            // 释放上一张图像，避免内存占用
            originalImage?.Dispose();

            // 保存图像完整路径
            currentImagePath = openFileDialog.FileName;

            // 读取图像
            originalImage = Cv2.ImRead(currentImagePath);

            if (originalImage.Empty())
            {
                MessageBox.Show("图片读取失败！");
                return;
            }

            // 显示原始图像并清空之前的检测结果
            UpdatePictureBox(pictureBox1, originalImage);
            ClearAllResultImages();
        }


        // ============================================================
        // 二、自动检测流程
        // ============================================================

        /// <summary>
        /// 执行完整的自动视觉检测流程。
        /// 包括图像处理、结果显示、PLC 通信和数据库保存。
        /// </summary>
        private void ExecuteInspection()
        {
            // 检查是否已经加载图像
            if (originalImage == null || originalImage.Empty())
            {
                MessageBox.Show("请先加载图片！");
                return;
            }

            // 更新系统状态
            lblSystemStatusBar.Text = "系统状态：正在检测";
            lblSystemStatusBar.ForeColor = Color.DarkOrange;

            // 执行自动检测流水线
            var result = _inspectionService.RunAutoPipeline(originalImage);

            // 检测失败时终止后续流程
            if (!result.Success)
            {
                MessageBox.Show($"自动检测失败：{result.ErrorMessage}");

                lblSystemStatusBar.Text = "系统状态：检测失败";
                lblSystemStatusBar.ForeColor = Color.Red;

                return;
            }

            // 检测完成，恢复系统状态
            lblSystemStatusBar.Text = "系统状态：就绪";
            lblSystemStatusBar.ForeColor = Color.Green;

            // 更新内部旋转图像和掩膜
            rotatedImage?.Dispose();
            rotatedMask?.Dispose();

            rotatedImage = result.FinalImage;
            rotatedMask = result.FinalMask;

            // 更新高级调试页面
            UpdateDebugImages(result);

            // 更新最终检测结果图像
            UpdateInspectionImage(result);

            // 更新螺杆特征曲线
            UpdateShaftProfileChart(result);

            // 更新右侧检测结果面板
            UpdateInspectionResultPanel(result);

            // 将检测结果发送给 PLC
            SendInspectionResultToPlc(result);

            // 保存检测记录到数据库
            SaveInspectionRecord(result);
        }


        /// <summary>
        /// 手动触发全自动检测。
        /// </summary>
        private void btnAutoRotate_Click(object sender, EventArgs e)
        {
            ExecuteInspection();
        }


        // ============================================================
        // 三、窗体初始化事件
        // ============================================================

        /// <summary>
        /// 窗体加载完成后初始化历史检测记录。
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadHistoryRecords();
        }


        /// <summary>
        /// 更新底部日期和时间显示。
        /// </summary>
        private void timerStatusClock_Tick(object sender, EventArgs e)
        {
            lblDateTimeBar.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }


        // ============================================================
        // 四、PLC 通信管理
        // ============================================================

        /// <summary>
        /// 连接 PLC，并启动自动寄存器监控。
        /// </summary>
        private async void btnPlcConnect_Click(object sender, EventArgs e)
        {
            // 获取 PLC 连接参数
            string ipAddress = txtPlcIp.Text.Trim();

            if (!IPAddress.TryParse(ipAddress, out _))
            {
                MessageBox.Show("请输入正确的 PLC IP 地址！");
                return;
            }

            if (!int.TryParse(txtPlcPort.Text.Trim(), out int port)
                || port < 1 || port > 65535)
            {
                MessageBox.Show("请输入正确的 TCP 端口！");
                return;
            }

            if (!byte.TryParse(txtPlcSlaveId.Text.Trim(), out byte slaveId)
                || slaveId < 1 || slaveId > 247)
            {
                MessageBox.Show("从站 ID 必须在 1~247 之间！");
                return;
            }

            // 更新连接界面状态
            btnPlcConnect.Enabled = false;

            lblPlcConnectionStatus.Text = "正在连接...";
            lblPlcConnectionStatus.ForeColor = Color.DarkOrange;

            AddCommunicationLog($"正在连接 PLC：{ipAddress}:{port}");

            try
            {
                bool connected = await _plcService.ConnectAsync(ipAddress, port);

                if (connected)
                {
                    // 保存从站 ID
                    _plcSlaveId = slaveId;

                    // 更新连接状态
                    lblPlcConnectionStatus.Text = "已连接";
                    lblPlcConnectionStatus.ForeColor = Color.Green;

                    lblPlcStatusBar.Text = "PLC：已连接";
                    lblPlcStatusBar.ForeColor = Color.Green;

                    btnPlcConnect.Enabled = false;
                    btnPlcDisconnect.Enabled = true;

                    // 启动自动寄存器监控
                    timerPlcMonitor.Start();

                    AddCommunicationLog(
                        $"PLC 连接成功，从站 ID：{_plcSlaveId}");
                }
                else
                {
                    // 连接失败，恢复按钮状态
                    lblPlcConnectionStatus.Text = "连接失败";
                    lblPlcConnectionStatus.ForeColor = Color.Red;

                    lblPlcStatusBar.Text = "PLC：未连接";
                    lblPlcStatusBar.ForeColor = Color.Gray;

                    btnPlcConnect.Enabled = true;
                    btnPlcDisconnect.Enabled = false;

                    AddCommunicationLog(
                        "PLC 连接失败，请检查 IP、端口及服务端状态。");
                }
            }
            catch (Exception ex)
            {
                lblPlcConnectionStatus.Text = "连接异常";
                lblPlcConnectionStatus.ForeColor = Color.Red;

                btnPlcConnect.Enabled = true;
                btnPlcDisconnect.Enabled = false;

                AddCommunicationLog($"PLC 连接异常：{ex.Message}");
            }
        }


        /// <summary>
        /// 断开 PLC 连接，并停止自动寄存器监控。
        /// </summary>
        private void btnPlcDisconnect_Click(object sender, EventArgs e)
        {
            // 停止自动监控
            timerPlcMonitor.Stop();

            // 断开通信连接
            _plcService.Disconnect();

            // 更新界面状态
            lblPlcConnectionStatus.Text = "未连接";
            lblPlcConnectionStatus.ForeColor = Color.Gray;

            lblPlcStatusBar.Text = "PLC：未连接";
            lblPlcStatusBar.ForeColor = Color.Gray;

            btnPlcConnect.Enabled = true;
            btnPlcDisconnect.Enabled = false;

            AddCommunicationLog("PLC 已断开连接。");
        }


        /// <summary>
        /// 手动读取 PLC 保持寄存器。
        /// </summary>
        private void btnReadPlcRegisters_Click(object sender, EventArgs e)
        {
            if (!_plcService.IsConnected)
            {
                MessageBox.Show("请先连接 PLC！");
                return;
            }

            try
            {
                // 从地址 0 开始，读取 3 个保持寄存器
                ushort[] values = _plcService.ReadHoldingRegisters(
                    _plcSlaveId,
                    0,
                    3);

                // 更新寄存器数据显示
                UpdatePlcRegisterDisplay(values);

                AddCommunicationLog(
                    "成功读取 PLC 保持寄存器：地址 0~2。");
            }
            catch (Exception ex)
            {
                AddCommunicationLog($"读取 PLC 寄存器失败：{ex.Message}");

                MessageBox.Show(
                    $"读取 PLC 寄存器失败：\n{ex.Message}",
                    "通信错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// PLC 自动监控定时器。
        /// 定期读取寄存器并更新通信状态。
        /// </summary>
        private void timerPlcMonitor_Tick(object sender, EventArgs e)
        {
            if (!_plcService.IsConnected)
                return;

            try
            {
                // 读取地址 0~2 的保持寄存器
                ushort[] values = _plcService.ReadHoldingRegisters(
                    _plcSlaveId,
                    0,
                    3);

                // 更新寄存器数据显示
                UpdatePlcRegisterDisplay(values);

                // 读取成功，允许下次异常重新记录日志
                _plcReadErrorLogged = false;
            }
            catch (Exception ex)
            {
                // 避免定时器持续失败时重复写入相同日志
                if (!_plcReadErrorLogged)
                {
                    AddCommunicationLog($"PLC 自动读取失败：{ex.Message}");
                    _plcReadErrorLogged = true;
                }
            }
        }


        // ============================================================
        // 五、PLC 检测结果处理
        // ============================================================

        /// <summary>
        /// 根据视觉检测结果生成 PLC 缺陷类型编码。
        ///
        /// 0：正常
        /// 1：缺少螺栓头
        /// 2：过度耦合
        /// 3：划痕
        /// 4：脏污
        /// 5：划痕与脏污同时存在
        /// 6：几何缺陷与表面缺陷同时存在
        /// </summary>
        private ushort GetPlcDefectType(InspectionResult result)
        {
            // 判断是否存在几何缺陷
            bool hasGeometryDefect =
                result.GeometryDefectType == GeometryDefectType.Lacking ||
                result.GeometryDefectType == GeometryDefectType.OverCoupling;

            // 判断是否存在划痕
            bool hasScratch =
                (result.ShaftScratchRegions?.Count ?? 0) > 0 ||
                (result.HeadDefectRects?.Count ?? 0) > 0;

            // 判断是否存在脏污
            bool hasContamination =
                (result.ShaftContaminationRegions?.Count ?? 0) > 0 ||
                (result.HeadContaminationResult?.Regions?.Count ?? 0) > 0;

            // 几何缺陷与表面缺陷同时存在
            if (hasGeometryDefect && (hasScratch || hasContamination))
                return 6;

            // 划痕和脏污同时存在
            if (hasScratch && hasContamination)
                return 5;

            // 单独存在几何缺陷
            if (result.GeometryDefectType == GeometryDefectType.Lacking)
                return 1;

            if (result.GeometryDefectType == GeometryDefectType.OverCoupling)
                return 2;

            // 单独存在表面缺陷
            if (hasScratch)
                return 3;

            if (hasContamination)
                return 4;

            // 没有检测到缺陷
            return 0;
        }


        /// <summary>
        /// 将视觉检测结果写入 PLC 寄存器。
        ///
        /// 寄存器 0：检测完成信号
        /// 寄存器 1：总体检测结果
        /// 寄存器 2：缺陷类型编码
        /// </summary>
        private void SendInspectionResultToPlc(InspectionResult result)
        {
            if (!_plcService.IsConnected)
            {
                AddCommunicationLog("PLC 未连接，无法发送检测结果。");
                return;
            }

            try
            {
                // 先复位检测完成信号
                _plcService.WriteSingleRegister(_plcSlaveId, 0, 0);

                // 判断总体检测结果：1 正常，2 存在缺陷
                ushort inspectionStatus = result.HasSurfaceDefect ||
                                          result.GeometryDefectType == GeometryDefectType.Lacking ||
                                          result.GeometryDefectType == GeometryDefectType.OverCoupling
                    ? (ushort)2
                    : (ushort)1;

                // 获取缺陷类型编码
                ushort defectType = GetPlcDefectType(result);

                // 写入总体检测结果和缺陷类型
                _plcService.WriteMultipleRegisters(
                    _plcSlaveId,
                    1,
                    new ushort[] { inspectionStatus, defectType }
                );

                // 数据写入完成后，置位检测完成信号
                _plcService.WriteSingleRegister(_plcSlaveId, 0, 1);

                AddCommunicationLog(
                    $"检测结果已发送 PLC：结果={inspectionStatus}，缺陷类型={defectType}。");
            }
            catch (Exception ex)
            {
                AddCommunicationLog($"发送检测结果失败：{ex.Message}");
            }
        }


        // ============================================================
        // 六、数据库记录保存
        // ============================================================

        /// <summary>
        /// 将本次检测结果保存到数据库，并刷新历史记录。
        /// </summary>
        private void SaveInspectionRecord(InspectionResult result)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(currentImagePath))
                    throw new InvalidOperationException("当前图片路径不存在！");

                var dims = result.Dimensions;

                // 构建检测记录
                var record = new InspectionRecord
                {
                    ImageName = Path.GetFileName(currentImagePath),
                    ImagePath = currentImagePath,
                    InspectionTime = DateTime.Now,

                    GeometryDefectType = result.GeometryDefectType.ToString(),
                    CenterAxisAngle = result.CenterAxisAngle,

                    TotalLengthPx = dims?.TotalLengthPx ?? 0,
                    HeadWidthPx = dims?.HeadWidthPx ?? 0,
                    ShaftWidthPx = dims?.ShaftWidthPx ?? 0,
                    ShaftLengthPx = dims?.ShaftLengthPx ?? 0,

                    HasValidHeadMeasurement =
                        dims != null && dims.HasValidHeadMeasurement,

                    IsLacking = result.LackingResult?.Success == true &&
                                result.LackingResult.IsLacking,

                    IsOverCoupling = result.OverCouplingResult?.Success == true &&
                                     result.OverCouplingResult.IsOverCoupling
                };

                // 写入数据库
                long recordId = _databaseService.InsertRecord(record);

                // 更新数据库状态
                lblDatabaseStatus.Text = $"保存成功，记录编号：{recordId}";
                lblDatabaseStatus.ForeColor = Color.DarkGreen;
                lblDatabaseStatus.BackColor = Color.FromArgb(220, 245, 225);

                // 刷新历史检测记录
                LoadHistoryRecords();
            }
            catch (Exception ex)
            {
                // 更新数据库保存失败状态
                lblDatabaseStatus.Text = $"保存失败：{ex.Message}";
                lblDatabaseStatus.ForeColor = Color.DarkRed;
                lblDatabaseStatus.BackColor = Color.FromArgb(255, 215, 215);
            }
        }
    }
}
