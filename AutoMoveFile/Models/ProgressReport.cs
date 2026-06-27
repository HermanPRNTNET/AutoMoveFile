using System;
using System.Collections.Generic;
using System.Text;

namespace AutoMoveFile.Models
{
    public class ProgressReport
    {
        /// <summary>
        /// Total files discovered before processing begins.
        /// </summary>
        public int TotalFiles { get; set; }

        /// <summary>
        /// Number of files that have been processed.
        /// </summary>
        public int ProcessedFiles { get; set; }

        /// <summary>
        /// Successfully copied/moved.
        /// </summary>
        public int SuccessFiles { get; set; }

        /// <summary>
        /// Skipped because of duplicate or filter.
        /// </summary>
        public int SkippedFiles { get; set; }

        /// <summary>
        /// Failed during processing.
        /// </summary>
        public int FailedFiles { get; set; }

        /// <summary>
        /// Full path of the file currently being processed.
        /// </summary>
        public string CurrentFile { get; set; } = string.Empty;

        /// <summary>
        /// Current progress percentage (0-100).
        /// </summary>
        public int Percentage =>
            TotalFiles == 0
                ? 0
                : (int)Math.Round((double)ProcessedFiles / TotalFiles * 100);

        /// <summary>
        /// Bytes processed so far.
        /// Used to calculate speed and ETA.
        /// </summary>
        public long ProcessedBytes { get; set; }

        /// <summary>
        /// Total bytes to process.
        /// </summary>
        public long TotalBytes { get; set; }

        /// <summary>
        /// Current transfer speed (bytes/sec).
        /// </summary>
        public double SpeedBytesPerSecond { get; set; }

        /// <summary>
        /// Estimated remaining time.
        /// </summary>
        public TimeSpan EstimatedRemaining { get; set; }

        /// <summary>
        /// Optional status message.
        /// </summary>
        public string Status { get; set; } = string.Empty;
    }
}
