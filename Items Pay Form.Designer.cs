namespace Lab4Payroll
{
    partial class Items_Pay_Form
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
            delItemPayButton = new Button();
            searchItemPayButton = new Button();
            upItemPayButton = new Button();
            addItemPayButton = new Button();
            ItemPayTitleBox = new TextBox();
            ItemPayNoBox = new TextBox();
            qualDescLabel = new Label();
            qualIDLabel = new Label();
            ItemPayRateBox = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // delItemPayButton
            // 
            delItemPayButton.Location = new Point(582, 224);
            delItemPayButton.Name = "delItemPayButton";
            delItemPayButton.Size = new Size(127, 23);
            delItemPayButton.TabIndex = 25;
            delItemPayButton.Text = "Delete ItemPay";
            delItemPayButton.UseVisualStyleBackColor = true;
            delItemPayButton.Click += delItemPayButton_Click;
            // 
            // searchItemPayButton
            // 
            searchItemPayButton.Location = new Point(415, 224);
            searchItemPayButton.Name = "searchItemPayButton";
            searchItemPayButton.Size = new Size(127, 23);
            searchItemPayButton.TabIndex = 24;
            searchItemPayButton.Text = "Search ItemPay";
            searchItemPayButton.UseVisualStyleBackColor = true;
            searchItemPayButton.Click += searchItemPayButton_Click;
            // 
            // upItemPayButton
            // 
            upItemPayButton.Location = new Point(243, 224);
            upItemPayButton.Name = "upItemPayButton";
            upItemPayButton.Size = new Size(127, 23);
            upItemPayButton.TabIndex = 23;
            upItemPayButton.Text = "Update ItemPay";
            upItemPayButton.UseVisualStyleBackColor = true;
            upItemPayButton.Click += upItemPayButton_Click;
            // 
            // addItemPayButton
            // 
            addItemPayButton.Location = new Point(92, 224);
            addItemPayButton.Name = "addItemPayButton";
            addItemPayButton.Size = new Size(127, 23);
            addItemPayButton.TabIndex = 22;
            addItemPayButton.Text = "Add ItemPay";
            addItemPayButton.UseVisualStyleBackColor = true;
            addItemPayButton.Click += addItemPayButton_Click;
            // 
            // ItemPayTitleBox
            // 
            ItemPayTitleBox.Location = new Point(310, 106);
            ItemPayTitleBox.Name = "ItemPayTitleBox";
            ItemPayTitleBox.Size = new Size(253, 23);
            ItemPayTitleBox.TabIndex = 21;
            // 
            // ItemPayNoBox
            // 
            ItemPayNoBox.Location = new Point(310, 68);
            ItemPayNoBox.Name = "ItemPayNoBox";
            ItemPayNoBox.Size = new Size(253, 23);
            ItemPayNoBox.TabIndex = 20;
            // 
            // qualDescLabel
            // 
            qualDescLabel.AutoSize = true;
            qualDescLabel.Location = new Point(137, 114);
            qualDescLabel.Name = "qualDescLabel";
            qualDescLabel.Size = new Size(79, 15);
            qualDescLabel.TabIndex = 19;
            qualDescLabel.Text = "Item Pay Title";
            // 
            // qualIDLabel
            // 
            qualIDLabel.AutoSize = true;
            qualIDLabel.Location = new Point(137, 76);
            qualIDLabel.Name = "qualIDLabel";
            qualIDLabel.Size = new Size(72, 15);
            qualIDLabel.TabIndex = 18;
            qualIDLabel.Text = "Item Pay No";
            // 
            // ItemPayRateBox
            // 
            ItemPayRateBox.Location = new Point(310, 146);
            ItemPayRateBox.Name = "ItemPayRateBox";
            ItemPayRateBox.Size = new Size(253, 23);
            ItemPayRateBox.TabIndex = 28;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(137, 154);
            label1.Name = "label1";
            label1.Size = new Size(79, 15);
            label1.TabIndex = 27;
            label1.Text = "Item Pay Rate";
            // 
            // Items_Pay_Form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ItemPayRateBox);
            Controls.Add(label1);
            Controls.Add(delItemPayButton);
            Controls.Add(searchItemPayButton);
            Controls.Add(upItemPayButton);
            Controls.Add(addItemPayButton);
            Controls.Add(ItemPayTitleBox);
            Controls.Add(ItemPayNoBox);
            Controls.Add(qualDescLabel);
            Controls.Add(qualIDLabel);
            Name = "Items_Pay_Form";
            Text = "Items Pay Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button delItemPayButton;
        private Button searchItemPayButton;
        private Button upItemPayButton;
        private Button addItemPayButton;
        private TextBox ItemPayTitleBox;
        private TextBox ItemPayNoBox;
        private Label qualDescLabel;
        private Label qualIDLabel;
        private TextBox ItemPayRateBox;
        private Label label1;
    }
}