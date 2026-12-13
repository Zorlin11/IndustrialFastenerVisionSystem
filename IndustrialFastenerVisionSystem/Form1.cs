using IndustrialFastenerVisionSystem.Renderers;
using IndustrialFastenerVisionSystem.Services;
using OpenCvSharp;

namespace IndustrialFastenerVisionSystem
{
    public partial class Form1 : Form
    {
        // 注入服务层
        private readonly ImageProcessService _imageService = new ImageProcessService();
        private readonly InspectionService _inspectionService = new InspectionService();
        private readonly ImageRenderer _renderer = new ImageRenderer();
        private readonly CenterAxisService _axisService = new CenterAxisService();
        private readonly DatabaseService _databaseService;

        private readonly PlcCommunicationService _plcService = new();
        private byte _plcSlaveId = 1;

        // 全局状态变量（只保留核心的图片）
        private Mat? originalImage;
        private Mat? binaryImage;
        private Mat? rotatedImage;
        private Mat? rotatedMask;

        // 当前加载图片的完整路径
        private string currentImagePath;


        public Form1()
        {
            InitializeComponent();

            lblDateTimeBar.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            lblPlcStatusBar.Text = "PLC：未连接";
            lblPlcStatusBar.ForeColor = Color.Gray;

            // 初始化数据库
            _databaseService = new DatabaseService();
            _databaseService.InitializeDatabase();

            btnPlcDisconnect.Enabled = false;

            lblPlcConnectionStatus.Text = "未连接";
            lblPlcConnectionStatus.ForeColor = Color.Gray;

            InitializePlcRegisterGrid();
        }

        private void InitializePlcRegisterGrid()
        {
            string[] functions =
            {
                "检测完成信号",
                "检测结果",
                "缺陷类型"
            };

            string[] descriptions =
            {
                "0：未完成，1：检测完成",
                "0：无结果，1：正常，2：存在缺陷",
                "0：无缺陷，1：缺少螺栓头，2：过度耦合，3：划痕，4：脏污"
            };

            dgvPlcRegisters.Rows.Clear();

            for (int i = 0; i < functions.Length; i++)
            {
                dgvPlcRegisters.Rows.Add(
                    i,
                    functions[i],
                    0,
                    descriptions[i],
                    "--"
                );
            }
        }

        // 退出时释放内存
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 断开 PLC 连接并释放通信资源
            timerPlcMonitor.Stop();
            _plcService.Dispose();

            originalImage?.Dispose();
            binaryImage?.Dispose();
            rotatedImage?.Dispose();
            rotatedMask?.Dispose();

            base.OnFormClosing(e);
        }

        private bool _plcReadErrorLogged = false;

    }
}