namespace WinFormsApp26
{
    partial class StudentList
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
            txtmasterlist = new Label();
            txtmasterl = new TextBox();
            btnsearch = new Button();
            btnrefresh = new Button();
            dataGridView1 = new DataGridView();
            lblupstu = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // txtmasterlist
            // 
            txtmasterlist.AutoSize = true;
            txtmasterlist.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtmasterlist.Location = new Point(53, 55);
            txtmasterlist.Name = "txtmasterlist";
            txtmasterlist.Size = new Size(152, 17);
            txtmasterlist.TabIndex = 0;
            txtmasterlist.Text = "STUDENT MASTER LIST";
            txtmasterlist.Click += txtmasterlist_Click;
            // 
            // txtmasterl
            // 
            txtmasterl.Location = new Point(50, 98);
            txtmasterl.Name = "txtmasterl";
            txtmasterl.Size = new Size(155, 23);
            txtmasterl.TabIndex = 1;
            // 
            // btnsearch
            // 
            btnsearch.BackColor = SystemColors.ActiveBorder;
            btnsearch.Location = new Point(211, 89);
            btnsearch.Name = "btnsearch";
            btnsearch.Size = new Size(90, 39);
            btnsearch.TabIndex = 2;
            btnsearch.Text = "SEARCH";
            btnsearch.UseVisualStyleBackColor = false;
            // 
            // btnrefresh
            // 
            btnrefresh.BackColor = SystemColors.ActiveBorder;
            btnrefresh.Location = new Point(327, 45);
            btnrefresh.Name = "btnrefresh";
            btnrefresh.Size = new Size(90, 39);
            btnrefresh.TabIndex = 3;
            btnrefresh.Text = "REFRESH";
            btnrefresh.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(50, 150);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(367, 243);
            dataGridView1.TabIndex = 4;
            // 
            // lblupstu
            // 
            lblupstu.AutoSize = true;
            lblupstu.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblupstu.Location = new Point(515, 55);
            lblupstu.Name = "lblupstu";
            lblupstu.Size = new Size(216, 17);
            lblupstu.TabIndex = 5;
            lblupstu.Text = "UPDATE STUDENT INFORMATION";
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblupstu);
            Controls.Add(dataGridView1);
            Controls.Add(btnrefresh);
            Controls.Add(btnsearch);
            Controls.Add(txtmasterl);
            Controls.Add(txtmasterlist);
            Name = "StudentList";
            Text = "StudentList";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtmasterlist;
        private TextBox txtmasterl;
        private Button btnsearch;
        private Button btnrefresh;
        private DataGridView dataGridView1;
        private Label lblupstu;
    }
}