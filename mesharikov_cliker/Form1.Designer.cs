namespace mesharikov_cliker
{
    partial class Form1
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
            pictureBox1 = new PictureBox();
            shetchik = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.photo_5402503198750219592_x_1;
            pictureBox1.Location = new Point(145, 104);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1028, 1027);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // shetchik
            // 
            shetchik.AutoSize = true;
            shetchik.Font = new Font("Segoe UI", 22F);
            shetchik.Location = new Point(637, 35);
            shetchik.Name = "shetchik";
            shetchik.Size = new Size(97, 41);
            shetchik.TabIndex = 1;
            shetchik.Text = "label1";
            shetchik.Click += shetchik_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1320, 936);
            Controls.Add(shetchik);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "мещеряков кликер";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label shetchik;
    }
}
