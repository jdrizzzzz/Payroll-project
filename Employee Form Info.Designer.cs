namespace Lab4Payroll
{
    partial class Employee_Form_Info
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
            empIDLabel = new Label();
            empFNameLabel = new Label();
            empLNameLabel = new Label();
            empSSNLabel = new Label();
            empHDateLabel = new Label();
            empPIDLabel = new Label();
            empQIDLabel = new Label();
            empDIDLabel = new Label();
            empIDBox = new TextBox();
            empFNameBox = new TextBox();
            empLNameBox = new TextBox();
            empSSNBox = new TextBox();
            empPIDBox = new TextBox();
            empQIDBox = new TextBox();
            empDIDBox = new TextBox();
            addEmpButton = new Button();
            updateEmpButton = new Button();
            searchEmpButton = new Button();
            deleteEmpButton = new Button();
            empHDateBox = new DateTimePicker();
            SuspendLayout();
            // 
            // empIDLabel
            // 
            empIDLabel.AutoSize = true;
            empIDLabel.Location = new Point(53, 77);
            empIDLabel.Name = "empIDLabel";
            empIDLabel.Size = new Size(73, 15);
            empIDLabel.TabIndex = 0;
            empIDLabel.Text = "Employee ID";
            // 
            // empFNameLabel
            // 
            empFNameLabel.AutoSize = true;
            empFNameLabel.Location = new Point(53, 128);
            empFNameLabel.Name = "empFNameLabel";
            empFNameLabel.Size = new Size(149, 15);
            empFNameLabel.TabIndex = 1;
            empFNameLabel.Text = "Enter Employee First Name";
            // 
            // empLNameLabel
            // 
            empLNameLabel.AutoSize = true;
            empLNameLabel.Location = new Point(53, 180);
            empLNameLabel.Name = "empLNameLabel";
            empLNameLabel.Size = new Size(148, 15);
            empLNameLabel.TabIndex = 2;
            empLNameLabel.Text = "Enter Employee Last Name";
            // 
            // empSSNLabel
            // 
            empSSNLabel.AutoSize = true;
            empSSNLabel.Location = new Point(53, 228);
            empSSNLabel.Name = "empSSNLabel";
            empSSNLabel.Size = new Size(113, 15);
            empSSNLabel.TabIndex = 3;
            empSSNLabel.Text = "Enter Employee SSN";
            // 
            // empHDateLabel
            // 
            empHDateLabel.AutoSize = true;
            empHDateLabel.Location = new Point(398, 77);
            empHDateLabel.Name = "empHDateLabel";
            empHDateLabel.Size = new Size(111, 15);
            empHDateLabel.TabIndex = 4;
            empHDateLabel.Text = "Employee Hire Date";
            // 
            // empPIDLabel
            // 
            empPIDLabel.AutoSize = true;
            empPIDLabel.Location = new Point(398, 128);
            empPIDLabel.Name = "empPIDLabel";
            empPIDLabel.Size = new Size(149, 15);
            empPIDLabel.TabIndex = 5;
            empPIDLabel.Text = "Enter Employee Position ID";
            // 
            // empQIDLabel
            // 
            empQIDLabel.AutoSize = true;
            empQIDLabel.Location = new Point(398, 180);
            empQIDLabel.Name = "empQIDLabel";
            empQIDLabel.Size = new Size(131, 15);
            empQIDLabel.TabIndex = 6;
            empQIDLabel.Text = "Enter Employee Qual ID";
            // 
            // empDIDLabel
            // 
            empDIDLabel.AutoSize = true;
            empDIDLabel.Location = new Point(398, 228);
            empDIDLabel.Name = "empDIDLabel";
            empDIDLabel.Size = new Size(131, 15);
            empDIDLabel.TabIndex = 7;
            empDIDLabel.Text = "Enter Employee Dept ID";
            // 
            // empIDBox
            // 
            empIDBox.Location = new Point(218, 77);
            empIDBox.Name = "empIDBox";
            empIDBox.Size = new Size(157, 23);
            empIDBox.TabIndex = 8;
            // 
            // empFNameBox
            // 
            empFNameBox.Location = new Point(218, 124);
            empFNameBox.Name = "empFNameBox";
            empFNameBox.Size = new Size(157, 23);
            empFNameBox.TabIndex = 9;
            // 
            // empLNameBox
            // 
            empLNameBox.Location = new Point(218, 176);
            empLNameBox.Name = "empLNameBox";
            empLNameBox.Size = new Size(157, 23);
            empLNameBox.TabIndex = 10;
            // 
            // empSSNBox
            // 
            empSSNBox.Location = new Point(218, 224);
            empSSNBox.Name = "empSSNBox";
            empSSNBox.Size = new Size(157, 23);
            empSSNBox.TabIndex = 11;
            // 
            // empPIDBox
            // 
            empPIDBox.Location = new Point(558, 128);
            empPIDBox.Name = "empPIDBox";
            empPIDBox.Size = new Size(157, 23);
            empPIDBox.TabIndex = 13;
            // 
            // empQIDBox
            // 
            empQIDBox.Location = new Point(558, 180);
            empQIDBox.Name = "empQIDBox";
            empQIDBox.Size = new Size(157, 23);
            empQIDBox.TabIndex = 14;
            // 
            // empDIDBox
            // 
            empDIDBox.Location = new Point(558, 228);
            empDIDBox.Name = "empDIDBox";
            empDIDBox.Size = new Size(157, 23);
            empDIDBox.TabIndex = 15;
            // 
            // addEmpButton
            // 
            addEmpButton.Location = new Point(38, 291);
            addEmpButton.Name = "addEmpButton";
            addEmpButton.Size = new Size(146, 23);
            addEmpButton.TabIndex = 16;
            addEmpButton.Text = "Add Employee";
            addEmpButton.UseVisualStyleBackColor = true;
            addEmpButton.Click += addEmpButton_Click;
            // 
            // updateEmpButton
            // 
            updateEmpButton.Location = new Point(218, 291);
            updateEmpButton.Name = "updateEmpButton";
            updateEmpButton.Size = new Size(157, 23);
            updateEmpButton.TabIndex = 17;
            updateEmpButton.Text = "Update Employee";
            updateEmpButton.UseVisualStyleBackColor = true;
            updateEmpButton.Click += updateEmpButton_Click;
            // 
            // searchEmpButton
            // 
            searchEmpButton.Location = new Point(408, 291);
            searchEmpButton.Name = "searchEmpButton";
            searchEmpButton.Size = new Size(151, 23);
            searchEmpButton.TabIndex = 18;
            searchEmpButton.Text = "Search Employee";
            searchEmpButton.UseVisualStyleBackColor = true;
            searchEmpButton.Click += searchEmpButton_Click;
            // 
            // deleteEmpButton
            // 
            deleteEmpButton.Location = new Point(592, 291);
            deleteEmpButton.Name = "deleteEmpButton";
            deleteEmpButton.Size = new Size(157, 23);
            deleteEmpButton.TabIndex = 19;
            deleteEmpButton.Text = "Delete Employee";
            deleteEmpButton.UseVisualStyleBackColor = true;
            deleteEmpButton.Click += deleteEmpButton_Click;
            // 
            // empHDateBox
            // 
            empHDateBox.Location = new Point(558, 74);
            empHDateBox.Name = "empHDateBox";
            empHDateBox.Size = new Size(157, 23);
            empHDateBox.TabIndex = 20;
            // 
            // Employee_Form_Info
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(empHDateBox);
            Controls.Add(deleteEmpButton);
            Controls.Add(searchEmpButton);
            Controls.Add(updateEmpButton);
            Controls.Add(addEmpButton);
            Controls.Add(empDIDBox);
            Controls.Add(empQIDBox);
            Controls.Add(empPIDBox);
            Controls.Add(empSSNBox);
            Controls.Add(empLNameBox);
            Controls.Add(empFNameBox);
            Controls.Add(empIDBox);
            Controls.Add(empDIDLabel);
            Controls.Add(empQIDLabel);
            Controls.Add(empPIDLabel);
            Controls.Add(empHDateLabel);
            Controls.Add(empSSNLabel);
            Controls.Add(empLNameLabel);
            Controls.Add(empFNameLabel);
            Controls.Add(empIDLabel);
            Name = "Employee_Form_Info";
            Text = "Employee Form Info";
            Load += Employee_Form_Info_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label empIDLabel;
        private Label empFNameLabel;
        private Label empLNameLabel;
        private Label empSSNLabel;
        private Label empHDateLabel;
        private Label empPIDLabel;
        private Label empQIDLabel;
        private Label empDIDLabel;
        private TextBox empIDBox;
        private TextBox empFNameBox;
        private TextBox empLNameBox;
        private TextBox empSSNBox;
        private TextBox empPIDBox;
        private TextBox empQIDBox;
        private TextBox empDIDBox;
        private Button addEmpButton;
        private Button updateEmpButton;
        private Button searchEmpButton;
        private Button deleteEmpButton;
        private DateTimePicker empHDateBox;
    }
}