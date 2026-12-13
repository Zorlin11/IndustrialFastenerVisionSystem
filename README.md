# Industrial Fastener Vision System

<div align="center">

**基于传统机器视觉的工业紧固件检测系统**

<p>
  <img src="https://img.shields.io/badge/C%23-.NET%2010-blue" alt=".NET 10">
  <img src="https://img.shields.io/badge/WinForms-Desktop%20Application-purple" alt="WinForms">
  <img src="https://img.shields.io/badge/OpenCvSharp-4.13-green" alt="OpenCvSharp">
  <img src="https://img.shields.io/badge/Database-SQLite-lightgrey" alt="SQLite">
  <img src="https://img.shields.io/badge/Communication-Modbus%20TCP-orange" alt="Modbus TCP">
</p>

</div>

---

## 项目简介

Industrial Fastener Vision System 是一个基于 C#、WinForms 和 OpenCvSharp 开发的工业紧固件机器视觉检测系统。

项目以螺栓类工件为检测对象，采用传统数字图像处理与计算机视觉算法，实现工件定位、姿态校正、几何尺寸测量以及表面缺陷检测。

系统将图像处理算法、检测业务逻辑、结果可视化、SQLite 数据存储和 Modbus TCP 通信进行模块化整合，形成一套完整的桌面端视觉检测软件。

**项目技术路线：传统机器视觉，不依赖深度学习模型。**

> 当前阶段使用本地测试图像进行算法开发与验证，尚未接入真实工业相机及实际生产线。

## 技术栈

| 技术 | 应用 |
|:---|:---|
| C# | 核心开发语言 |
| .NET 10 | 应用程序框架 |
| WinForms | 桌面软件界面 |
| OpenCvSharp 4.13 | 图像处理与视觉算法 |
| SQLite | 检测历史数据存储 |
| Dapper | 数据库访问 |
| Modbus TCP | PLC 通信 |
| Visual Studio | 开发工具 |

## 核心功能

### 1. 图像预处理与工件定位

- 灰度化与高斯滤波
- 固定阈值二值化
- 形态学闭运算
- 最大外部轮廓提取
- 工件外接矩形定位
- 工件区域掩膜生成

### 2. 工件姿态校正

- 基于工件轮廓进行初步旋转校正
- 自动识别工件头部与螺杆方向
- 统一工件头尾朝向
- 基于螺杆宽度分布提取中心轴采样点
- 使用最小二乘法拟合工件中心轴
- 根据中心轴进行二次角度校正

### 3. 几何尺寸测量

通过工件轮廓和逐行宽度分析，提取以下几何参数：

- 工件总长度
- 头部宽度
- 螺杆宽度
- 螺杆长度
- 头部与螺杆分界位置
- 中心轴倾斜角度及拟合误差

### 4. 几何缺陷检测

| 检测类型 | 检测内容 |
|:---|:---|
| 正常工件 | 正常几何结构判断 |
| 缺头缺陷 | 基于头部与螺杆宽度比例进行判断 |
| 过度耦合 | 基于螺杆及两端区域宽度比例进行判断 |
| 冲突状态 | 几何检测结果冲突判断 |

### 5. 表面缺陷检测

**螺杆划痕检测**

- 基于背景估计与残差分析提取异常区域
- 结合局部统计特征分析亮度异常
- 利用梯度特征和区域连续性筛选候选缺陷

**头部划痕检测**

- 独立提取头部区域进行分析
- 基于背景残差提取异常区域
- 排除边缘和反光区域干扰
- 根据面积、长宽比等特征筛选候选缺陷

**螺杆脏污检测**

- 基于螺杆区域的多种特征曲线进行分析
- 利用局部异常变化识别脏污区域
- 结合区域连续性及位置特征进行筛选

**头部脏污检测**

- 将头部分为不同表面区域进行分析
- 针对不同表面采用独立阈值策略
- 结合动态阈值与形态学处理提取脏污候选区域

### 6. 检测结果可视化

- 检测结果图像显示
- 工件轮廓与中心轴绘制
- 几何尺寸标注
- 划痕及脏污区域定位框
- 螺杆宽度变化曲线
- 螺杆特征分析波形
- 高级调试界面

### 7. 数据库管理

