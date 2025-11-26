namespace Lab4Payroll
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
            menuStrip1 = new MenuStrip();
            inputDataToolStripMenuItem = new ToolStripMenuItem();
            employeeToolStripMenuItem = new ToolStripMenuItem();
            departmentToolStripMenuItem = new ToolStripMenuItem();
            positionToolStripMenuItem = new ToolStripMenuItem();
            qualificationToolStripMenuItem = new ToolStripMenuItem();
            itemsPayToolStripMenuItem = new ToolStripMenuItem();
            outputPayrollToolStripMenuItem = new ToolStripMenuItem();
            outputPayStubToolStripMenuItem = new ToolStripMenuItem();
            listAllEmployeePayStubToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { inputDataToolStripMenuItem, outputPayrollToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // inputDataToolStripMenuItem
            // 
            inputDataToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { employeeToolStripMenuItem, departmentToolStripMenuItem, positionToolStripMenuItem, qualificationToolStripMenuItem, itemsPayToolStripMenuItem });
            inputDataToolStripMenuItem.Name = "inputDataToolStripMenuItem";
            inputDataToolStripMenuItem.Size = new Size(74, 20);
            inputDataToolStripMenuItem.Text = "Input Data";
            // 
            // employeeToolStripMenuItem
            // 
            employeeToolStripMenuItem.Name = "employeeToolStripMenuItem";
            employeeToolStripMenuItem.Size = new Size(180, 22);
            employeeToolStripMenuItem.Text = "Employee";
            employeeToolStripMenuItem.Click += employeeToolStripMenuItem_Click;
            // 
            // departmentToolStripMenuItem
            // 
            departmentToolStripMenuItem.Name = "departmentToolStripMenuItem";
            departmentToolStripMenuItem.Size = new Size(180, 22);
            departmentToolStripMenuItem.Text = "Department";
            departmentToolStripMenuItem.Click += departmentToolStripMenuItem_Click;
            // 
            // positionToolStripMenuItem
            // 
            positionToolStripMenuItem.Name = "positionToolStripMenuItem";
            positionToolStripMenuItem.Size = new Size(180, 22);
            positionToolStripMenuItem.Text = "Position";
            positionToolStripMenuItem.Click += positionToolStripMenuItem_Click;
            // 
            // qualificationToolStripMenuItem
            // 
            qualificationToolStripMenuItem.Name = "qualificationToolStripMenuItem";
            qualificationToolStripMenuItem.Size = new Size(180, 22);
            qualificationToolStripMenuItem.Text = "Qualification";
            qualificationToolStripMenuItem.Click += qualificationToolStripMenuItem_Click;
            // 
            // itemsPayToolStripMenuItem
            // 
            itemsPayToolStripMenuItem.Name = "itemsPayToolStripMenuItem";
            itemsPayToolStripMenuItem.Size = new Size(180, 22);
            itemsPayToolStripMenuItem.Text = "Items Pay";
            itemsPayToolStripMenuItem.Click += itemsPayToolStripMenuItem_Click;
            // 
            // outputPayrollToolStripMenuItem
            // 
            outputPayrollToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { outputPayStubToolStripMenuItem, listAllEmployeePayStubToolStripMenuItem });
            outputPayrollToolStripMenuItem.Name = "outputPayrollToolStripMenuItem";
            outputPayrollToolStripMenuItem.Size = new Size(93, 20);
            outputPayrollToolStripMenuItem.Text = "OutputPayroll";
            // 
            // outputPayStubToolStripMenuItem
            // 
            outputPayStubToolStripMenuItem.Name = "outputPayStubToolStripMenuItem";
            outputPayStubToolStripMenuItem.Size = new Size(210, 22);
            outputPayStubToolStripMenuItem.Text = "Output PayStub";
            outputPayStubToolStripMenuItem.Click += outputPayStubToolStripMenuItem_Click;
            // 
            // listAllEmployeePayStubToolStripMenuItem
            // 
            listAllEmployeePayStubToolStripMenuItem.Name = "listAllEmployeePayStubToolStripMenuItem";
            listAllEmployeePayStubToolStripMenuItem.Size = new Size(210, 22);
            listAllEmployeePayStubToolStripMenuItem.Text = "List All Employee PayStub";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Main PayRoll Form";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem inputDataToolStripMenuItem;
        private ToolStripMenuItem employeeToolStripMenuItem;
        private ToolStripMenuItem departmentToolStripMenuItem;
        private ToolStripMenuItem positionToolStripMenuItem;
        private ToolStripMenuItem qualificationToolStripMenuItem;
        private ToolStripMenuItem itemsPayToolStripMenuItem;
        private ToolStripMenuItem outputPayrollToolStripMenuItem;
        private ToolStripMenuItem outputPayStubToolStripMenuItem;
        private ToolStripMenuItem listAllEmployeePayStubToolStripMenuItem;
    }
}
