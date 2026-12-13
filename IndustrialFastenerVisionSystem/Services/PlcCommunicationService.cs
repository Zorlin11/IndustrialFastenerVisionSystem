
using Modbus.Device;
using System.Net.Sockets;

namespace IndustrialFastenerVisionSystem.Services
{
    /// <summary>
    /// PLC 通信服务。
    /// 基于 Modbus TCP 实现 PLC 的连接、断开以及保持寄存器读写。
    /// </summary>
    public class PlcCommunicationService : IDisposable
    {
        // ==================== 成员字段 ====================

        private TcpClient? _tcpClient;
        private ModbusIpMaster? _modbusMaster;

        // 保证通信操作和连接状态变更的线程安全
        private readonly object _lock = new();

        // 连接超时时间
        private const int ConnectTimeoutMs = 3000;

        // Modbus 通信读写超时时间
        private const int ReadTimeoutMs = 1000;
        private const int WriteTimeoutMs = 1000;


        // ==================== 连接状态 ====================

        /// <summary>
        /// 获取当前 PLC 连接状态。
        /// </summary>
        public bool IsConnected =>
            _tcpClient?.Connected == true;


        // ==================== 连接管理 ====================

        /// <summary>
        /// 异步连接 PLC。
        /// </summary>
        /// <param name="ipAddress">PLC 的 IP 地址。</param>
        /// <param name="port">Modbus TCP 端口，默认 502。</param>
        /// <returns>连接成功返回 true，否则返回 false。</returns>
        public async Task<bool> ConnectAsync(
            string ipAddress,
            int port = 502)
        {
            TcpClient? client = null;

            try
            {
                // 断开已有连接
                Disconnect();

                client = new TcpClient();

                // 发起 TCP 连接
                Task connectTask = client.ConnectAsync(
                    ipAddress,
                    port);

                // 等待连接完成或超时
                Task timeoutTask = Task.Delay(ConnectTimeoutMs);

                Task completedTask = await Task.WhenAny(
                    connectTask,
                    timeoutTask);

                if (completedTask != connectTask)
                {
                    client.Dispose();
                    return false;
                }

                await connectTask;

                // 创建 Modbus TCP 主站
                ModbusIpMaster master =
                    ModbusIpMaster.CreateIp(client);

                // 设置通信参数
                master.Transport.ReadTimeout = ReadTimeoutMs;
                master.Transport.WriteTimeout = WriteTimeoutMs;
                master.Transport.Retries = 0;

                // 保存连接对象
                lock (_lock)
                {
                    _tcpClient = client;
                    _modbusMaster = master;
                }

                return true;
            }
            catch
            {
                client?.Dispose();
                Disconnect();

                return false;
            }
        }

        /// <summary>
        /// 断开 PLC 连接并释放通信资源。
        /// </summary>
        public void Disconnect()
        {
            lock (_lock)
            {
                _modbusMaster?.Dispose();
                _modbusMaster = null;

                _tcpClient?.Close();
                _tcpClient?.Dispose();
                _tcpClient = null;
            }
        }


        // ==================== 寄存器读取 ====================

        /// <summary>
        /// 读取 PLC 保持寄存器。
        /// </summary>
        /// <param name="slaveId">从站地址。</param>
        /// <param name="startAddress">起始寄存器地址。</param>
        /// <param name="numberOfPoints">读取寄存器数量。</param>
        /// <returns>读取到的寄存器数据。</returns>
        public ushort[] ReadHoldingRegisters(
            byte slaveId,
            ushort startAddress,
            ushort numberOfPoints)
        {
            lock (_lock)
            {
                if (_modbusMaster == null)
                {
                    throw new InvalidOperationException(
                        "PLC 尚未连接");
                }

                return _modbusMaster.ReadHoldingRegisters(
                    slaveId,
                    startAddress,
                    numberOfPoints);
            }
        }


        // ==================== 寄存器写入 ====================

        /// <summary>
        /// 写入单个 PLC 保持寄存器。
        /// </summary>
        /// <param name="slaveId">从站地址。</param>
        /// <param name="address">寄存器地址。</param>
        /// <param name="value">写入的数据。</param>
        public void WriteSingleRegister(
            byte slaveId,
            ushort address,
            ushort value)
        {
            lock (_lock)
            {
                if (_modbusMaster == null)
                {
                    throw new InvalidOperationException(
                        "PLC 尚未连接");
                }

                _modbusMaster.WriteSingleRegister(
                    slaveId,
                    address,
                    value);
            }
        }

        /// <summary>
        /// 连续写入多个 PLC 保持寄存器。
        /// </summary>
        /// <param name="slaveId">从站地址。</param>
        /// <param name="startAddress">起始寄存器地址。</param>
        /// <param name="values">待写入的数据。</param>
        public void WriteMultipleRegisters(
            byte slaveId,
            ushort startAddress,
            ushort[] values)
        {
            lock (_lock)
            {
                if (_modbusMaster == null)
                {
                    throw new InvalidOperationException(
                        "PLC 尚未连接");
                }

                _modbusMaster.WriteMultipleRegisters(
                    slaveId,
                    startAddress,
                    values);
            }
        }


        // ==================== 资源释放 ====================

        /// <summary>
        /// 释放 PLC 通信资源。
        /// </summary>
        public void Dispose()
        {
            Disconnect();
        }
    }
}
