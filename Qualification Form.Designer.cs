namespace Lab4Payroll
{
    partial class Qualification_Form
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
            delQualButton = new Button();
            searchQualButton = new Button();
            upQualButton = new Button();
            addQualButton = new Button();
            QualDescBox = new TextBox();
            QualIDBox = new TextBox();
            qualDescLabel = new Label();
            qualIDLabel = new Label();
            SuspendLayout();
            // 
            // delQualButton
            // 
            delQualButton.Location = new Point(582, 224);
            delQualButton.Name = "delQualButton";
            delQualButton.Size = new Size(127, 23);
            delQualButton.TabIndex = 16;
            delQualButton.Text = "Delete Qualf";
            delQualButton.UseVisualStyleBackColor = true;
            delQualButton.Click += delQualButton_Click;
            // 
            // searchQualButton
            // 
            searchQualButton.Location = new Point(415, 224);
            searchQualButton.Name = "searchQualButton";
            searchQualButton.Size = new Size(127, 23);
            searchQualButton.TabIndex = 15;
            searchQualButton.Text = "Search Qualf";
            searchQualButton.UseVisualStyleBackColor = true;
            searchQualButton.Click += searchQualButton_Click;
            // 
            // upQualButton
            // 
            upQualButton.Location = new Point(243, 224);
            upQualButton.Name = "upQualButton";
            upQualButton.Size = new Size(127, 23);
            upQualButton.TabIndex = 14;
            upQualButton.Text = "Update Qualf";
            upQualButton.UseVisualStyleBackColor = true;
            upQualButton.Click += upQualButton_Click;
            // 
            // addQualButton
            // 
            addQualButton.Location = new Point(92, 224);
            addQualButton.Name = "addQualButton";
            addQualButton.Size = new Size(127, 23);
            addQualButton.TabIndex = 13;
            addQualButton.Text = "Add Qualf";
            addQualButton.UseVisualStyleBackColor = true;
            addQualButton.Click += addQualButton_Click;
            // 
            // QualDescBox
            // 
            QualDescBox.Location = new Point(310, 125);
            QualDescBox.Name = "QualDescBox";
            QualDescBox.Size = new Size(100, 23);
            QualDescBox.TabIndex = 12;
            // 
            // QualIDBox
            // 
            QualIDBox.Location = new Point(310, 68);
            QualIDBox.Name = "QualIDBox";
            QualIDBox.Size = new Size(100, 23);
            QualIDBox.TabIndex = 11;
            // 
            // qualDescLabel
            // 
            qualDescLabel.AutoSize = true;
            qualDescLabel.Location = new Point(137, 133);
            qualDescLabel.Name = "qualDescLabel";
            qualDescLabel.Size = new Size(113, 15);
            qualDescLabel.TabIndex = 10;
            qualDescLabel.Text = "Position Description";
            // 
            // qualIDLabel
            // 
            qualIDLabel.AutoSize = true;
            qualIDLabel.Location = new Point(137, 76);
            qualIDLabel.Name = "qualIDLabel";
            qualIDLabel.Size = new Size(46, 15);
            qualIDLabel.TabIndex = 9;
            qualIDLabel.Text = "Qual ID";
            // 
            // Qualification_Form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(delQualButton);
            Controls.Add(searchQualButton);
            Controls.Add(upQualButton);
            Controls.Add(addQualButton);
            Controls.Add(QualDescBox);
            Controls.Add(QualIDBox);
            Controls.Add(qualDescLabel);
            Controls.Add(qualIDLabel);
            Name = "Qualification_Form";
            Text = "Qualification Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button delQualButton;
        private Button searchQualButton;
        private Button upQualButton;
        private Button addQualButton;
        private TextBox QualDescBox;
        private TextBox QualIDBox;
        private Label qualDescLabel;
        private Label qualIDLabel;
    }
}