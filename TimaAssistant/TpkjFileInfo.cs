namespace TimaAssistant
{
    public class TpkjFileInfo
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public long InitialSize { get; set; }
        public long CurrentSize { get; set; }
        public DateTime LastModified { get; set; }
        public bool HasSizeIncreased => CurrentSize > InitialSize;
        public string SizeFormatted => FormatBytes(CurrentSize);
        public string PreviousSizeFormatted => FormatBytes(InitialSize);
        public string SizeDeltaText
        {
            get
            {
                long diff = CurrentSize - InitialSize;
                if (diff > 0)
                    return $"+{FormatBytes(diff)} (Increased)";
                if (diff < 0)
                    return $"-{FormatBytes(Math.Abs(diff))}";
                return "Unchanged";
            }
        }
        public string UploadStatus { get; set; } = "Ready";

        private static string FormatBytes(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F2} MB";
            return $"{bytes / (1024.0 * 1024.0 * 1024.0):F2} GB";
        }
    }
}
