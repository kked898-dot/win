using CourseScanPro.Core.Enums;
using OpenCvSharp;

namespace CourseScanPro.Core.Services
{
    /// <summary>
    /// 文件存储服务类
    /// 负责管理图片文件的存储路径和保存
    /// </summary>
    public class FileStorageService
    {
        private readonly string _baseDirectory;

        /// <summary>
        /// 初始化文件存储服务
        /// </summary>
        /// <param name="baseDirectory">基础目录路径</param>
        public FileStorageService(string baseDirectory = "CourseScanData")
        {
            _baseDirectory = baseDirectory;
        }

        /// <summary>
        /// 生成处理后图片的保存路径
        /// </summary>
        /// <param name="courseName">课程名称</param>
        /// <param name="title">资料标题</param>
        /// <param name="processMode">处理方式</param>
        /// <returns>完整的文件路径</returns>
        public string GenerateProcessedImagePath(string courseName, string title, ProcessMode processMode)
        {
            // 清理课程名称中的非法字符
            var safeCourseName = SanitizeFileName(courseName);
            var safeTitle = SanitizeFileName(title);

            // 生成文件名：时间戳_标题_处理方式.png
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var fileName = $"{timestamp}_{safeTitle}_{processMode}.png";

            // 生成完整路径：CourseScanData/Processed/课程名称/文件名
            var directoryPath = Path.Combine(_baseDirectory, "Processed", safeCourseName);
            Directory.CreateDirectory(directoryPath); // 确保目录存在

            return Path.Combine(directoryPath, fileName);
        }

        /// <summary>
        /// 保存处理后的图片
        /// </summary>
        /// <param name="imagePath">保存路径</param>
        /// <param name="imageData">图片数据（Mat或Bitmap）</param>
        /// <returns>是否保存成功</returns>
        public bool SaveProcessedImage(string imagePath, OpenCvSharp.Mat imageData)
        {
            try
            {
                // 确保目录存在
                var directory = Path.GetDirectoryName(imagePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // 保存图片
                Cv2.ImWrite(imagePath, imageData);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 保存处理后的图片（Bitmap版本）
        /// </summary>
        /// <param name="imagePath">保存路径</param>
        /// <param name="bitmap">Bitmap对象</param>
        /// <returns>是否保存成功</returns>
        public bool SaveProcessedImage(string imagePath, System.Drawing.Bitmap bitmap)
        {
            try
            {
                // 确保目录存在
                var directory = Path.GetDirectoryName(imagePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // 保存图片
                bitmap.Save(imagePath, System.Drawing.Imaging.ImageFormat.Png);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>是否删除成功</returns>
        public bool DeleteFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 检查文件是否存在
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>文件是否存在</returns>
        public bool FileExists(string filePath)
        {
            return File.Exists(filePath);
        }

        /// <summary>
        /// 清理文件名中的非法字符
        /// </summary>
        private string SanitizeFileName(string fileName)
        {
            // 移除非法字符
            var invalidChars = Path.GetInvalidFileNameChars();
            var sanitized = new string(fileName.Where(c => !invalidChars.Contains(c)).ToArray());

            // 替换空格为下划线
            sanitized = sanitized.Replace(" ", "_");

            // 如果为空，使用默认值
            if (string.IsNullOrWhiteSpace(sanitized))
            {
                sanitized = "Unnamed";
            }

            return sanitized;
        }
    }
}
