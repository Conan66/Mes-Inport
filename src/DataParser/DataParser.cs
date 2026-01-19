using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SharpCompress.Archives.SevenZip;
using SharpCompress.Common;
using solo_mes_report.Config;
using solo_mes_report.Utils;

namespace solo_mes_report.DataParser
{
    /// <summary>
    /// 数据解析器类，用于处理.7z文件的提取和测试数据的解析
    /// </summary>
    public class DataParserService
    {
        // 配置管理器实例
        private readonly ConfigManager _configManager;
        
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="configManager">配置管理器实例</param>
        public DataParserService(ConfigManager configManager = null)
        {
            // 如果没有提供配置管理器，创建一个新实例
            _configManager = configManager ?? new ConfigManager();
        }
        /// <summary>
        /// 测试数据模型
        /// </summary>
        public class TestData
        {
            /// <summary>
            /// 设备编号
            /// </summary>
            public string? EquipmentId { get; set; }
            
            /// <summary>
            /// 测试时间
            /// </summary>
            public DateTime TestTime { get; set; }
            
            /// <summary>
            /// 产品型号
            /// </summary>
            public string? ProductModel { get; set; }
            
            /// <summary>
            /// 测试结果（PASS/FAIL）
            /// </summary>
            public string? TestResult { get; set; }
            
            /// <summary>
            /// 测试数值
            /// </summary>
            public double TestValue { get; set; }
            
            /// <summary>
            /// 测试单位
            /// </summary>
            public string? TestUnit { get; set; }
            
            /// <summary>
            /// 测试项目
            /// </summary>
            public string? TestItem { get; set; }
            
            /// <summary>
            /// 原始数据文件路径
            /// </summary>
            public string? OriginalFilePath { get; set; }
        }
        
        /// <summary>
        /// 从.7z文件中提取数据
        /// </summary>
        /// <param name="zipFilePath">.7z文件路径</param>
        /// <param name="extractPath">提取目标路径</param>
        /// <returns>提取出的文件列表，提取失败返回空列表</returns>
        public List<string> Extract7zFile(string zipFilePath, string extractPath)
        {
            try
            {
                // 确保提取目录存在
                Utils.Utils.EnsureDirectoryExists(extractPath);
                
                // 使用SharpCompress打开.7z文件
                using var archive = SevenZipArchive.Open(zipFilePath);
                
                var extractedFiles = new List<string>();
                
                // 遍历所有条目并提取
                foreach (var entry in archive.Entries.Where(e => !e.IsDirectory))
                {
                    // 设置提取路径
                    string extractedFilePath = Path.Combine(extractPath, entry.Key);
                    
                    // 确保子目录存在
                    string directory = Path.GetDirectoryName(extractedFilePath);
                    if (!string.IsNullOrEmpty(directory))
                    {
                        Utils.Utils.EnsureDirectoryExists(directory);
                    }
                    
                    // 提取文件（使用正确的SharpCompress API）
                    using (var entryStream = entry.OpenEntryStream())
                    using (var fileStream = File.OpenWrite(extractedFilePath))
                    {
                        entryStream.CopyTo(fileStream);
                    }
                    
                    extractedFiles.Add(extractedFilePath);
                }
                
                return extractedFiles;
            }
            catch (Exception)
            {
                return new List<string>();
            }
        }
        
        /// <summary>
        /// 解析测试数据文件
        /// </summary>
        /// <param name="filePath">数据文件路径</param>
        /// <param name="originalZipPath">原始.7z文件路径</param>
        /// <returns>解析出的测试数据，解析失败返回null</returns>
        public TestData ParseTestData(string filePath, string originalZipPath = null)
        {
            try
            {
                // 读取文件内容
                string content = File.ReadAllText(filePath);
                
                // 验证测试结果是否完整
                if (!IsValidTestResult(content))
                {
                    return null;
                }
                
                // 创建测试数据对象
            var testData = new TestData
            {
                OriginalFilePath = originalZipPath,
                TestResult = "PASS", // 默认PASS，后续可根据实际解析结果调整
                TestTime = GetTestTimeFromContent(content, originalZipPath),
                EquipmentId = GetEquipmentId(content, originalZipPath),
                ProductModel = _configManager.ProductModel, // 从配置中获取产品型号
                TestItem = _configManager.TestItem // 从配置中获取测试项目
            };
                
                // 提取测试数值和单位
                ExtractTestValueAndUnit(content, out double testValue, out string testUnit);
                testData.TestValue = testValue;
                testData.TestUnit = testUnit;
                
                return testData;
            }
            catch (Exception)
            {
                return null;
            }
        }
        
