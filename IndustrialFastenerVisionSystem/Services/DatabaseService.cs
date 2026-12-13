using Dapper;
using IndustrialFastenerVisionSystem.Models;
using System.Data.SQLite;

namespace IndustrialFastenerVisionSystem.Services
{
    /// <summary>
    /// SQLite 数据库服务。
    /// 负责数据库路径配置、表结构初始化以及检测记录的增删查操作。
    /// </summary>
    public class DatabaseService
    {
        // ==================== 成员字段 ====================

        private readonly string _databasePath;
        private readonly string _connectionString;

        // ==================== 构造与连接管理 ====================

        /// <summary>
        /// 初始化数据库路径和连接字符串。
        /// </summary>
        public DatabaseService()
        {
            // 数据库保存在程序运行目录下的 Data 文件夹
            string dataDirectory = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data"
            );

            // 不存在时自动创建目录
            Directory.CreateDirectory(dataDirectory);

            // 数据库文件路径
            _databasePath = Path.Combine(
                dataDirectory,
                "inspection.db"
            );

            // 配置 SQLite 连接字符串
            var builder = new SQLiteConnectionStringBuilder
            {
                DataSource = _databasePath,
                Version = 3,
                ForeignKeys = true
            };

            _connectionString = builder.ConnectionString;
        }

        /// <summary>
        /// 获取数据库文件完整路径。
        /// </summary>
        public string DatabasePath => _databasePath;

        /// <summary>
        /// 创建新的数据库连接。
        /// 调用方负责释放连接。
        /// </summary>
        private SQLiteConnection CreateConnection()
        {
            return new SQLiteConnection(_connectionString);
        }

        // ==================== 数据库初始化 ====================

        /// <summary>
        /// 初始化数据库及检测记录表。
        /// 如果数据表或索引已经存在，则不会重复创建。
        /// </summary>
        public void InitializeDatabase()
        {
            using var connection = CreateConnection();

            connection.Open();

            string sql = @"
                CREATE TABLE IF NOT EXISTS InspectionRecords
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,

                    ImageName TEXT NOT NULL,
                    ImagePath TEXT,

                    InspectionTime TEXT NOT NULL,

                    GeometryDefectType TEXT NOT NULL,

                    CenterAxisAngle REAL,

                    TotalLengthPx REAL,
                    HeadWidthPx REAL,
                    ShaftWidthPx REAL,
                    ShaftLengthPx REAL,

                    HasValidHeadMeasurement INTEGER NOT NULL DEFAULT 1,

                    IsLacking INTEGER NOT NULL DEFAULT 0,
                    IsOverCoupling INTEGER NOT NULL DEFAULT 0
                );

                CREATE INDEX IF NOT EXISTS
                    IX_InspectionRecords_InspectionTime
                ON InspectionRecords(InspectionTime);

                CREATE INDEX IF NOT EXISTS
                    IX_InspectionRecords_GeometryDefectType
                ON InspectionRecords(GeometryDefectType);
            ";

            connection.Execute(sql);
        }

        // ==================== 检测记录管理 ====================

        /// <summary>
        /// 插入一条检测记录。
        /// 返回数据库自动生成的记录编号。
        /// </summary>
        public long InsertRecord(InspectionRecord record)
        {
            using var connection = CreateConnection();

            string sql = @"
                INSERT INTO InspectionRecords
                (
                    ImageName,
                    ImagePath,
                    InspectionTime,
                    GeometryDefectType,
                    CenterAxisAngle,
                    TotalLengthPx,
                    HeadWidthPx,
                    ShaftWidthPx,
                    ShaftLengthPx,
                    HasValidHeadMeasurement,
                    IsLacking,
                    IsOverCoupling
                )
                VALUES
                (
                    @ImageName,
                    @ImagePath,
                    @InspectionTime,
                    @GeometryDefectType,
                    @CenterAxisAngle,
                    @TotalLengthPx,
                    @HeadWidthPx,
                    @ShaftWidthPx,
                    @ShaftLengthPx,
                    @HasValidHeadMeasurement,
                    @IsLacking,
                    @IsOverCoupling
                );

                SELECT last_insert_rowid();
            ";

            return connection.QuerySingle<long>(sql, record);
        }

        /// <summary>
        /// 查询全部检测记录，按照记录编号倒序排列。
        /// </summary>
        public List<InspectionRecord> GetAllRecords()
        {
            using var connection = CreateConnection();

            string sql = @"
                SELECT *
                FROM InspectionRecords
                ORDER BY Id DESC;
            ";

            return connection.Query<InspectionRecord>(sql).AsList();
        }
    }
}
