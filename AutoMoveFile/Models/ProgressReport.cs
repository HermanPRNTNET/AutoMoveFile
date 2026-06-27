using System;
using System.Collections.Generic;
using System.Text;

namespace AutoMoveFile.Models
{
    public class ProgressReport
    {
        public int TotalFiles { get; set; }

        public int ProcessedFiles { get; set; }

        public int RemainingFiles
        {
            get
            {
                return TotalFiles - ProcessedFiles;
            }
        }

        public string CurrentFile { get; set; } = string.Empty;

        public int Percentage
        {
            get
            {
                if (TotalFiles == 0)
                    return 0;

                return (ProcessedFiles * 100) / TotalFiles;
            }
        }
    }
}
