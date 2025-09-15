namespace Week4Assign4._1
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
            dataGridView1 = new DataGridView();
            btnAdd = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtMobile = new TextBox();
            txtWork = new TextBox();
            txtAddress = new TextBox();
            txtSearch = new TextBox();
            btnNew = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(59, 35);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 102;
            dataGridView1.Size = new Size(1966, 1124);
            dataGridView1.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(369, 1188);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(188, 58);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(672, 1188);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(188, 58);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(1054, 1188);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(188, 58);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(74, 1283);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(250, 47);
            txtFirstName.TabIndex = 4;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(369, 1292);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(250, 47);
            txtLastName.TabIndex = 5;
            // 
            // txtMobile
            // 
            txtMobile.Location = new Point(662, 1293);
            txtMobile.Name = "txtMobile";
            txtMobile.Size = new Size(250, 47);
            txtMobile.TabIndex = 6;
            // 
            // txtWork
            // 
            txtWork.Location = new Point(952, 1298);
            txtWork.Name = "txtWork";
            txtWork.Size = new Size(250, 47);
            txtWork.TabIndex = 7;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(1259, 1298);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(250, 47);
            txtAddress.TabIndex = 8;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(1562, 1292);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(250, 47);
            txtSearch.TabIndex = 9;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(84, 1188);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(188, 58);
            btnNew.TabIndex = 10;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(77, 1357);
            label1.Name = "label1";
            label1.Size = new Size(160, 41);
            label1.TabIndex = 11;
            label1.Text = "First Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(367, 1367);
            label2.Name = "label2";
            label2.Size = new Size(157, 41);
            label2.TabIndex = 12;
            label2.Text = "Last Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(669, 1359);
            label3.Name = "label3";
            label3.Size = new Size(111, 41);
            label3.TabIndex = 13;
            label3.Text = "Mobile";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(960, 1362);
            label4.Name = "label4";
            label4.Size = new Size(88, 41);
            label4.TabIndex = 14;
            label4.Text = "Work";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1257, 1361);
            label5.Name = "label5";
            label5.Size = new Size(125, 41);
            label5.TabIndex = 15;
            label5.Text = "Address";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(1565, 1359);
            label6.Name = "label6";
            label6.Size = new Size(106, 41);
            label6.TabIndex = 16;
            label6.Text = "Search";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2261, 1635);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnNew);
            Controls.Add(txtSearch);
            Controls.Add(txtAddress);
            Controls.Add(txtWork);
            Controls.Add(txtMobile);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnSearch;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtMobile;
        private TextBox txtWork;
        private TextBox txtAddress;
        private TextBox txtSearch;
        private Button btnNew;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}
