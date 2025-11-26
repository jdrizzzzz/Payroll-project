namespace Lab4Payroll
{
    partial class Position_Form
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
            PosIDLabel = new Label();
            PosDescLabel = new Label();
            PosIDBox = new TextBox();
            PosDescBox = new TextBox();
            addPosButton = new Button();
            upPosButton = new Button();
            searchPosButton = new Button();
            delPosButton = new Button();
            SuspendLayout();
            // 
            // PosIDLabel
            // 
            PosIDLabel.AutoSize = true;
            PosIDLabel.Location = new Point(125, 83);
            PosIDLabel.Name = "PosIDLabel";
            PosIDLabel.Size = new Size(64, 15);
            PosIDLabel.TabIndex = 0;
            PosIDLabel.Text = "Position ID";
            // 
            // PosDescLabel
            // 
            PosDescLabel.AutoSize = true;
            PosDescLabel.Location = new Point(125, 140);
            PosDescLabel.Name = "PosDescLabel";
            PosDescLabel.Size = new Size(113, 15);
            PosDescLabel.TabIndex = 1;
            PosDescLabel.Text = "Position Description";
            // 
            // PosIDBox
            // 
            PosIDBox.Location = new Point(298, 75);
            PosIDBox.Name = "PosIDBox";
            PosIDBox.Size = new Size(100, 23);
            PosIDBox.TabIndex = 2;
            // 
            // PosDescBox
            // 
            PosDescBox.Location = new Point(298, 132);
            PosDescBox.Name = "PosDescBox";
            PosDescBox.Size = new Size(100, 23);
            PosDescBox.TabIndex = 3;
            // 
            // addPosButton
            // 
            addPosButton.Location = new Point(80, 231);
            addPosButton.Name = "addPosButton";
            addPosButton.Size = new Size(127, 23);
            addPosButton.TabIndex = 4;
            addPosButton.Text = "Add Position";
            addPosButton.UseVisualStyleBackColor = true;
            addPosButton.Click += addPosButton_Click;
            // 
            // upPosButton
            // 
            upPosButton.Location = new Point(242, 231);
            upPosButton.Name = "upPosButton";
            upPosButton.Size = new Size(127, 23);
            upPosButton.TabIndex = 5;
            upPosButton.Text = "Update Position";
            upPosButton.UseVisualStyleBackColor = true;
            upPosButton.Click += upPosButton_Click;
            // 
            // searchPosButton
            // 
            searchPosButton.Location = new Point(403, 231);
            searchPosButton.Name = "searchPosButton";
            searchPosButton.Size = new Size(127, 23);
            searchPosButton.TabIndex = 6;
            searchPosButton.Text = "Search Position";
            searchPosButton.UseVisualStyleBackColor = true;
            searchPosButton.Click += searchPosButton_Click;
            // 
            // delPosButton
            // 
            delPosButton.Location = new Point(570, 231);
            delPosButton.Name = "delPosButton";
            delPosButton.Size = new Size(127, 23);
            delPosButton.TabIndex = 7;
            delPosButton.Text = "Delete Position";
            delPosButton.UseVisualStyleBackColor = true;
            delPosButton.Click += delPosButton_Click;
            // 
            // Position_Form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(delPosButton);
            Controls.Add(searchPosButton);
            Controls.Add(upPosButton);
            Controls.Add(addPosButton);
            Controls.Add(PosDescBox);
            Controls.Add(PosIDBox);
            Controls.Add(PosDescLabel);
            Controls.Add(PosIDLabel);
            Name = "Position_Form";
            Text = "Position Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label PosIDLabel;
        private Label PosDescLabel;
        private TextBox PosIDBox;
        private TextBox PosDescBox;
        private Button addPosButton;
        private Button upPosButton;
        private Button searchPosButton;
        private Button delPosButton;
    }
}