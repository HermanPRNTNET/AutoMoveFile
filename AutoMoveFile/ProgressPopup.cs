using AutoMoveFile.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AutoMoveFile
{
    public partial class ProgressPopup : Form
    {
        public ProgressPopup()
        {
            InitializeComponent();
        }

        public void UpdateProgress(ProgressReport report)
        {
            if (InvokeRequired)
            {
                Invoke(() => UpdateProgress(report));
                return;
            }

            lblTotal.Text = report.TotalFiles.ToString();
            lblProcessed.Text = report.ProcessedFiles.ToString();
            lblRemaining.Text = report.RemainingFiles.ToString();
            lblCurrent.Text = report.CurrentFile;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {

        }
    }
}
