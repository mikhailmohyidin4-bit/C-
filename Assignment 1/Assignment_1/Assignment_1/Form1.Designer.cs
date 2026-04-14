namespace Assignment_1
{
    partial class form_main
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(form_main));
            this.label1 = new System.Windows.Forms.Label();
            this.picBx = new System.Windows.Forms.PictureBox();
            this.imgListCafe = new System.Windows.Forms.ImageList(this.components);
            this.btnPrevImage = new System.Windows.Forms.Button();
            this.btnChangeColor = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblUsernamne = new System.Windows.Forms.Label();
            this.lblpass = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnNextImage = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.comment = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.picBx)).BeginInit();
            this.comment.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label1.Font = new System.Drawing.Font("Showcard Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(98, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(409, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "Welcome to The C Sharp Cafe";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // picBx
            // 
            this.picBx.Location = new System.Drawing.Point(182, 80);
            this.picBx.Name = "picBx";
            this.picBx.Size = new System.Drawing.Size(256, 256);
            this.picBx.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBx.TabIndex = 1;
            this.picBx.TabStop = false;
            // 
            // imgListCafe
            // 
            this.imgListCafe.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgListCafe.ImageStream")));
            this.imgListCafe.TransparentColor = System.Drawing.Color.Transparent;
            this.imgListCafe.Images.SetKeyName(0, "cafe_1.jpg");
            this.imgListCafe.Images.SetKeyName(1, "cafe_2.jpeg");
            this.imgListCafe.Images.SetKeyName(2, "cafe_3.jpg");
            // 
            // btnPrevImage
            // 
            this.btnPrevImage.Location = new System.Drawing.Point(41, 305);
            this.btnPrevImage.Name = "btnPrevImage";
            this.btnPrevImage.Size = new System.Drawing.Size(111, 59);
            this.btnPrevImage.TabIndex = 3;
            this.btnPrevImage.Text = "Prev Image";
            this.btnPrevImage.UseVisualStyleBackColor = true;
            this.btnPrevImage.Click += new System.EventHandler(this.btnPrevImage_Click);
            // 
            // btnChangeColor
            // 
            this.btnChangeColor.Location = new System.Drawing.Point(130, 465);
            this.btnChangeColor.Name = "btnChangeColor";
            this.btnChangeColor.Size = new System.Drawing.Size(410, 59);
            this.btnChangeColor.TabIndex = 4;
            this.btnChangeColor.Text = "Change Background Color";
            this.btnChangeColor.UseVisualStyleBackColor = true;
            this.btnChangeColor.Click += new System.EventHandler(this.btnChangeColor_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(1026, 474);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(126, 50);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblUsernamne
            // 
            this.lblUsernamne.AutoSize = true;
            this.lblUsernamne.Location = new System.Drawing.Point(820, 58);
            this.lblUsernamne.Name = "lblUsernamne";
            this.lblUsernamne.Size = new System.Drawing.Size(97, 24);
            this.lblUsernamne.TabIndex = 6;
            this.lblUsernamne.Text = "Username";
            // 
            // lblpass
            // 
            this.lblpass.AutoSize = true;
            this.lblpass.Location = new System.Drawing.Point(820, 98);
            this.lblpass.Name = "lblpass";
            this.lblpass.Size = new System.Drawing.Size(92, 24);
            this.lblpass.TabIndex = 7;
            this.lblpass.Text = "Password";
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(920, 55);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(222, 29);
            this.txtUsername.TabIndex = 8;
            this.txtUsername.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(920, 95);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(222, 29);
            this.txtPassword.TabIndex = 9;
            // 
            // btnNextImage
            // 
            this.btnNextImage.Location = new System.Drawing.Point(470, 305);
            this.btnNextImage.Name = "btnNextImage";
            this.btnNextImage.Size = new System.Drawing.Size(116, 59);
            this.btnNextImage.TabIndex = 2;
            this.btnNextImage.Text = "Next Image";
            this.btnNextImage.UseVisualStyleBackColor = true;
            this.btnNextImage.Click += new System.EventHandler(this.btnNextImage_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(874, 159);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(116, 59);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(1026, 159);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(116, 59);
            this.btnLogin.TabIndex = 11;
            this.btnLogin.Text = "Log In";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(6, 28);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox1.Size = new System.Drawing.Size(243, 112);
            this.textBox1.TabIndex = 12;
            // 
            // comment
            // 
            this.comment.Controls.Add(this.textBox1);
            this.comment.Location = new System.Drawing.Point(887, 253);
            this.comment.Name = "comment";
            this.comment.Size = new System.Drawing.Size(255, 146);
            this.comment.TabIndex = 13;
            this.comment.TabStop = false;
            this.comment.Text = "Comments";
            // 
            // form_main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 545);
            this.Controls.Add(this.comment);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblpass);
            this.Controls.Add(this.lblUsernamne);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnChangeColor);
            this.Controls.Add(this.btnPrevImage);
            this.Controls.Add(this.btnNextImage);
            this.Controls.Add(this.picBx);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "form_main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form Main";
            ((System.ComponentModel.ISupportInitialize)(this.picBx)).EndInit();
            this.comment.ResumeLayout(false);
            this.comment.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox picBx;
        private System.Windows.Forms.ImageList imgListCafe;
        private System.Windows.Forms.Button btnPrevImage;
        private System.Windows.Forms.Button btnChangeColor;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblUsernamne;
        private System.Windows.Forms.Label lblpass;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnNextImage;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.GroupBox comment;
    }
}

