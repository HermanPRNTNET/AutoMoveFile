namespace AutoMoveFile
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            runProcessButton = new Button();
            copyFileRadioB = new RadioButton();
            cutfileRadioB = new RadioButton();
            label1 = new Label();
            destinationLabel = new Label();
            textBoxSource = new TextBox();
            textBoxDestination = new TextBox();
            browseSourceButton = new Button();
            browserDestinationButton = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            skipRadio = new RadioButton();
            overwriteRadio = new RadioButton();
            renameRadio = new RadioButton();
            filePerBatchLabel = new Label();
            filePerBatchTextbox = new TextBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // runProcessButton
            // 
            runProcessButton.Location = new Point(30, 384);
            runProcessButton.Name = "runProcessButton";
            runProcessButton.Size = new Size(135, 29);
            runProcessButton.TabIndex = 0;
            runProcessButton.Text = "Run Process";
            runProcessButton.UseVisualStyleBackColor = true;
            runProcessButton.Click += runProcessButton_Click;
            // 
            // copyFileRadioB
            // 
            copyFileRadioB.AutoSize = true;
            copyFileRadioB.Location = new Point(6, 6);
            copyFileRadioB.Name = "copyFileRadioB";
            copyFileRadioB.Size = new Size(91, 24);
            copyFileRadioB.TabIndex = 1;
            copyFileRadioB.TabStop = true;
            copyFileRadioB.Text = "Copy File";
            copyFileRadioB.UseVisualStyleBackColor = true;
            // 
            // cutfileRadioB
            // 
            cutfileRadioB.AutoSize = true;
            cutfileRadioB.Location = new Point(6, 36);
            cutfileRadioB.Name = "cutfileRadioB";
            cutfileRadioB.Size = new Size(79, 24);
            cutfileRadioB.TabIndex = 2;
            cutfileRadioB.TabStop = true;
            cutfileRadioB.Text = "Cut File";
            cutfileRadioB.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 36);
            label1.Name = "label1";
            label1.Size = new Size(86, 20);
            label1.TabIndex = 3;
            label1.Text = "Path Source";
            // 
            // destinationLabel
            // 
            destinationLabel.AutoSize = true;
            destinationLabel.Location = new Point(30, 82);
            destinationLabel.Name = "destinationLabel";
            destinationLabel.Size = new Size(113, 20);
            destinationLabel.TabIndex = 4;
            destinationLabel.Text = "Path Destinaton";
            // 
            // textBoxSource
            // 
            textBoxSource.Location = new Point(158, 33);
            textBoxSource.Name = "textBoxSource";
            textBoxSource.Size = new Size(295, 27);
            textBoxSource.TabIndex = 5;
            // 
            // textBoxDestination
            // 
            textBoxDestination.Location = new Point(158, 79);
            textBoxDestination.Name = "textBoxDestination";
            textBoxDestination.Size = new Size(295, 27);
            textBoxDestination.TabIndex = 6;
            // 
            // browseSourceButton
            // 
            browseSourceButton.Location = new Point(459, 33);
            browseSourceButton.Name = "browseSourceButton";
            browseSourceButton.Size = new Size(94, 29);
            browseSourceButton.TabIndex = 7;
            browseSourceButton.Text = "Browse";
            browseSourceButton.UseVisualStyleBackColor = true;
            browseSourceButton.Click += browseSourceButton_Click;
            // 
            // browserDestinationButton
            // 
            browserDestinationButton.Location = new Point(459, 79);
            browserDestinationButton.Name = "browserDestinationButton";
            browserDestinationButton.Size = new Size(94, 29);
            browserDestinationButton.TabIndex = 8;
            browserDestinationButton.Text = "Browse";
            browserDestinationButton.UseVisualStyleBackColor = true;
            browserDestinationButton.Click += browserDestinationButton_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(30, 173);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(231, 188);
            tabControl1.TabIndex = 11;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(copyFileRadioB);
            tabPage1.Controls.Add(cutfileRadioB);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(223, 155);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Move Method";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(renameRadio);
            tabPage2.Controls.Add(overwriteRadio);
            tabPage2.Controls.Add(skipRadio);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(223, 155);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Duplicate Action";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // skipRadio
            // 
            skipRadio.AutoSize = true;
            skipRadio.Location = new Point(6, 6);
            skipRadio.Name = "skipRadio";
            skipRadio.Size = new Size(58, 24);
            skipRadio.TabIndex = 0;
            skipRadio.TabStop = true;
            skipRadio.Text = "Skip";
            skipRadio.UseVisualStyleBackColor = true;
            // 
            // overwriteRadio
            // 
            overwriteRadio.AutoSize = true;
            overwriteRadio.Location = new Point(6, 36);
            overwriteRadio.Name = "overwriteRadio";
            overwriteRadio.Size = new Size(94, 24);
            overwriteRadio.TabIndex = 1;
            overwriteRadio.TabStop = true;
            overwriteRadio.Text = "Overwrite";
            overwriteRadio.UseVisualStyleBackColor = true;
            // 
            // renameRadio
            // 
            renameRadio.AutoSize = true;
            renameRadio.Location = new Point(6, 66);
            renameRadio.Name = "renameRadio";
            renameRadio.Size = new Size(84, 24);
            renameRadio.TabIndex = 2;
            renameRadio.TabStop = true;
            renameRadio.Text = "Rename";
            renameRadio.UseVisualStyleBackColor = true;
            // 
            // filePerBatchLabel
            // 
            filePerBatchLabel.AutoSize = true;
            filePerBatchLabel.Location = new Point(30, 125);
            filePerBatchLabel.Name = "filePerBatchLabel";
            filePerBatchLabel.Size = new Size(99, 20);
            filePerBatchLabel.TabIndex = 12;
            filePerBatchLabel.Text = "File per Batch";
            // 
            // filePerBatchTextbox
            // 
            filePerBatchTextbox.Location = new Point(158, 118);
            filePerBatchTextbox.Name = "filePerBatchTextbox";
            filePerBatchTextbox.Size = new Size(127, 27);
            filePerBatchTextbox.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(filePerBatchTextbox);
            Controls.Add(filePerBatchLabel);
            Controls.Add(tabControl1);
            Controls.Add(browserDestinationButton);
            Controls.Add(browseSourceButton);
            Controls.Add(textBoxDestination);
            Controls.Add(textBoxSource);
            Controls.Add(destinationLabel);
            Controls.Add(label1);
            Controls.Add(runProcessButton);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button runProcessButton;
        private RadioButton copyFileRadioB;
        private RadioButton cutfileRadioB;
        private Label label1;
        private Label destinationLabel;
        private TextBox textBoxSource;
        private TextBox textBoxDestination;
        private Button browseSourceButton;
        private Button browserDestinationButton;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private RadioButton renameRadio;
        private RadioButton overwriteRadio;
        private RadioButton skipRadio;
        private Label filePerBatchLabel;
        private TextBox filePerBatchTextbox;
    }
}
