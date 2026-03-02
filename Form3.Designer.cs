namespace WinFormsApp26
{
    partial class Form3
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
            lbluser = new Label();
            lblpass = new Label();
            txtusername = new TextBox();
            txtpassword = new TextBox();
            btnlogin = new Button();
            SuspendLayout();
            // 
            // lbluser
            // 
            lbluser.AutoSize = true;
            lbluser.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbluser.Location = new Point(141, 134);
            lbluser.Name = "lbluser";
            lbluser.Size = new Size(67, 15);
            lbluser.TabIndex = 0;
            lbluser.Text = "Username:";
            // 
            // lblpass
            // 
            lblpass.AutoSize = true;
            lblpass.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblpass.Location = new Point(141, 177);
            lblpass.Name = "lblpass";
            lblpass.Size = new Size(62, 15);
            lblpass.TabIndex = 1;
            lblpass.Text = "Password:";
            // 
            // txtusername
            // 
            txtusername.Location = new Point(214, 131);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(187, 23);
            txtusername.TabIndex = 2;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(214, 177);
            txtpassword.Name = "txtpassword";
            txtpassword.Size = new Size(187, 23);
            txtpassword.TabIndex = 3;
            // 
            // btnlogin
            // 
            btnlogin.BackColor = Color.LightGray;
            btnlogin.Location = new Point(214, 223);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(187, 33);
            btnlogin.TabIndex = 4;
            btnlogin.Text = "LOGIN";
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Click += btnlogin_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnlogin);
            Controls.Add(txtpassword);
            Controls.Add(txtusername);
            Controls.Add(lblpass);
            Controls.Add(lbluser);
            Name = "Form3";
            Text = "Form3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbluser;
        private Label lblpass;
        private TextBox txtusername;
        private TextBox txtpassword;
        private Button btnlogin;
    }
}