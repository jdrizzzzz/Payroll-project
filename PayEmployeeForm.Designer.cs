namespace Lab4Payroll
{
    partial class PayEmployeeForm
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
            PempIDLabel = new Label();
            PempFNameLabel = new Label();
            PempLNameLabel = new Label();
            PempSSNLabel = new Label();
            PempHDateLabel = new Label();
            PempPIDLabel = new Label();
            PempQIDLabel = new Label();
            PempDIDLabel = new Label();
            PempMonthLabel = new Label();
            PempYearLabel = new Label();
            PempWHourLabel = new Label();
            PempRHourLabel = new Label();
            TotIncomeLabel = new Label();
            TotNetLabel = new Label();
            PempIDBox = new TextBox();
            PempFNameBox = new TextBox();
            PempLNameBox = new TextBox();
            PempSSNBox = new TextBox();
            PempPIDBox = new TextBox();
            PempQIDBox = new TextBox();
            PempDIDBox = new TextBox();
            PempYearBox = new TextBox();
            PempWHourBox = new TextBox();
            PempRHourBox = new TextBox();
            TotIncomeBox = new TextBox();
            TotNetBox = new TextBox();
            caclButton = new Button();
            SearchEmpButton = new Button();
            resetButton = new Button();
            PempMonthComboBox = new ComboBox();
            PempHDateBox = new DateTimePicker();
            SuspendLayout();
            // 
            // PempIDLabel
            // 
            PempIDLabel.AutoSize = true;
            PempIDLabel.Location = new Point(41, 62);
            PempIDLabel.Name = "PempIDLabel";
            PempIDLabel.Size = new Size(73, 15);
            PempIDLabel.TabIndex = 0;
            PempIDLabel.Text = "Employee ID";
            // 
            // PempFNameLabel
            // 
            PempFNameLabel.AutoSize = true;
            PempFNameLabel.Location = new Point(41, 99);
            PempFNameLabel.Name = "PempFNameLabel";
            PempFNameLabel.Size = new Size(149, 15);
            PempFNameLabel.TabIndex = 1;
            PempFNameLabel.Text = "Enter Employee First Name";
            // 
            // PempLNameLabel
            // 
            PempLNameLabel.AutoSize = true;
            PempLNameLabel.Location = new Point(41, 138);
            PempLNameLabel.Name = "PempLNameLabel";
            PempLNameLabel.Size = new Size(148, 15);
            PempLNameLabel.TabIndex = 2;
            PempLNameLabel.Text = "Enter Employee Last Name";
            // 
            // PempSSNLabel
            // 
            PempSSNLabel.AutoSize = true;
            PempSSNLabel.Location = new Point(41, 180);
            PempSSNLabel.Name = "PempSSNLabel";
            PempSSNLabel.Size = new Size(113, 15);
            PempSSNLabel.TabIndex = 3;
            PempSSNLabel.Text = "Enter Employee SSN";
            // 
            // PempHDateLabel
            // 
            PempHDateLabel.AutoSize = true;
            PempHDateLabel.Location = new Point(41, 217);
            PempHDateLabel.Name = "PempHDateLabel";
            PempHDateLabel.Size = new Size(111, 15);
            PempHDateLabel.TabIndex = 4;
            PempHDateLabel.Text = "Employee Hire Date";
            // 
            // PempPIDLabel
            // 
            PempPIDLabel.AutoSize = true;
            PempPIDLabel.Location = new Point(41, 254);
            PempPIDLabel.Name = "PempPIDLabel";
            PempPIDLabel.Size = new Size(149, 15);
            PempPIDLabel.TabIndex = 5;
            PempPIDLabel.Text = "Enter Employee Position ID";
            // 
            // PempQIDLabel
            // 
            PempQIDLabel.AutoSize = true;
            PempQIDLabel.Location = new Point(41, 291);
            PempQIDLabel.Name = "PempQIDLabel";
            PempQIDLabel.Size = new Size(131, 15);
            PempQIDLabel.TabIndex = 6;
            PempQIDLabel.Text = "Enter Employee Qual ID";
            // 
            // PempDIDLabel
            // 
            PempDIDLabel.AutoSize = true;
            PempDIDLabel.Location = new Point(41, 328);
            PempDIDLabel.Name = "PempDIDLabel";
            PempDIDLabel.Size = new Size(131, 15);
            PempDIDLabel.TabIndex = 7;
            PempDIDLabel.Text = "Enter Employee Dept ID";
            // 
            // PempMonthLabel
            // 
            PempMonthLabel.AutoSize = true;
            PempMonthLabel.Location = new Point(424, 137);
            PempMonthLabel.Name = "PempMonthLabel";
            PempMonthLabel.Size = new Size(43, 15);
            PempMonthLabel.TabIndex = 8;
            PempMonthLabel.Text = "Month";
            // 
            // PempYearLabel
            // 
            PempYearLabel.AutoSize = true;
            PempYearLabel.Location = new Point(424, 176);
            PempYearLabel.Name = "PempYearLabel";
            PempYearLabel.Size = new Size(29, 15);
            PempYearLabel.TabIndex = 9;
            PempYearLabel.Text = "Year";
            // 
            // PempWHourLabel
            // 
            PempWHourLabel.AutoSize = true;
            PempWHourLabel.Location = new Point(424, 218);
            PempWHourLabel.Name = "PempWHourLabel";
            PempWHourLabel.Size = new Size(137, 15);
            PempWHourLabel.TabIndex = 10;
            PempWHourLabel.Text = "Employee Working Hour";
            // 
            // PempRHourLabel
            // 
            PempRHourLabel.AutoSize = true;
            PempRHourLabel.Location = new Point(424, 255);
            PempRHourLabel.Name = "PempRHourLabel";
            PempRHourLabel.Size = new Size(145, 15);
            PempRHourLabel.TabIndex = 11;
            PempRHourLabel.Text = "Enter Employee Rate Hour";
            // 
            // TotIncomeLabel
            // 
            TotIncomeLabel.AutoSize = true;
            TotIncomeLabel.Location = new Point(424, 292);
            TotIncomeLabel.Name = "TotIncomeLabel";
            TotIncomeLabel.Size = new Size(76, 15);
            TotIncomeLabel.TabIndex = 12;
            TotIncomeLabel.Text = "Total Income";
            // 
            // TotNetLabel
            // 
            TotNetLabel.AutoSize = true;
            TotNetLabel.Location = new Point(424, 329);
            TotNetLabel.Name = "TotNetLabel";
            TotNetLabel.Size = new Size(55, 15);
            TotNetLabel.TabIndex = 13;
            TotNetLabel.Text = "Total Net";
            // 
            // PempIDBox
            // 
            PempIDBox.Location = new Point(224, 54);
            PempIDBox.Name = "PempIDBox";
            PempIDBox.Size = new Size(141, 23);
            PempIDBox.TabIndex = 14;
            // 
            // PempFNameBox
            // 
            PempFNameBox.Location = new Point(224, 91);
            PempFNameBox.Name = "PempFNameBox";
            PempFNameBox.Size = new Size(141, 23);
            PempFNameBox.TabIndex = 15;
            // 
            // PempLNameBox
            // 
            PempLNameBox.Location = new Point(224, 129);
            PempLNameBox.Name = "PempLNameBox";
            PempLNameBox.Size = new Size(141, 23);
            PempLNameBox.TabIndex = 16;
            // 
            // PempSSNBox
            // 
            PempSSNBox.Location = new Point(224, 172);
            PempSSNBox.Name = "PempSSNBox";
            PempSSNBox.Size = new Size(141, 23);
            PempSSNBox.TabIndex = 17;
            // 
            // PempPIDBox
            // 
            PempPIDBox.Location = new Point(224, 246);
            PempPIDBox.Name = "PempPIDBox";
            PempPIDBox.Size = new Size(141, 23);
            PempPIDBox.TabIndex = 19;
            // 
            // PempQIDBox
            // 
            PempQIDBox.Location = new Point(224, 283);
            PempQIDBox.Name = "PempQIDBox";
            PempQIDBox.Size = new Size(141, 23);
            PempQIDBox.TabIndex = 20;
            // 
            // PempDIDBox
            // 
            PempDIDBox.Location = new Point(224, 321);
            PempDIDBox.Name = "PempDIDBox";
            PempDIDBox.Size = new Size(141, 23);
            PempDIDBox.TabIndex = 21;
            // 
            // PempYearBox
            // 
            PempYearBox.Location = new Point(582, 167);
            PempYearBox.Name = "PempYearBox";
            PempYearBox.Size = new Size(146, 23);
            PempYearBox.TabIndex = 23;
            // 
            // PempWHourBox
            // 
            PempWHourBox.Location = new Point(582, 209);
            PempWHourBox.Name = "PempWHourBox";
            PempWHourBox.Size = new Size(146, 23);
            PempWHourBox.TabIndex = 24;
            // 
            // PempRHourBox
            // 
            PempRHourBox.Location = new Point(582, 250);
            PempRHourBox.Name = "PempRHourBox";
            PempRHourBox.Size = new Size(146, 23);
            PempRHourBox.TabIndex = 25;
            // 
            // TotIncomeBox
            // 
            TotIncomeBox.Location = new Point(582, 283);
            TotIncomeBox.Name = "TotIncomeBox";
            TotIncomeBox.Size = new Size(146, 23);
            TotIncomeBox.TabIndex = 26;
            // 
            // TotNetBox
            // 
            TotNetBox.Location = new Point(582, 319);
            TotNetBox.Name = "TotNetBox";
            TotNetBox.Size = new Size(146, 23);
            TotNetBox.TabIndex = 27;
            // 
            // caclButton
            // 
            caclButton.Location = new Point(334, 375);
            caclButton.Name = "caclButton";
            caclButton.Size = new Size(145, 23);
            caclButton.TabIndex = 28;
            caclButton.Text = "Calculate";
            caclButton.UseVisualStyleBackColor = true;
            caclButton.Click += caclButton_Click;
            // 
            // SearchEmpButton
            // 
            SearchEmpButton.Location = new Point(437, 54);
            SearchEmpButton.Name = "SearchEmpButton";
            SearchEmpButton.Size = new Size(132, 23);
            SearchEmpButton.TabIndex = 29;
            SearchEmpButton.Text = "Search Employee";
            SearchEmpButton.UseVisualStyleBackColor = true;
            SearchEmpButton.Click += SearchEmpButton_Click;
            // 
            // resetButton
            // 
            resetButton.Location = new Point(533, 375);
            resetButton.Name = "resetButton";
            resetButton.Size = new Size(145, 23);
            resetButton.TabIndex = 30;
            resetButton.Text = "Reset";
            resetButton.UseVisualStyleBackColor = true;
            resetButton.Click += resetButton_Click;
            // 
            // PempMonthComboBox
            // 
            PempMonthComboBox.FormattingEnabled = true;
            PempMonthComboBox.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" });
            PempMonthComboBox.Location = new Point(582, 132);
            PempMonthComboBox.Name = "PempMonthComboBox";
            PempMonthComboBox.Size = new Size(146, 23);
            PempMonthComboBox.TabIndex = 31;
            // 
            // PempHDateBox
            // 
            PempHDateBox.Location = new Point(224, 212);
            PempHDateBox.Name = "PempHDateBox";
            PempHDateBox.Size = new Size(141, 23);
            PempHDateBox.TabIndex = 32;
            // 
            // PayEmployeeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(PempHDateBox);
            Controls.Add(PempMonthComboBox);
            Controls.Add(resetButton);
            Controls.Add(SearchEmpButton);
            Controls.Add(caclButton);
            Controls.Add(TotNetBox);
            Controls.Add(TotIncomeBox);
            Controls.Add(PempRHourBox);
            Controls.Add(PempWHourBox);
            Controls.Add(PempYearBox);
            Controls.Add(PempDIDBox);
            Controls.Add(PempQIDBox);
            Controls.Add(PempPIDBox);
            Controls.Add(PempSSNBox);
            Controls.Add(PempLNameBox);
            Controls.Add(PempFNameBox);
            Controls.Add(PempIDBox);
            Controls.Add(TotNetLabel);
            Controls.Add(TotIncomeLabel);
            Controls.Add(PempRHourLabel);
            Controls.Add(PempWHourLabel);
            Controls.Add(PempYearLabel);
            Controls.Add(PempMonthLabel);
            Controls.Add(PempDIDLabel);
            Controls.Add(PempQIDLabel);
            Controls.Add(PempPIDLabel);
            Controls.Add(PempHDateLabel);
            Controls.Add(PempSSNLabel);
            Controls.Add(PempLNameLabel);
            Controls.Add(PempFNameLabel);
            Controls.Add(PempIDLabel);
            Name = "PayEmployeeForm";
            Text = "PayEmployeeForm";
            Load += PayEmployeeForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label PempIDLabel;
        private Label PempFNameLabel;
        private Label PempLNameLabel;
        private Label PempSSNLabel;
        private Label PempHDateLabel;
        private Label PempPIDLabel;
        private Label PempQIDLabel;
        private Label PempDIDLabel;
        private Label PempMonthLabel;
        private Label PempYearLabel;
        private Label PempWHourLabel;
        private Label PempRHourLabel;
        private Label TotIncomeLabel;
        private Label TotNetLabel;
        private TextBox PempIDBox;
        private TextBox PempFNameBox;
        private TextBox PempLNameBox;
        private TextBox PempSSNBox;
        private TextBox PempPIDBox;
        private TextBox PempQIDBox;
        private TextBox PempDIDBox;
        private TextBox PempYearBox;
        private TextBox PempWHourBox;
        private TextBox PempRHourBox;
        private TextBox TotIncomeBox;
        private TextBox TotNetBox;
        private Button caclButton;
        private Button SearchEmpButton;
        private Button resetButton;
        private ComboBox PempMonthComboBox;
        private DateTimePicker PempHDateBox;
    }
}