using CourseScanPro.Core.Utils;
using Xunit;

namespace CourseScanPro.Tests
{
    /// <summary>
    /// 文件验证工具测试类
    /// </summary>
    public class FileValidatorTests
    {
        /// <summary>
        /// 测试支持的图片格式
        /// </summary>
        [Theory]
        [InlineData("test.jpg", true)]
        [InlineData("test.jpeg", true)]
        [InlineData("test.png", true)]
        [InlineData("test.bmp", true)]
        [InlineData("test.JPG", true)] // 大写扩展名
        [InlineData("test.PNG", true)]
        public void IsSupportedImageFormat_SupportedFormats_ShouldReturnTrue(string fileName, bool expected)
        {
            // Act
            var result = FileValidator.IsSupportedImageFormat(fileName);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// 测试不支持的文件格式
        /// </summary>
        [Theory]
        [InlineData("test.gif", false)]
        [InlineData("test.docx", false)]
        [InlineData("test.pdf", false)]
        [InlineData("test.txt", false)]
        [InlineData("test.webp", false)]
        public void IsSupportedImageFormat_UnsupportedFormats_ShouldReturnFalse(string fileName, bool expected)
        {
            // Act
            var result = FileValidator.IsSupportedImageFormat(fileName);

            // Assert
            Assert.Equal(expected, result);
        }

        /// <summary>
        /// 测试空文件路径
        /// </summary>
        [Theory]
        [InlineData("")]
        [InlineData("  ")]
        [InlineData(null)]
        public void IsSupportedImageFormat_EmptyPath_ShouldReturnFalse(string? filePath)
        {
            // Act
            var result = FileValidator.IsSupportedImageFormat(filePath!);

            // Assert
            Assert.False(result);
        }

        /// <summary>
        /// 测试文件验证 - 路径为空
        /// </summary>
        [Fact]
        public void ValidateImageFile_EmptyPath_ShouldReturnInvalid()
        {
            // Act
            var (isValid, errorMessage) = FileValidator.ValidateImageFile("");

            // Assert
            Assert.False(isValid);
            Assert.Contains("不能为空", errorMessage);
        }

        /// <summary>
        /// 测试文件验证 - 文件不存在
        /// </summary>
        [Fact]
        public void ValidateImageFile_FileNotExist_ShouldReturnInvalid()
        {
            // Act
            var (isValid, errorMessage) = FileValidator.ValidateImageFile("nonexistent.jpg");

            // Assert
            Assert.False(isValid);
            Assert.Contains("不存在", errorMessage);
        }

        /// <summary>
        /// 测试文件验证 - 格式不支持
        /// </summary>
        [Fact]
        public void ValidateImageFile_UnsupportedFormat_ShouldReturnInvalid()
        {
            // Arrange - 创建临时文件
            var tempFile = Path.GetTempFileName() + ".gif";
            File.WriteAllText(tempFile, "test");

            try
            {
                // Act
                var (isValid, errorMessage) = FileValidator.ValidateImageFile(tempFile);

                // Assert
                Assert.False(isValid);
                Assert.Contains("不支持", errorMessage);
            }
            finally
            {
                // Cleanup
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        /// <summary>
        /// 测试文件验证 - 格式支持
        /// </summary>
        [Fact]
        public void ValidateImageFile_SupportedFormat_ShouldReturnValid()
        {
            // Arrange - 创建临时文件
            var tempFile = Path.GetTempFileName() + ".png";
            File.WriteAllBytes(tempFile, new byte[] { 0x89, 0x50, 0x4E, 0x47 }); // PNG文件头

            try
            {
                // Act
                var (isValid, errorMessage) = FileValidator.ValidateImageFile(tempFile);

                // Assert
                Assert.True(isValid);
                Assert.Empty(errorMessage);
            }
            finally
            {
                // Cleanup
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        /// <summary>
        /// 测试获取图片过滤器字符串
        /// </summary>
        [Fact]
        public void GetImageFilterString_ShouldContainSupportedFormats()
        {
            // Act
            var filter = FileValidator.GetImageFilterString();

            // Assert
            Assert.Contains("*.jpg", filter);
            Assert.Contains("*.jpeg", filter);
            Assert.Contains("*.png", filter);
            Assert.Contains("*.bmp", filter);
        }
    }
}
