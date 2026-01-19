using System;
using System.Collections.Generic;
using System.IO;
using FluentAssertions;
using solo_mes_report.DataParser;
using Xunit;

namespace solo_mes_report.Tests
{
    /// <summary>
    /// DataParserService单元测试类
    /// 测试数据解析器的各项功能
    /// </summary>
    public class DataParserTests : TestBase
    {
        public DataParserTests() : base()
        {
            // 初始化所有依赖项
            InitializeAll();
        }
        
        [Fact]
        public void IsValidTestResult_ShouldReturnTrue_ForValidContent()
        {
            // 执行操作：调用IsValidTestResult方法，传入包含完整测试结束标记的内容
            var content = "Test content END TEST EndTest PASS more content";
            var result = _dataParser.IsValidTestResult(content);
            
            // 验证：返回true
            result.Should().BeTrue();
        }
        
        [Fact]
        public void IsValidTestResult_ShouldReturnFalse_ForInvalidContent()
        {
            // 执行操作：调用IsValidTestResult方法，传入不包含完整测试结束标记的内容
            var content = "Test content without end mark";
            var result = _dataParser.IsValidTestResult(content);
            
            // 验证：返回false
            result.Should().BeFalse();
        }
        
        [Fact]
        public void IsValidTestResult_ShouldReturnFalse_ForEmptyContent()
        {
            // 执行操作：调用IsValidTestResult方法，传入空内容
            var content = string.Empty;
            var result = _dataParser.IsValidTestResult(content);
            
            // 验证：返回false
            result.Should().BeFalse();
        }
        
        [Fact]
        public void ParseTestData_ShouldReturnNull_ForInvalidFile()
        {
            // 执行操作：创建临时无效的测试文件，然后调用ParseTestData
            var invalidFilePath = Path.Combine(Path.GetTempPath(), "invalid_test.txt");
            File.WriteAllText(invalidFilePath, "invalid test content");
            
            var result = _dataParser.ParseTestData(invalidFilePath);
            
            // 验证：返回null
            result.Should().BeNull();
            
            // 清理临时文件
            File.Delete(invalidFilePath);
        }
        
        [Fact]
        public void ParseTestData_ShouldReturnNull_ForNonExistentFile()
        {
            // 执行操作：调用ParseTestData方法，传入不存在的文件路径
            var result = _dataParser.ParseTestData("non_existent_file.txt");
            
            // 验证：返回null
            result.Should().BeNull();
        }
        
        [Fact]
        public void CleanupTempFiles_ShouldNotThrowException()
        {
            // 执行操作：创建临时文件列表，然后调用CleanupTempFiles
            var tempFiles = new List<string>();
            
            // 创建一些临时文件
            for (int i = 0; i < 3; i++)
            {
                var tempPath = Path.Combine(Path.GetTempPath(), $"temp_{i}.txt");
                File.WriteAllText(tempPath, $"temp content {i}");
                tempFiles.Add(tempPath);
            }
            
            // 添加一个不存在的文件路径
            tempFiles.Add("non_existent_file.txt");
            
            // 验证：调用CleanupTempFiles方法不会抛出异常
            _dataParser.Invoking(dp => dp.CleanupTempFiles(tempFiles)).Should().NotThrow();
            
            // 验证：临时文件已被删除
            foreach (var tempFile in tempFiles.Where(tf => tf != "non_existent_file.txt"))
            {
                File.Exists(tempFile).Should().BeFalse();
            }
        }
        
        [Fact]
        public void BatchParseTestData_ShouldReturnOnlyValidResults()
        {
            // 执行操作：创建多个测试文件，然后调用BatchParseTestData
            var tempFiles = new List<string>();
            
            // 创建一个有效的测试文件
            var validPath = Path.Combine(Path.GetTempPath(), "valid_test.txt");
            var validContent = "Test content END TEST EndTest PASS Test Value: 123.45 Pa";
            File.WriteAllText(validPath, validContent);
            tempFiles.Add(validPath);
            
            // 创建一个无效的测试文件
            var invalidPath = Path.Combine(Path.GetTempPath(), "invalid_test.txt");
            var invalidContent = "Invalid test content";
            File.WriteAllText(invalidPath, invalidContent);
            tempFiles.Add(invalidPath);
            
            // 调用批量解析方法
            var results = _dataParser.BatchParseTestData(tempFiles);
            
            // 验证：只返回了一个有效的结果
            results.Should().HaveCount(1);
            results[0].Should().NotBeNull();
            
            // 清理临时文件
            _dataParser.CleanupTempFiles(tempFiles);
        }
        
        [Fact]
        public void BatchParseTestData_ShouldReturnEmptyList_ForNoValidFiles()
        {
            // 执行操作：创建多个无效的测试文件，然后调用BatchParseTestData
            var tempFiles = new List<string>();
            
            // 创建两个无效的测试文件
            for (int i = 0; i < 2; i++)
            {
                var tempPath = Path.Combine(Path.GetTempPath(), $"invalid_{i}.txt");
                File.WriteAllText(tempPath, "Invalid test content");
                tempFiles.Add(tempPath);
            }
            
            // 调用批量解析方法
            var results = _dataParser.BatchParseTestData(tempFiles);
            
            // 验证：返回空列表
            results.Should().BeEmpty();
            
            // 清理临时文件
            _dataParser.CleanupTempFiles(tempFiles);
        }
        
        [Fact]
        public void Extract7zFile_ShouldExtractFiles_FromValidArchive()
        {
            // 验证：测试文件存在
            File.Exists(_testZipFilePath).Should().BeTrue();
            
            // 执行操作：调用Extract7zFile方法，从7z文件中提取数据
            // 使用唯一目录名避免并行测试冲突
            var extractPath = Path.Combine(Path.GetTempPath(), $"ExtractTest_{Guid.NewGuid()}");
            if (Directory.Exists(extractPath))
            {
                Directory.Delete(extractPath, true);
            }
            
            var extractedFiles = _dataParser.Extract7zFile(_testZipFilePath, extractPath);
            
            // 验证：成功提取了文件
            extractedFiles.Should().NotBeEmpty();
            extractedFiles.ForEach(file => File.Exists(file).Should().BeTrue());
            
            // 清理临时文件
            Directory.Delete(extractPath, true);
        }
        
        [Fact]
        public void Extract7zFile_ShouldReturnEmptyList_ForInvalidArchive()
        {
            // 执行操作：创建临时无效的7z文件，然后调用Extract7zFile
            var invalidZipPath = Path.Combine(Path.GetTempPath(), "invalid_7z_" + Guid.NewGuid() + ".zip");
            File.WriteAllText(invalidZipPath, "invalid zip content");
            
            var extractPath = Path.Combine(Path.GetTempPath(), "ExtractInvalid_" + Guid.NewGuid());
            if (Directory.Exists(extractPath))
            {
                Directory.Delete(extractPath, true);
            }
            
            var extractedFiles = _dataParser.Extract7zFile(invalidZipPath, extractPath);
            
            // 验证：返回空列表
            extractedFiles.Should().BeEmpty();
            
            // 清理临时文件
            try
            {
                File.Delete(invalidZipPath);
            }
            catch (IOException)
            {
                // 忽略文件占用错误，测试已经通过
            }
            
            try
            {
                if (Directory.Exists(extractPath))
                {
                    Directory.Delete(extractPath, true);
                }
            }
            catch (IOException)
            {
                // 忽略目录占用错误，测试已经通过
            }
        }
    }
}