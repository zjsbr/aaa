namespace 瞎练
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void 信息ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("提示信息");
        }

        private void 警报ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("警告！", "提醒", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
