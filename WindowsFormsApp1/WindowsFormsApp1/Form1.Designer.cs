namespace WindowsFormsApp1
{
    partial class Form1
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
            this.back_BTW = new System.Windows.Forms.Button();
            this.next_BTW = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // back_BTW
            // 
            this.back_BTW.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.back_BTW.ForeColor = System.Drawing.Color.White;
            this.back_BTW.Location = new System.Drawing.Point(275, 575);
            this.back_BTW.Name = "back_BTW";
            this.back_BTW.Size = new System.Drawing.Size(91, 42);
            this.back_BTW.TabIndex = 0;
            this.back_BTW.Text = "Back";
            this.back_BTW.UseVisualStyleBackColor = false;
            this.back_BTW.Click += new System.EventHandler(this.button1_Click);
            // 
            // next_BTW
            // 
            this.next_BTW.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.next_BTW.ForeColor = System.Drawing.Color.White;
            this.next_BTW.Location = new System.Drawing.Point(666, 575);
            this.next_BTW.Name = "next_BTW";
            this.next_BTW.Size = new System.Drawing.Size(74, 42);
            this.next_BTW.TabIndex = 1;
            this.next_BTW.Text = "Next";
            this.next_BTW.UseVisualStyleBackColor = false;
            this.next_BTW.Click += new System.EventHandler(this.next_BTW_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsApp1.Properties.Resources._3;
            this.pictureBox1.Location = new System.Drawing.Point(156, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(735, 524);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(936, 825);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.next_BTW);
            this.Controls.Add(this.back_BTW);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button back_BTW;
        private System.Windows.Forms.Button next_BTW;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

