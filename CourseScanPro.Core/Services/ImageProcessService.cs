using OpenCvSharp;
using CourseScanPro.Core.Enums;

namespace CourseScanPro.Core.Services
{
    /// <summary>
    /// 图像处理服务类
    /// 使用OpenCvSharp实现各种图像处理功能
    /// </summary>
    public class ImageProcessService
    {
        /// <summary>
        /// 处理模式中文名称映射
        /// </summary>
        private static readonly Dictionary<ProcessMode, string> ModeChineseNames = new()
        {
            { ProcessMode.Original, "原图" },
            { ProcessMode.Grayscale, "灰度化" },
            { ProcessMode.Binary, "二值化" },
            { ProcessMode.Sharpen, "锐化" },
            { ProcessMode.Denoise, "去噪" },
            { ProcessMode.ContrastEnhance, "对比度增强" },
            { ProcessMode.RotateLeft, "左旋转" },
            { ProcessMode.RotateRight, "右旋转" },
            { ProcessMode.ScanEnhance, "扫描增强" }
        };

        /// <summary>
        /// 获取处理模式的中文名称
        /// </summary>
        public static string GetChineseName(ProcessMode mode)
        {
            return ModeChineseNames.TryGetValue(mode, out var name) ? name : mode.ToString();
        }

        /// <summary>
        /// 根据中文名称获取处理模式
        /// </summary>
        public static ProcessMode GetModeFromChineseName(string chineseName)
        {
            foreach (var kvp in ModeChineseNames)
            {
                if (kvp.Value == chineseName)
                    return kvp.Key;
            }
            // 尝试直接解析英文名称
            if (Enum.TryParse<ProcessMode>(chineseName, out var mode))
                return mode;
            return ProcessMode.Original;
        }

        /// <summary>
        /// 处理图像
        /// </summary>
        /// <param name="inputPath">输入图片路径</param>
        /// <param name="mode">处理模式</param>
        /// <returns>处理后的Mat对象</returns>
        /// <exception cref="FileNotFoundException">文件不存在时抛出</exception>
        /// <exception cref="ArgumentException">不支持的处理模式时抛出</exception>
        public Mat ProcessImage(string inputPath, ProcessMode mode)
        {
            if (!File.Exists(inputPath))
            {
                throw new FileNotFoundException("输入文件不存在", inputPath);
            }

            // 读取原图
            using var src = Cv2.ImRead(inputPath, ImreadModes.Color);
            if (src.Empty())
            {
                throw new InvalidOperationException("无法读取图片文件");
            }

            return ProcessImage(src, mode);
        }

        /// <summary>
        /// 处理图像
        /// </summary>
        /// <param name="src">输入Mat对象</param>
        /// <param name="mode">处理模式</param>
        /// <returns>处理后的Mat对象</returns>
        public Mat ProcessImage(Mat src, ProcessMode mode)
        {
            if (src == null || src.Empty())
            {
                throw new ArgumentException("输入图像无效");
            }

            return mode switch
            {
                ProcessMode.Original => src.Clone(),
                ProcessMode.Grayscale => ToGrayscale(src),
                ProcessMode.Binary => ToBinary(src),
                ProcessMode.Sharpen => ToSharpen(src),
                ProcessMode.Denoise => ToDenoise(src),
                ProcessMode.ContrastEnhance => ToContrastEnhance(src),
                ProcessMode.RotateLeft => Rotate(src, -90),
                ProcessMode.RotateRight => Rotate(src, 90),
                ProcessMode.ScanEnhance => ToScanEnhance(src),
                _ => throw new ArgumentException($"不支持的处理模式: {mode}")
            };
        }

        /// <summary>
        /// 灰度化处理
        /// </summary>
        private Mat ToGrayscale(Mat src)
        {
            var gray = new Mat();
            Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
            return gray;
        }

        /// <summary>
        /// 二值化处理（使用自适应二值化，适合文档图片）
        /// </summary>
        private Mat ToBinary(Mat src)
        {
            // 先转灰度
            using var gray = new Mat();
            Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);

            // 轻微高斯模糊去噪
            using var blurred = new Mat();
            Cv2.GaussianBlur(gray, blurred, new OpenCvSharp.Size(3, 3), 0);

            // 使用自适应阈值二值化，适合文档图片
            var binary = new Mat();
            Cv2.AdaptiveThreshold(
                blurred,
                binary,
                255,
                AdaptiveThresholdTypes.GaussianC,
                ThresholdTypes.Binary,
                15,  // 块大小
                10   // 常数C
            );

            return binary;
        }

