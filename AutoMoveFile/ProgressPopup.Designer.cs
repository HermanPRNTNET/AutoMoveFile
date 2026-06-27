namespace AutoMoveFile
{
    partial class ProgressPopup
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cancelButton = new Button();
            lblTotal = new Label();
            lblProcessed = new Label();
            lblRemaining = new Label();
            lblCurrent = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            SuspendLayout();
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(221, 238);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(148, 29);
            cancelButton.TabIndex = 0;
            cancelButton.Text = "Cancel Process";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(157, 62);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(77, 20);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "Total File1";
            // 
            // lblProcessed
            // 
            lblProcessed.AutoSize = true;
            lblProcessed.Location = new Point(157, 96);
            lblProcessed.Name = "lblProcessed";
            lblProcessed.Size = new Size(75, 20);
            lblProcessed.TabIndex = 2;
            lblProcessed.Text = "Processed";
            // 
            // lblRemaining
            // 
            lblRemaining.AutoSize = true;
            lblRemaining.Location = new Point(157, 129);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(80, 20);
            lblRemaining.TabIndex = 3;
            lblRemaining.Text = "Remaining";
            // 
            // lblCurrent
            // 
            lblCurrent.AutoSize = true;
            lblCurrent.Location = new Point(157, 161);
            lblCurrent.Name = "lblCurrent";
            lblCurrent.Size = new Size(57, 20);
            lblCurrent.TabIndex = 4;
            lblCurrent.Text = "Current";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(36, 161);
            label5.Name = "label5";
            label5.Size = new Size(84, 20);
            label5.TabIndex = 8;
            label5.Text = "Current File";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(36, 129);
            label6.Name = "label6";
            label6.Size = new Size(80, 20);
            label6.TabIndex = 7;
            label6.Text = "Remaining";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(36, 96);
            label7.Name = "label7";
            label7.Size = new Size(75, 20);
            label7.TabIndex = 6;
            label7.Text = "Processed";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(36, 62);
            label8.Name = "label8";
            label8.Size = new Size(69, 20);
            label8.TabIndex = 5;
            label8.Text = "Total File";
            // 
            // ProgressPopup
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(567, 279);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(lblCurrent);
            Controls.Add(lblRemaining);
            Controls.Add(lblProcessed);
            Controls.Add(lblTotal);
            Controls.Add(cancelButton);
            Name = "ProgressPopup";
            Text = "ProgressPopup";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button cancelButton;
        private Label lblTotal;
        private Label lblProcessed;
        private Label lblRemaining;
        private Label lblCurrent;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
    }
}