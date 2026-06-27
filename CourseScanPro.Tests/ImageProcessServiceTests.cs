using CourseScanPro.Core.Enums;
using CourseScanPro.Core.Services;
using OpenCvSharp;
using Xunit;

namespace CourseScanPro.Tests
{
    /// <summary>
    /// 图像处理服务测试类
    /// </summary>
    public class ImageProcessServiceTests
    {
        private readonly ImageProcessService _service;

        /// <summary>
        /// 初始化测试环境
        /// </summary>
        public ImageProcessServiceTests()
        {
            _service = new ImageProcessService();
        }

        /// <summary>
        /// 测试灰度化处理
        /// </summary>
        [Fact]
        public void ProcessImage_Grayscale_ShouldReturnSingleChannel()
        {
            // Arrange - 创建测试图片
            using var src = CreateTestImage(100, 100, 3); // 3通道BGR

            // Act
            using var result = _service.ProcessImage(src, ProcessMode.Grayscale);

            // Assert
            Assert.False(result.Empty());
            Assert.Equal(1, result.Channels()); // 灰度图是单通道
        }

        /// <summary>
        /// 测试二值化处理
        /// </summary>
        [Fact]
        public void ProcessImage_Binary_ShouldReturnBinaryImage()
        {
            // Arrange - 创建有对比度的测试图片
            using var src = new Mat(100, 100, MatType.CV_8UC3);
            // 左半部分黑色，右半部分白色
            using var mask1 = new Mat(src, new OpenCvSharp.Rect(0, 0, 50, 100));
            mask1.SetTo(new Scalar(0, 0, 0));
            using var mask2 = new Mat(src, new OpenCvSharp.Rect(50, 0, 50, 100));
            mask2.SetTo(new Scalar(255, 255, 255));

            // Act
            using var result = _service.ProcessImage(src, ProcessMode.Binary);

            // Assert
            Assert.False(result.Empty());
            // 二值化后应该有0和255两种值
            Cv2.MinMaxLoc(result, out double minVal, out double maxVal, out _, out _);
            Assert.Equal(0, minVal);
            Assert.Equal(255, maxVal);
        }

        /// <summary>
        /// 测试锐化处理
        /// </summary>
        [Fact]
        public void ProcessImage_Sharpen_ShouldReturnSharpenedImage()
        {
            // Arrange
            using var src = CreateTestImage(100, 100, 3);

            // Act
            using var result = _service.ProcessImage(src, ProcessMode.Sharpen);

            // Assert
            Assert.False(result.Empty());
            Assert.Equal(src.Rows, result.Rows);
            Assert.Equal(src.Cols, result.Cols);
        }

        /// <summary>
        /// 测试原图模式
        /// </summary>
        [Fact]
        public void ProcessImage_Original_ShouldReturnClone()
        {
            // Arrange
            using var src = CreateTestImage(100, 100, 3);

            // Act
            using var result = _service.ProcessImage(src, ProcessMode.Original);

            // Assert
            Assert.False(result.Empty());
            Assert.Equal(src.Rows, result.Rows);
            Assert.Equal(src.Cols, result.Cols);
            Assert.Equal(src.Channels(), result.Channels());
        }

        /// <summary>
        /// 测试左旋转
        /// </summary>
        [Fact]
        public void ProcessImage_RotateLeft_ShouldSwapDimensions()
        {
            // Arrange - 创建非正方形图片
            using var src = CreateTestImage(200, 100, 3); // 宽200，高100

            // Act
            using var result = _service.ProcessImage(src, ProcessMode.RotateLeft);

            // Assert
            Assert.False(result.Empty());
            // 旋转后应该宽高互换
            Assert.Equal(100, result.Rows);
            Assert.Equal(200, result.Cols);
        }

        /// <summary>
        /// 测试右旋转
        /// </summary>
        [Fact]
        public void ProcessImage_RotateRight_ShouldSwapDimensions()
        {
            // Arrange
            using var src = CreateTestImage(200, 100, 3);

            // Act
            using var result = _service.ProcessImage(src, ProcessMode.RotateRight);

            // Assert
            Assert.False(result.Empty());
            Assert.Equal(100, result.Rows);
            Assert.Equal(200, result.Cols);
        }

