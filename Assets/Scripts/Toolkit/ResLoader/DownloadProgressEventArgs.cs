using System;

namespace ToolKit.ResLoader
{
    /// <summary>
    /// 下载状态
    /// </summary>
    public enum DownloadState
    {
        /// <summary>
        /// 空闲
        /// </summary>
        Idle,
        /// <summary>
        /// 正在检查版本
        /// </summary>
        CheckingVersion,
        /// <summary>
        /// 等待开始下载
        /// </summary>
        WaitingToStart,
        /// <summary>
        /// 正在下载
        /// </summary>
        Downloading,
        /// <summary>
        /// 已完成
        /// </summary>
        Completed,
        /// <summary>
        /// 已取消
        /// </summary>
        Cancelled,
        /// <summary>
        /// 出错
        /// </summary>
        Error
    }

    /// <summary>
    /// 下载进度事件参数
    /// </summary>
    public class DownloadProgressEventArgs : EventArgs
    {
        /// <summary>
        /// 当前下载状态
        /// </summary>
        public DownloadState State { get; set; }

        /// <summary>
        /// 当前下载的文件名
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// 当前文件下载进度（0-1）
        /// </summary>
        public float FileProgress { get; set; }

        /// <summary>
        /// 总体下载进度（0-1）
        /// </summary>
        public float TotalProgress { get; set; }

        /// <summary>
        /// 已下载字节数
        /// </summary>
        public long DownloadedBytes { get; set; }

        /// <summary>
        /// 总字节数
        /// </summary>
        public long TotalBytes { get; set; }

        /// <summary>
        /// 当前文件索引
        /// </summary>
        public int CurrentFileIndex { get; set; }

        /// <summary>
        /// 总文件数
        /// </summary>
        public int TotalFileCount { get; set; }

        /// <summary>
        /// 下载速度（字节/秒）
        /// </summary>
        public float DownloadSpeed { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 是否需要更新（通过manifest对比）
        /// </summary>
        public bool NeedUpdate { get; set; }

        /// <summary>
        /// 需要更新的文件数量
        /// </summary>
        public int NeedUpdateFileCount { get; set; }

        /// <summary>
        /// 创建下载开始事件参数
        /// </summary>
        public static DownloadProgressEventArgs CreateStartEvent(int totalFiles, long totalBytes)
        {
            return new DownloadProgressEventArgs
            {
                State = DownloadState.WaitingToStart,
                TotalFileCount = totalFiles,
                TotalBytes = totalBytes,
                CurrentFileIndex = 0,
                FileProgress = 0f,
                TotalProgress = 0f
            };
        }

        /// <summary>
        /// 创建下载进度事件参数
        /// </summary>
        public static DownloadProgressEventArgs CreateProgressEvent(
            string fileName,
            int currentIndex,
            int totalFiles,
            float fileProgress,
            long downloadedBytes,
            long totalBytes,
            float speed)
        {
            var totalProgress = totalFiles > 0 
                ? (currentIndex + fileProgress) / totalFiles 
                : 0f;

            return new DownloadProgressEventArgs
            {
                State = DownloadState.Downloading,
                FileName = fileName,
                CurrentFileIndex = currentIndex,
                TotalFileCount = totalFiles,
                FileProgress = fileProgress,
                TotalProgress = totalProgress,
                DownloadedBytes = downloadedBytes,
                TotalBytes = totalBytes,
                DownloadSpeed = speed
            };
        }

        /// <summary>
        /// 创建下载完成事件参数
        /// </summary>
        public static DownloadProgressEventArgs CreateCompleteEvent(int totalFiles, long totalBytes)
        {
            return new DownloadProgressEventArgs
            {
                State = DownloadState.Completed,
                TotalFileCount = totalFiles,
                TotalBytes = totalBytes,
                CurrentFileIndex = totalFiles,
                FileProgress = 1f,
                TotalProgress = 1f,
                DownloadedBytes = totalBytes
            };
        }

        /// <summary>
        /// 创建错误事件参数
        /// </summary>
        public static DownloadProgressEventArgs CreateErrorEvent(string errorMessage)
        {
            return new DownloadProgressEventArgs
            {
                State = DownloadState.Error,
                ErrorMessage = errorMessage
            };
        }
    }
}