        /// <summary>
        /// 验证测试结果是否有效（包含"END TEST EndTest PASS"）
        /// </summary>
        /// <param name="content">文件内容</param>
        /// <returns>测试结果是否有效</returns>
        public bool IsValidTestResult(string content)
        {
            // 检查内容是否包含完整的测试结束标记
            return content.Contains("END TEST EndTest PASS");
        }
        
        /// <summary>
        /// 从文件内容或文件名中获取测试时间
        /// </summary>
        /// <param name="content">文件内容</param>
        /// <param name="originalZipPath">原始.7z文件路径</param>
        /// <returns>测试时间</returns>
        private DateTime GetTestTimeFromContent(string content, string originalZipPath)
        {
            // 尝试从文件内容中提取时间
            string timePattern = @"Test Time:\s*(\d{4}-\d{2}-\d{2}\s+\d{2}:\d{2}:\d{2})";
            string timeStr = Utils.Utils.ExtractData(content, timePattern);
            
            if (!string.IsNullOrEmpty(timeStr))
            {
                DateTime.TryParse(timeStr, out DateTime testTime);
                return testTime;
            }
            
            // 如果从内容中提取失败，尝试从文件名中提取
            if (!string.IsNullOrEmpty(originalZipPath))
            {
                return Utils.Utils.ExtractDateTimeFromFileName(Path.GetFileName(originalZipPath));
            }
            
            // 否则返回当前时间
            return DateTime.Now;
        }
        
        /// <summary>
        /// 从文件内容或文件名中获取设备编号
        /// </summary>
        /// <param name="content">文件内容</param>
        /// <param name="originalZipPath">原始.7z文件路径</param>
        /// <returns>设备编号</returns>
        private string GetEquipmentId(string content, string originalZipPath)
        {
            // 尝试从文件内容中提取设备编号
            string equipmentPattern = @"Equipment ID:\s*(\w+)";
            string equipmentId = Utils.Utils.ExtractData(content, equipmentPattern);
            
            if (!string.IsNullOrEmpty(equipmentId))
            {
                return equipmentId;
            }
            
            // 如果从内容中提取失败，尝试从文件名中提取
            if (!string.IsNullOrEmpty(originalZipPath))
            {
                string fileName = Path.GetFileName(originalZipPath);
                // 假设文件名格式为：99090DBEG251111KA20101333_094143_Equipment.7z
                // 提取设备相关信息
                string pattern = @"(\w+)_\d{6}_Equipment\.7z";
                string extractedId = Utils.Utils.ExtractData(fileName, pattern);
                return !string.IsNullOrEmpty(extractedId) ? extractedId : "Unknown";
            }
            
            // 否则返回未知
            return "Unknown";
        }
        
        /// <summary>
        /// 从文件内容中提取测试数值和单位
        /// </summary>
        /// <param name="content">文件内容</param>
        /// <param name="testValue">提取出的测试数值</param>
        /// <param name="testUnit">提取出的测试单位</param>
        private void ExtractTestValueAndUnit(string content, out double testValue, out string testUnit)
        {
            testValue = 0.0;
            testUnit = "Pa";
            
            // 尝试提取数值和单位，假设格式如："Test Value: 123.45 Pa"
            string valuePattern = @"Test Value:\s*([0-9.]+)\s*([A-Za-z]+)";
            var match = Regex.Match(content, valuePattern);
            
            if (match.Success)
            {
                double.TryParse(match.Groups[1].Value, out testValue);
                testUnit = match.Groups[2].Value;
            }
            else
            {
                // 如果匹配失败，尝试其他格式
                string simplePattern = @"([0-9.]+)\s*([A-Za-z]+)";
                match = Regex.Match(content, simplePattern);
                if (match.Success)
                {
                    double.TryParse(match.Groups[1].Value, out testValue);
                    testUnit = match.Groups[2].Value;
                }
            }
        }
        
        /// <summary>
        /// 批量解析多个测试数据文件
        /// </summary>
        /// <param name="filePaths">数据文件路径列表</param>
        /// <param name="originalZipPath">原始.7z文件路径</param>
        /// <returns>解析出的测试数据列表</returns>
        public List<TestData> BatchParseTestData(List<string> filePaths, string originalZipPath = null)
        {
            var testDataList = new List<TestData>();
            
            foreach (var filePath in filePaths)
            {
                var testData = ParseTestData(filePath, originalZipPath);
                if (testData != null)
                {
                    testDataList.Add(testData);
                }
            }
            
            return testDataList;
        }
        
        /// <summary>
        /// 清理临时文件
        /// </summary>
        /// <param name="tempFiles">临时文件路径列表</param>
        public void CleanupTempFiles(List<string> tempFiles)
        {
            foreach (var file in tempFiles)
            {
                try
                {
                    if (File.Exists(file))
                    {
                        File.Delete(file);
                    }
                }
                catch (Exception)
                {
                    // 忽略清理过程中的异常
                }
            }
        }
    }
}