        /// <summary>
        /// 测试无效输入 - 空图片
        /// </summary>
        [Fact]
        public void ProcessImage_EmptyMat_ShouldThrowArgumentException()
        {
            // Arrange
            using var src = new Mat();

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _service.ProcessImage(src, ProcessMode.Grayscale));
        }

        /// <summary>
        /// 测试无效输入 - 不支持的处理模式
        /// </summary>
        [Fact]
        public void ProcessImage_InvalidMode_ShouldThrowArgumentException()
        {
            // Arrange
            using var src = CreateTestImage(100, 100, 3);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _service.ProcessImage(src, (ProcessMode)999));
        }

        /// <summary>
        /// 测试文件不存在时处理
        /// </summary>
        [Fact]
        public void ProcessImage_FileNotExist_ShouldThrowFileNotFoundException()
        {
            // Act & Assert
            Assert.Throws<FileNotFoundException>(() => _service.ProcessImage("nonexistent.jpg", ProcessMode.Grayscale));
        }

        /// <summary>
        /// 测试Mat转Bitmap
        /// </summary>
        [Fact]
        public void MatToBitmap_ValidMat_ShouldReturnBitmap()
        {
            // Arrange
            using var mat = CreateTestImage(100, 100, 3);

            // Act
            using var bitmap = _service.MatToBitmap(mat);

            // Assert
            Assert.NotNull(bitmap);
            Assert.Equal(100, bitmap.Width);
            Assert.Equal(100, bitmap.Height);
        }

        /// <summary>
        /// 创建测试图片的辅助方法
        /// </summary>
        private Mat CreateTestImage(int width, int height, int channels)
        {
            var mat = new Mat(height, width, channels == 1 ? MatType.CV_8UC1 : MatType.CV_8UC3);
            // 用随机数据填充
            mat.SetTo(new Scalar(128, 128, 128));
            return mat;
        }

        /// <summary>
        /// 测试扫描增强处理
        /// </summary>
        [Fact]
        public void ProcessImage_ScanEnhance_ShouldReturnBinaryImage()
        {
            // Arrange - 创建测试图片
            using var src = CreateTestImage(100, 100, 3);

            // Act
            using var result = _service.ProcessImage(src, ProcessMode.ScanEnhance);

            // Assert
            Assert.False(result.Empty());
            // 扫描增强应该返回单通道二值化图像
            Assert.Equal(1, result.Channels());
        }

        /// <summary>
        /// 测试中文名称映射
        /// </summary>
        [Theory]
        [InlineData(ProcessMode.Original, "原图")]
        [InlineData(ProcessMode.Grayscale, "灰度化")]
        [InlineData(ProcessMode.Binary, "二值化")]
        [InlineData(ProcessMode.Sharpen, "锐化")]
        [InlineData(ProcessMode.Denoise, "去噪")]
        [InlineData(ProcessMode.ContrastEnhance, "对比度增强")]
        [InlineData(ProcessMode.RotateLeft, "左旋转")]
        [InlineData(ProcessMode.RotateRight, "右旋转")]
        [InlineData(ProcessMode.ScanEnhance, "扫描增强")]
        public void GetChineseName_ShouldReturnCorrectName(ProcessMode mode, string expectedName)
        {
            // Act
            var result = ImageProcessService.GetChineseName(mode);

            // Assert
            Assert.Equal(expectedName, result);
        }

        /// <summary>
        /// 测试中文名称反向映射
        /// </summary>
        [Theory]
        [InlineData("原图", ProcessMode.Original)]
        [InlineData("灰度化", ProcessMode.Grayscale)]
        [InlineData("二值化", ProcessMode.Binary)]
        [InlineData("扫描增强", ProcessMode.ScanEnhance)]
        public void GetModeFromChineseName_ShouldReturnCorrectMode(string chineseName, ProcessMode expectedMode)
        {
            // Act
            var result = ImageProcessService.GetModeFromChineseName(chineseName);

            // Assert
            Assert.Equal(expectedMode, result);
        }
    }
}
