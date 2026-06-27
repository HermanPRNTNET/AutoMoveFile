using AutoMoveFile.Models;
using AutoMoveFile.Services;

namespace AutoMoveFile
{
    public partial class Form1 : Form
    {
        FileMoveService fileMoveService = new FileMoveService();


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        string sourceFolderPath = string.Empty;
        string destinationFolderPath = string.Empty;
        int filePerBatch = 0;



        private void browseSourceButton_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog();

            dialog.Description = "Select Source Folder";
            dialog.ShowNewFolderButton = false;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                textBoxSource.Text = dialog.SelectedPath;
            }
        }

        private void browserDestinationButton_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog();

            dialog.Description = "Select Destination Folder";
            dialog.ShowNewFolderButton = true;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                textBoxDestination.Text = dialog.SelectedPath;
            }
        }

        private void runProcessButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            sourceFolderPath = textBoxSource.Text.Trim();
            destinationFolderPath = textBoxDestination.Text.Trim();

            // Ambil MoveMethod
            MoveMethod moveMethod = copyFileRadioB.Checked
                ? MoveMethod.Copy
                : MoveMethod.Move;

            // Ambil DuplicateAction
            DuplicateAction duplicateAction =
                skipRadio.Checked ? DuplicateAction.Skip :
                overwriteRadio.Checked ? DuplicateAction.Overwrite :
                DuplicateAction.Rename;

            MoveRequest moveRequest = new MoveRequest
            {
                SourceFolder = sourceFolderPath,
                DestinationFolder = destinationFolderPath,
                FilePerBatch = filePerBatch,
                MoveMethod = moveMethod,
                DuplicateAction = duplicateAction
            };


            fileMoveService.Process(moveRequest);
        }


        // Validasi input sebelum memulai proses
        private bool ValidateInput()
        {
            // Source
            if (string.IsNullOrWhiteSpace(textBoxSource.Text))
            {
                MessageBox.Show("Source path tidak boleh kosong.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBoxSource.Focus();
                return false;
            }

            // Destination
            if (string.IsNullOrWhiteSpace(textBoxDestination.Text))
            {
                MessageBox.Show("Destination path tidak boleh kosong.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBoxDestination.Focus();
                return false;
            }

            // Format path
            if (!Path.IsPathFullyQualified(textBoxSource.Text))
            {
                MessageBox.Show("Format Source path tidak valid.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBoxSource.Focus();
                return false;
            }

            if (!Path.IsPathFullyQualified(textBoxDestination.Text))
            {
                MessageBox.Show("Format Destination path tidak valid.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBoxDestination.Focus();
                return false;
            }

            // Source harus ada
            if (!Directory.Exists(textBoxSource.Text))
            {
                MessageBox.Show("Source folder tidak ditemukan.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBoxSource.Focus();
                return false;
            }

            // Destination harus ada
            if (!Directory.Exists(textBoxDestination.Text))
            {
                MessageBox.Show("Destination folder tidak ditemukan.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBoxDestination.Focus();
                return false;
            }

            // File Per Batch
            if (!int.TryParse(filePerBatchTextbox.Text, out filePerBatch) || filePerBatch <= 0)
            {
                MessageBox.Show("File Per Batch harus berupa angka lebih dari 0.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                filePerBatchTextbox.Focus();
                return false;
            }

            return true;
        }

    }
}
