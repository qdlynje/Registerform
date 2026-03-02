namespace WinFormsApp26
{
    partial class RegisterStudent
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
            lblreginfo = new Label();
            label1 = new Label();
            lblfname = new Label();
            lbllname = new Label();
            lblcourse = new Label();
            lblsec = new Label();
            lblage = new Label();
            btnrecord = new Button();
            txtfirstn = new TextBox();
            txtlastn = new TextBox();
            cbcourse = new ComboBox();
            cbsection = new ComboBox();
            txtage = new TextBox();
            SuspendLayout();
            // 
            // lblreginfo
            // 
            lblreginfo.AutoSize = true;
            lblreginfo.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblreginfo.Location = new Point(273, 68);
            lblreginfo.Name = "lblreginfo";
            lblreginfo.Size = new Size(261, 20);
            lblreginfo.TabIndex = 0;
            lblreginfo.Text = "REGISTER STUDENT INFORMATION";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(154, 122);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 1;
            // 
            // lblfname
            // 
            lblfname.AutoSize = true;
            lblfname.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblfname.Location = new Point(179, 142);
            lblfname.Name = "lblfname";
            lblfname.Size = new Size(70, 15);
            lblfname.TabIndex = 2;
            lblfname.Text = "First Name:";
            // 
            // lbllname
            // 
            lbllname.AutoSize = true;
            lbllname.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbllname.Location = new Point(179, 179);
            lbllname.Name = "lbllname";
            lbllname.Size = new Size(68, 15);
            lbllname.TabIndex = 3;
            lbllname.Text = "Last Name:";
            // 
            // lblcourse
            // 
            lblcourse.AutoSize = true;
            lblcourse.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblcourse.Location = new Point(179, 210);
            lblcourse.Name = "lblcourse";
            lblcourse.Size = new Size(48, 15);
            lblcourse.TabIndex = 4;
            lblcourse.Text = "Course:";
            // 
            // lblsec
            // 
            lblsec.AutoSize = true;
            lblsec.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblsec.Location = new Point(179, 242);
            lblsec.Name = "lblsec";
            lblsec.Size = new Size(52, 15);
            lblsec.TabIndex = 5;
            lblsec.Text = "Section:";
            // 
            // lblage
            // 
            lblage.AutoSize = true;
            lblage.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblage.Location = new Point(179, 280);
            lblage.Name = "lblage";
            lblage.Size = new Size(32, 15);
            lblage.TabIndex = 6;
            lblage.Text = "Age:";
            // 
            // btnrecord
            // 
            btnrecord.BackColor = SystemColors.ControlDark;
            btnrecord.Location = new Point(262, 330);
            btnrecord.Name = "btnrecord";
            btnrecord.Size = new Size(252, 40);
            btnrecord.TabIndex = 7;
            btnrecord.Text = "SAVE RECORD";
            btnrecord.UseVisualStyleBackColor = false;
            // 
            // txtfirstn
            // 
            txtfirstn.Location = new Point(255, 139);
            txtfirstn.Name = "txtfirstn";
            txtfirstn.Size = new Size(252, 23);
            txtfirstn.TabIndex = 8;
            // 
            // txtlastn
            // 
            txtlastn.Location = new Point(255, 179);
            txtlastn.Name = "txtlastn";
            txtlastn.Size = new Size(252, 23);
            txtlastn.TabIndex = 9;
            // 
            // cbcourse
            // 
            cbcourse.FormattingEnabled = true;
            cbcourse.Location = new Point(255, 208);
            cbcourse.Name = "cbcourse";
            cbcourse.Size = new Size(252, 23);
            cbcourse.TabIndex = 10;
            // 
            // cbsection
            // 
            cbsection.FormattingEnabled = true;
            cbsection.Location = new Point(255, 239);
            cbsection.Name = "cbsection";
            cbsection.Size = new Size(252, 23);
            cbsection.TabIndex = 11;
            // 
            // txtage
            // 
            txtage.Location = new Point(255, 280);
            txtage.Name = "txtage";
            txtage.Size = new Size(252, 23);
            txtage.TabIndex = 12;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtage);
            Controls.Add(cbsection);
            Controls.Add(cbcourse);
            Controls.Add(txtlastn);
            Controls.Add(txtfirstn);
            Controls.Add(btnrecord);
            Controls.Add(lblage);
            Controls.Add(lblsec);
            Controls.Add(lblcourse);
            Controls.Add(lbllname);
            Controls.Add(lblfname);
            Controls.Add(label1);
            Controls.Add(lblreginfo);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblreginfo;
        private Label label1;
        private Label lblfname;
        private Label lbllname;
        private Label lblcourse;
        private Label lblsec;
        private Label lblage;
        private Button btnrecord;
        private TextBox txtfirstn;
        private TextBox txtlastn;
        private ComboBox cbcourse;
        private ComboBox cbsection;
        private TextBox txtage;
    }
}