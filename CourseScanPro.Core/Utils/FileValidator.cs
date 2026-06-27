namespace CourseScanPro.Core.Utils
{
    /// <summary>
    /// 文件验证工具类
    /// </summary>
    public static class FileValidator
    {
        /// <summary>
        /// 支持的图片格式
        /// </summary>
        private static readonly string[] SupportedExtensions = { ".jpg", ".jpeg", ".png", ".bmp" };

        /// <summary>
        /// 检查文件格式是否支持
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>是否支持</returns>
        public static bool IsSupportedImageFormat(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return SupportedExtensions.Contains(extension);
        }

        /// <summary>
        /// 检查文件是否存在
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>文件是否存在</returns>
        public static bool FileExists(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            return File.Exists(filePath);
        }

        /// <summary>
        /// 验证文件是否有效（存在且格式支持）
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>验证结果</returns>
        public static (bool IsValid, string ErrorMessage) ValidateImageFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return (false, "文件路径不能为空");
            }

            if (!File.Exists(filePath))
            {
                return (false, "文件不存在");
            }

            if (!IsSupportedImageFormat(filePath))
            {
                return (false, $"不支持的文件格式。支持的格式：{string.Join(", ", SupportedExtensions)}");
            }

            return (true, string.Empty);
        }

        /// <summary>
        /// 获取支持的文件过滤器字符串
        /// </summary>
        /// <returns>OpenFileDialog过滤器字符串</returns>
        public static string GetImageFilterString()
        {
            return "图片文件|*.jpg;*.jpeg;*.png;*.bmp|JPEG图片|*.jpg;*.jpeg|PNG图片|*.png|BMP图片|*.bmp|所有文件|*.*";
        }
    }
}
