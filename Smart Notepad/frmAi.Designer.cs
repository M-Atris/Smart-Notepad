namespace Smart_Notepad
{
    partial class frmAi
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
            this.lbTool = new System.Windows.Forms.Label();
            this.rtbSourceText = new System.Windows.Forms.RichTextBox();
            this.rtbTextAfter = new System.Windows.Forms.RichTextBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.button2 = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbTool
            // 
            this.lbTool.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTool.AutoSize = true;
            this.lbTool.Font = new System.Drawing.Font("Helvetica Rounded", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTool.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbTool.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbTool.Location = new System.Drawing.Point(262, -7);
            this.lbTool.Name = "lbTool";
            this.lbTool.Size = new System.Drawing.Size(99, 44);
            this.lbTool.TabIndex = 0;
            this.lbTool.Text = "Fixly";
            // 
            // rtbSourceText
            // 
            this.rtbSourceText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbSourceText.BackColor = System.Drawing.Color.White;
            this.rtbSourceText.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.rtbSourceText.Location = new System.Drawing.Point(17, 42);
            this.rtbSourceText.Name = "rtbSourceText";
            this.rtbSourceText.ReadOnly = true;
            this.rtbSourceText.Size = new System.Drawing.Size(584, 285);
            this.rtbSourceText.TabIndex = 4;
            this.rtbSourceText.Text = "";
            // 
            // rtbTextAfter
            // 
            this.rtbTextAfter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbTextAfter.BackColor = System.Drawing.Color.White;
            this.rtbTextAfter.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.rtbTextAfter.Location = new System.Drawing.Point(17, 342);
            this.rtbTextAfter.Name = "rtbTextAfter";
            this.rtbTextAfter.ReadOnly = true;
            this.rtbTextAfter.Size = new System.Drawing.Size(584, 285);
            this.rtbTextAfter.TabIndex = 5;
            this.rtbTextAfter.Text = "Ai Typing PleaseWait....";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox2.Image = global::Smart_Notepad.Properties.Resources.Left_Abstract_31_BY_NINJA_3_0;
            this.pictureBox2.Location = new System.Drawing.Point(-75, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(732, 17);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 9;
            this.pictureBox2.TabStop = false;
            // 
            // button2
            // 
            this.button2.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.button2.BackgroundImage = global::Smart_Notepad.Properties.Resources.Cancel;
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(329, 618);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(125, 68);
            this.button2.TabIndex = 7;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            this.button2.MouseLeave += new System.EventHandler(this.BtnsUnHover);
            this.button2.MouseHover += new System.EventHandler(this.BtnsHover);
            // 
            // btnApply
            // 
            this.btnApply.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnApply.BackgroundImage = global::Smart_Notepad.Properties.Resources.ApplyText;
            this.btnApply.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnApply.FlatAppearance.BorderSize = 0;
            this.btnApply.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnApply.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnApply.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApply.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApply.Location = new System.Drawing.Point(460, 618);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(141, 68);
            this.btnApply.TabIndex = 6;
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            this.btnApply.MouseLeave += new System.EventHandler(this.BtnsUnHover);
            this.btnApply.MouseHover += new System.EventHandler(this.BtnsHover);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.rtbSourceText);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.rtbTextAfter);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.btnApply);
            this.panel1.Location = new System.Drawing.Point(7, 37);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(637, 714);
            this.panel1.TabIndex = 10;
            // 
            // frmAi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(650, 769);
            this.Controls.Add(this.lbTool);
            this.Controls.Add(this.panel1);
            this.Name = "frmAi";
            this.Text = "Smart Noepad";
            this.Load += new System.EventHandler(this.frmAi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbTool;
        private System.Windows.Forms.RichTextBox rtbSourceText;
        private System.Windows.Forms.RichTextBox rtbTextAfter;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel panel1;
    }
}