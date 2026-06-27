using AutoMoveFile.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoMoveFile.Services
{
    internal class FileMoveService
    {
        //private readonly MoveRequest _request;

        //public FileMoveService(MoveRequest request)
        //{
        //    _request = request ?? throw new ArgumentNullException(nameof(request));
        //}

        public void Process(MoveRequest request, Action<ProgressReport>? progress)
        {
            var files = Directory.GetFiles(request.SourceFolder);

            int total = files.Length;
            int processed = 0;

            foreach (var sourceFile in files)
            {
                string fileName = Path.GetFileName(sourceFile);
                string destinationFile = Path.Combine(request.DestinationFolder, fileName);

                HandleFile(sourceFile, destinationFile, request);

                processed++;

                progress?.Invoke(new ProgressReport
                {
                    TotalFiles = total,
                    ProcessedFiles = processed,
                    CurrentFile = fileName
                });
            }
        }

        private void HandleFile(string sourceFile, string destinationFile, MoveRequest request)
        {
            // File belum ada
            if (!File.Exists(destinationFile))
            {
                ExecuteMove(sourceFile, destinationFile, request.MoveMethod);
                return;
            }

            switch (request.DuplicateAction)
            {
                case DuplicateAction.Skip:
                    return;

                case DuplicateAction.Overwrite:
                    File.Delete(destinationFile);
                    ExecuteMove(sourceFile, destinationFile, request.MoveMethod);
                    break;

                case DuplicateAction.Rename:
                    string newFileName = GetRenameFile(destinationFile);
                    ExecuteMove(sourceFile, newFileName, request.MoveMethod);
                    break;
            }
        }

        private void ExecuteMove(string sourceFile, string destinationFile, MoveMethod moveMethod)
        {
            if (moveMethod == MoveMethod.Copy)
            {
                File.Copy(sourceFile, destinationFile);
            }
            else
            {
                File.Move(sourceFile, destinationFile);
            }
        }

        private string GetRenameFile(string destinationFile)
        {
            string directory = Path.GetDirectoryName(destinationFile)!;
            string fileName = Path.GetFileNameWithoutExtension(destinationFile);
            string extension = Path.GetExtension(destinationFile);

            int counter = 1;

            string newFile;

            do
            {
                newFile = Path.Combine(
                    directory,
                    $"{fileName} ({counter}){extension}");

                counter++;

            } while (File.Exists(newFile));

            return newFile;
        }
    }
}
