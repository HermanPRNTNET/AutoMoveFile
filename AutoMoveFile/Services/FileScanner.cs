using System;
using System.Collections.Generic;
using System.Text;

namespace AutoMoveFile.Services
{
    public class FileScanner
    {
        public List<string> Scan(
            string folder,
            IEnumerable<string> extensions,
            bool includeSubFolder)
        {
            var option = includeSubFolder
                ? SearchOption.AllDirectories
                : SearchOption.TopDirectoryOnly;

            return Directory
                .EnumerateFiles(folder, "*.*", option)
                .Where(file =>
                    extensions.Contains(
                        Path.GetExtension(file),
                        StringComparer.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
