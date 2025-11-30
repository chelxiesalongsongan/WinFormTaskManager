using System.Collections.Generic;

namespace WinFormTaskManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (TextBox.Text == null)
            {
                LabelStatus.Text = "No task entered.";
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TextBox.Text))
            {
                TaskBox1.Items.Add(TextBox.Text);
                LabelStatus.Text = "Task successfully added! ";
                TextBox.Clear();
            }
            else
            {
                MessageBox.Show("Please enter a task before adding.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LabelStatus.Text = "No task entered.";
            }
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (TaskBox1.SelectedIndex != -1)
            {
                LabelStatus.Text = $"Selected task: {TaskBox1.Items[TaskBox1.SelectedIndex]}";
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (TaskBox1.CheckedItems.Count == 0)
            {
                LabelStatus.Text = "No task selected to remove.";
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to delete the selected task(s)?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                for (int i = TaskBox1.CheckedItems.Count - 1; i >= 0; i--)
                {
                    TaskBox1.Items.Remove(TaskBox1.CheckedItems[i]);
                }
                LabelStatus.Text = "Selected task(s) removed.";
            }
            else
            {
                LabelStatus.Text = "Task deletion canceled.";
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            if (TaskBox1.Items.Count > 0)
            {
                TaskBox1.Items.Clear();
                LabelStatus.Text = "All tasks cleared.";
            }
            else
            {
                LabelStatus.Text = "The task list is already empty.";
            }
        }



    }
}
