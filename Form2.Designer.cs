namespace WinFormsApp26
{
    partial class Form2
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
            btnregstu = new Button();
            btnstulist = new Button();
            SuspendLayout();
            // 
            // btnregstu
            // 
            btnregstu.BackColor = SystemColors.ControlDark;
            btnregstu.Location = new Point(136, 228);
            btnregstu.Name = "btnregstu";
            btnregstu.Size = new Size(217, 59);
            btnregstu.TabIndex = 0;
            btnregstu.Text = "REGISTER STUDENT";
            btnregstu.UseVisualStyleBackColor = false;
            // 
            // btnstulist
            // 
            btnstulist.BackColor = SystemColors.ControlDark;
            btnstulist.Location = new Point(429, 228);
            btnstulist.Name = "btnstulist";
            btnstulist.Size = new Size(217, 59);
            btnstulist.TabIndex = 1;
            btnstulist.Text = "STUDENT LIST";
            btnstulist.UseVisualStyleBackColor = false;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 550);
            Controls.Add(btnstulist);
            Controls.Add(btnregstu);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
        }

        #endregion

        private Button btnregstu;
        private Button btnstulist;
    }
}