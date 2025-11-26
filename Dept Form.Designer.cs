namespace Lab4Payroll
{
    partial class Dept_Form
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
            DeptIDLabel = new Label();
            deptIDBox = new TextBox();
            DeptNameLabel = new Label();
            DeptLocationLabel = new Label();
            deptNameBox = new TextBox();
            deptLocationBox = new TextBox();
            addDeptButton = new Button();
            updateDeptButton = new Button();
            searchDeptButton = new Button();
            deleteDeptButton = new Button();
            SuspendLayout();
            // 
            // DeptIDLabel
            // 
            DeptIDLabel.AutoSize = true;
            DeptIDLabel.Location = new Point(122, 85);
            DeptIDLabel.Name = "DeptIDLabel";
            DeptIDLabel.Size = new Size(84, 15);
            DeptIDLabel.TabIndex = 0;
            DeptIDLabel.Text = "Department ID";
            // 
            // deptIDBox
            // 
            deptIDBox.Location = new Point(269, 82);
            deptIDBox.Name = "deptIDBox";
            deptIDBox.Size = new Size(169, 23);
            deptIDBox.TabIndex = 1;
            // 
            // DeptNameLabel
            // 
            DeptNameLabel.AutoSize = true;
            DeptNameLabel.Location = new Point(122, 131);
            DeptNameLabel.Name = "DeptNameLabel";
            DeptNameLabel.Size = new Size(105, 15);
            DeptNameLabel.TabIndex = 2;
            DeptNameLabel.Text = "Department Name";
            // 
            // DeptLocationLabel
            // 
            DeptLocationLabel.AutoSize = true;
            DeptLocationLabel.Location = new Point(122, 179);
            DeptLocationLabel.Name = "DeptLocationLabel";
            DeptLocationLabel.Size = new Size(119, 15);
            DeptLocationLabel.TabIndex = 3;
            DeptLocationLabel.Text = "Department Location";
            // 
            // deptNameBox
            // 
            deptNameBox.Location = new Point(269, 131);
            deptNameBox.Name = "deptNameBox";
            deptNameBox.Size = new Size(169, 23);
            deptNameBox.TabIndex = 4;
            // 
            // deptLocationBox
            // 
            deptLocationBox.Location = new Point(269, 179);
            deptLocationBox.Name = "deptLocationBox";
            deptLocationBox.Size = new Size(169, 23);
            deptLocationBox.TabIndex = 5;
            // 
            // addDeptButton
            // 
            addDeptButton.Location = new Point(73, 249);
            addDeptButton.Name = "addDeptButton";
            addDeptButton.Size = new Size(133, 23);
            addDeptButton.TabIndex = 6;
            addDeptButton.Text = "Add Department";
            addDeptButton.UseVisualStyleBackColor = true;
            addDeptButton.Click += addDeptButton_Click;
            // 
            // updateDeptButton
            // 
            updateDeptButton.Location = new Point(246, 249);
            updateDeptButton.Name = "updateDeptButton";
            updateDeptButton.Size = new Size(133, 23);
            updateDeptButton.TabIndex = 7;
            updateDeptButton.Text = "Update Department";
            updateDeptButton.UseVisualStyleBackColor = true;
            updateDeptButton.Click += updateDeptButton_Click;
            // 
            // searchDeptButton
            // 
            searchDeptButton.Location = new Point(416, 249);
            searchDeptButton.Name = "searchDeptButton";
            searchDeptButton.Size = new Size(133, 23);
            searchDeptButton.TabIndex = 8;
            searchDeptButton.Text = "Search Department";
            searchDeptButton.UseVisualStyleBackColor = true;
            searchDeptButton.Click += searchDeptButton_Click;
            // 
            // deleteDeptButton
            // 
            deleteDeptButton.Location = new Point(591, 249);
            deleteDeptButton.Name = "deleteDeptButton";
            deleteDeptButton.Size = new Size(133, 23);
            deleteDeptButton.TabIndex = 9;
            deleteDeptButton.Text = "Delete Department";
            deleteDeptButton.UseVisualStyleBackColor = true;
            deleteDeptButton.Click += deleteDeptButton_Click;
            // 
            // Dept_Form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(deleteDeptButton);
            Controls.Add(searchDeptButton);
            Controls.Add(updateDeptButton);
            Controls.Add(addDeptButton);
            Controls.Add(deptLocationBox);
            Controls.Add(deptNameBox);
            Controls.Add(DeptLocationLabel);
            Controls.Add(DeptNameLabel);
            Controls.Add(deptIDBox);
            Controls.Add(DeptIDLabel);
            Name = "Dept_Form";
            Text = "Dept Form";
            Load += Dept_Form_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label DeptIDLabel;
        private TextBox deptIDBox;
        private Label DeptNameLabel;
        private Label DeptLocationLabel;
        private TextBox deptNameBox;
        private TextBox deptLocationBox;
        private Button addDeptButton;
        private Button updateDeptButton;
        private Button searchDeptButton;
        private Button deleteDeptButton;
    }
}