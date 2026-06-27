using AutoMoveFile.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoMoveFile.Helpers
{
    public static class FileHelper
    {
        public static string GetDestinationPath(
            string sourceFile,
            string sourceRoot,
            string destinationRoot)
        {
            string relativePath = Path.GetRelativePath(sourceRoot, sourceFile);

            return Path.Combine(destinationRoot, relativePath);
        }

        public static string ResolveDuplicate(
            string destinationFile,
            DuplicateAction duplicateAction)
        {
            if (!File.Exists(destinationFile))
                return destinationFile;

            return duplicateAction switch
            {
                DuplicateAction.Skip => string.Empty,

                DuplicateAction.Overwrite => destinationFile,

                DuplicateAction.Rename => GetUniqueFileName(destinationFile),

                _ => destinationFile
            };
        }

        private static string GetUniqueFileName(string destinationFile)
        {
            string folder = Path.GetDirectoryName(destinationFile)!;

            string fileName = Path.GetFileNameWithoutExtension(destinationFile);

            string extension = Path.GetExtension(destinationFile);

            int counter = 1;

            string newPath;

            do
            {
                newPath = Path.Combine(
                    folder,
                    $"{fileName} ({counter}){extension}");

                counter++;

            } while (File.Exists(newPath));

            return newPath;
        }

        public static void EnsureDirectoryExists(string destinationFile)
        {
            string? directory = Path.GetDirectoryName(destinationFile);

            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        public static long GetTotalBytes(IEnumerable<string> files)
        {
            return files.Sum(x => new FileInfo(x).Length);
        }
    }
}