- SQLite 检测记录存储
- Dapper 数据访问
- 检测时间与图像信息记录
- 几何检测结果及尺寸数据保存
- 历史检测记录查询

### 8. PLC 通信

基于 Modbus TCP 实现 PLC 通信模块：

- PLC 连接与断开
- 保持寄存器读取
- 单寄存器写入
- 多寄存器写入
- 检测结果数据交互基础

目前已完成通信模块的基础开发与模拟测试，尚未进行真实 PLC 及生产线联调。

## 项目运行截图

### 1. 系统主界面

展示系统整体布局，包括检测结果、检测操作、历史记录及运行状态等。

![系统主界面](docs/images/main-interface.png)

### 2. 工件检测效果

展示正常工件检测及几何缺陷检测效果。

| 正常工件检测 | 过度耦合检测 |
|:---:|:---:|
| ![正常工件检测](docs/images/normal-inspection.png) | ![过度耦合检测](docs/images/over-coupling.png) |

| 缺少螺栓头检测 |
|:---:|
| ![缺少螺栓头检测](docs/images/lacking-head.png) |

### 3. 表面缺陷检测效果

展示系统对螺栓头部及螺杆表面异常的检测能力。

| 头部划痕检测 | 螺杆脏污检测 |
|:---:|:---:|
| ![头部划痕检测](docs/images/head-scratch.png) | ![螺杆脏污检测](docs/images/shaft-contamination.png) |

| 头部脏污检测 |
|:---:|
| ![头部脏污检测](docs/images/head-contamination.png) |

### 4. 高级调试界面

展示图像预处理、轮廓分析、宽度统计及螺杆轮廓波形等调试信息。

![高级调试界面](docs/images/advanced-debug.png)

## 系统检测流程

```mermaid
flowchart TD
    A["输入工件图像"] --> B["图像预处理"]
    B --> C["工件轮廓提取与定位"]
    C --> D["初步姿态校正"]
    D --> E["头尾方向统一"]
    E --> F["中心轴提取与拟合"]
    F --> G["二次角度校正"]
    G --> H["几何尺寸测量"]
    H --> I["缺陷检测"]
    I --> J["检测结果综合处理"]
    J --> K["结果可视化"]
    J --> L["SQLite 历史记录"]
    J --> M["PLC 通信接口"]

    I --> N["几何缺陷检测"]
    I --> O["表面缺陷检测"]
```

## 项目架构

项目采用模块化组织方式，将图像处理、检测算法、数据模型、业务服务及界面显示进行分离。

```text
IndustrialFastenerVisionSystem/
│
├── IndustrialFastenerVisionSystem.slnx
│
└── IndustrialFastenerVisionSystem/
    │
    ├── Algorithms/       # 几何及表面缺陷检测算法
    │
    ├── Models/           # 检测结果与数据模型
    │
    ├── Renderers/        # 检测结果与分析图像绘制
    │
    ├── Services/         # 图像处理、检测、测量及通信服务
    │
    ├── Utils/            # 通用工具类
    │
    ├── Data/             # SQLite 数据库运行目录
    │
    ├── Datasets/         # 本地测试数据（未纳入 Git）
    │
    ├── Form1.cs          # 主窗体
    ├── FormDisplay.cs    # 界面显示逻辑
    ├── FormEvents.cs     # 界面事件处理
    │
    └── IndustrialFastenerVisionSystem.csproj
```

## 开发环境

| 项目 | 要求 |
|:---|:---|
| 操作系统 | Windows |
| IDE | Visual Studio 2022 或兼容版本 |
| SDK | .NET 10 SDK |
| 图像处理库 | OpenCvSharp 4.13 |
| 运行框架 | .NET 10 Windows |

## 运行方式

### 1. 克隆仓库

```bash
git clone https://github.com/Zorlin11/IndustrialFastenerVisionSystem.git
```

### 2. 打开解决方案

使用 Visual Studio 打开：

```text
IndustrialFastenerVisionSystem.slnx
```

### 3. 还原 NuGet 依赖

等待 Visual Studio 自动还原依赖，也可以在解决方案目录执行：

```bash
dotnet restore
```

### 4. 启动项目

将 `IndustrialFastenerVisionSystem` 设置为启动项目，运行程序。

### 5. 加载测试图像

将自己的测试图像放入本地 `Datasets` 目录，通过程序加载图像进行检测。

