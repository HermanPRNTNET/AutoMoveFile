using System;
using System.Collections.Generic;
using System.Text;

namespace AutoMoveFile.Models
{
    internal class MoveRequest
    {
        public string SourceFolder { get; set; } = string.Empty;

        public string DestinationFolder { get; set; } = string.Empty;

        public int FilePerBatch { get; set; }

        public MoveMethod MoveMethod { get; set; }

        public DuplicateAction DuplicateAction { get; set; }
    }
}
