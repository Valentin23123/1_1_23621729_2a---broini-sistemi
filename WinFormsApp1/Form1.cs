namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnConvert.Click += btnConvert_Click; 
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbFromBase.Items.AddRange(new object[] { "2", "8", "10", "16" });
            cmbToBase.Items.AddRange(new object[] { "2", "8", "10", "16" });

            cmbFromBase.SelectedItem = "10";
            cmbToBase.SelectedItem = "2";

            lblResult.Text = "Резултат:";
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtInput.Text))
                {
                    MessageBox.Show("Моля, въведете число!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbFromBase.SelectedItem == null || cmbToBase.SelectedItem == null)
                {
                    MessageBox.Show("Моля, изберете бройни системи!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int fromBase = int.Parse(cmbFromBase.SelectedItem.ToString());
                int toBase = int.Parse(cmbToBase.SelectedItem.ToString());
                string input = txtInput.Text.Trim().ToUpper();

                if (!IsValidNumber(input, fromBase))
                {
                    MessageBox.Show($"Невалидно число за {fromBase}-ична система!", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int decimalValue = Convert.ToInt32(input, fromBase);
                string result = Convert.ToString(decimalValue, toBase).ToUpper();

                lblResult.Text = $"Резултат: {result}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Възникна грешка: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidNumber(string input, int numBase)
        {
            string validChars = "0123456789ABCDEF".Substring(0, numBase);
            foreach (char c in input)
            {
                if (!validChars.Contains(c))
                    return false;
            }
            return true;
        }
    }
}