        /// <summary>
        /// 锐化处理
        /// </summary>
        private Mat ToSharpen(Mat src)
        {
            // 使用USM锐化：原图 + 增强的细节
            using var blurred = new Mat();
            Cv2.GaussianBlur(src, blurred, new OpenCvSharp.Size(0, 0), 3);
            var sharpened = new Mat();
            Cv2.AddWeighted(src, 1.5, blurred, -0.5, 0, sharpened);
            return sharpened;
        }

        /// <summary>
        /// 去噪处理
        /// </summary>
        private Mat ToDenoise(Mat src)
        {
            var denoised = new Mat();
            // 使用非局部均值去噪
            Cv2.FastNlMeansDenoisingColored(src, denoised, 10, 10, 7, 21);
            return denoised;
        }

        /// <summary>
        /// 对比度增强处理（使用CLAHE，效果更明显）
        /// </summary>
        private Mat ToContrastEnhance(Mat src)
        {
            // 转换到LAB空间
            using var lab = new Mat();
            Cv2.CvtColor(src, lab, ColorConversionCodes.BGR2Lab);

            // 分离通道
            var channels = new Mat[3];
            Cv2.Split(lab, out channels);

            // 对L通道进行CLAHE处理，增强对比度
            using var clahe = Cv2.CreateCLAHE(3.0, new OpenCvSharp.Size(8, 8));  // clipLimit=3.0 增强效果
            var enhancedL = new Mat();
            clahe.Apply(channels[0], enhancedL);

            // 合并通道
            channels[0] = enhancedL;
            var mergedLab = new Mat();
            Cv2.Merge(channels, mergedLab);

            // 转换回BGR
            var result = new Mat();
            Cv2.CvtColor(mergedLab, result, ColorConversionCodes.Lab2BGR);

            // 释放临时Mat
            foreach (var channel in channels)
            {
                channel.Dispose();
            }

            return result;
        }

        /// <summary>
        /// 扫描增强处理（综合处理，适合文档图片）
        /// 处理流程：灰度化 -> 对比度增强 -> 去噪 -> 自适应二值化 -> 锐化
        /// </summary>
        private Mat ToScanEnhance(Mat src)
        {
            // 1. 转灰度
            using var gray = new Mat();
            Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);

            // 2. 对比度增强（CLAHE）
            using var clahe = Cv2.CreateCLAHE(2.0, new OpenCvSharp.Size(8, 8));
            var enhanced = new Mat();
            clahe.Apply(gray, enhanced);

            // 3. 轻度高斯模糊去噪
            using var blurred = new Mat();
            Cv2.GaussianBlur(enhanced, blurred, new OpenCvSharp.Size(3, 3), 0);

            // 4. 自适应二值化，生成清晰的黑白扫描效果
            var binary = new Mat();
            Cv2.AdaptiveThreshold(
                blurred,
                binary,
                255,
                AdaptiveThresholdTypes.GaussianC,
                ThresholdTypes.Binary,
                11,   // 块大小
                2     // 常数C
            );

            // 5. 轻度锐化，让文字更清晰（使用USM方法）
            using var blurred2 = new Mat();
            Cv2.GaussianBlur(binary, blurred2, new OpenCvSharp.Size(0, 0), 1);
            var sharpened = new Mat();
            Cv2.AddWeighted(binary, 1.5, blurred2, -0.5, 0, sharpened);

            // 释放临时Mat
            enhanced.Dispose();
            binary.Dispose();

            return sharpened;
        }

        /// <summary>
        /// 旋转图像
        /// </summary>
        private Mat Rotate(Mat src, double angle)
        {
            var center = new OpenCvSharp.Point(src.Width / 2, src.Height / 2);
            var rotMat = Cv2.GetRotationMatrix2D(center, angle, 1.0);

            var rotated = new Mat();
            Cv2.WarpAffine(src, rotated, rotMat, src.Size());
            return rotated;
        }

        /// <summary>
        /// 将Mat转换为Bitmap
        /// </summary>
        /// <param name="mat">Mat对象</param>
        /// <returns>Bitmap对象</returns>
        public System.Drawing.Bitmap MatToBitmap(Mat mat)
        {
            if (mat == null || mat.Empty())
            {
                throw new ArgumentException("输入图像无效");
            }

            // 如果是灰度图，需要转换为BGR
            Mat bgr = null;
            try
            {
                if (mat.Channels() == 1)
                {
                    bgr = new Mat();
                    Cv2.CvtColor(mat, bgr, (ColorConversionCodes)8);
                }
                else
                {
                    bgr = mat;
                }

                // 使用OpenCvSharp的编码/解码方式转换
                Cv2.ImEncode(".png", bgr, out var imageBytes);
                using var ms = new System.IO.MemoryStream(imageBytes);
                return new System.Drawing.Bitmap(ms);
            }
            finally
            {
                if (bgr != mat && bgr != null)
                {
                    bgr.Dispose();
                }
            }
        }
    }
}
