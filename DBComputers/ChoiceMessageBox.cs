using System;
using System.Windows.Forms;

namespace DBComputers
{
    public partial class ChoiceMessageBox : Form
    {
        public string SelectedTable {  get; private set; }
        public ChoiceMessageBox()
        {
            InitializeComponent();
        }

        private void OKButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (computerRadioButton.Checked) SelectedTable = "Computer";
                else if (ordersRadioButton.Checked) SelectedTable = "Orders";
                else throw new Exception("Выберите таблицу");

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }

            Close();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {

            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
