namespace WinFormTaskManager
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
            TextBox = new TextBox();
            AddButton = new Button();
            TaskBox1 = new CheckedListBox();
            RemoveButton = new Button();
            ClearButton = new Button();
            LabelStatus = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // TextBox
            // 
            TextBox.AccessibleName = "TaskBox";
            TextBox.Location = new Point(190, 87);
            TextBox.Name = "TextBox";
            TextBox.Size = new Size(436, 23);
            TextBox.TabIndex = 0;
            TextBox.TextChanged += textBox1_TextChanged;
            // 
            // AddButton
            // 
            AddButton.AccessibleName = "AddButton";
            AddButton.Location = new Point(371, 116);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(75, 23);
            AddButton.TabIndex = 1;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += button1_Click;
            // 
            // TaskBox1
            // 
            TaskBox1.AccessibleName = "TaskBox";
            TaskBox1.BorderStyle = BorderStyle.FixedSingle;
            TaskBox1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TaskBox1.FormattingEnabled = true;
            TaskBox1.Location = new Point(12, 197);
            TaskBox1.Name = "TaskBox1";
            TaskBox1.Size = new Size(776, 226);
            TaskBox1.TabIndex = 2;
            TaskBox1.SelectedIndexChanged += checkedListBox1_SelectedIndexChanged;
            // 
            // RemoveButton
            // 
            RemoveButton.AccessibleName = "RemoveButton";
            RemoveButton.Location = new Point(621, 168);
            RemoveButton.Name = "RemoveButton";
            RemoveButton.Size = new Size(75, 23);
            RemoveButton.TabIndex = 3;
            RemoveButton.Text = "Remove";
            RemoveButton.UseVisualStyleBackColor = true;
            RemoveButton.Click += button2_Click;
            // 
            // ClearButton
            // 
            ClearButton.AccessibleName = "ClearButton";
            ClearButton.Location = new Point(702, 168);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(75, 23);
            ClearButton.TabIndex = 4;
            ClearButton.Text = "Clear All";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += button3_Click;
            // 
            // LabelStatus
            // 
            LabelStatus.AccessibleName = "LabelStatus";
            LabelStatus.AutoSize = true;
            LabelStatus.Location = new Point(350, 78);
            LabelStatus.Name = "LabelStatus";
            LabelStatus.Size = new Size(0, 15);
            LabelStatus.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Rockwell", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(322, 31);
            label1.Name = "label1";
            label1.Size = new Size(170, 27);
            label1.TabIndex = 6;
            label1.Text = "Task Manager";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(LabelStatus);
            Controls.Add(ClearButton);
            Controls.Add(RemoveButton);
            Controls.Add(TaskBox1);
            Controls.Add(AddButton);
            Controls.Add(TextBox);
            Name = "Form1";
            Text = "Task Manager";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public TextBox TextBox;
        public Button AddButton;
        private CheckedListBox TaskBox1;
        private Button RemoveButton;
        private Button ClearButton;
        private Label LabelStatus;
        private Label label1;
    }
}
