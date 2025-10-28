using System;
using System.Data;
using System.Windows.Forms;

namespace DBComputers
{
    public partial class EditWindowComputers : Form
    {
        public DataTable dataTable;
        private bool isNewRecord;

        public EditWindowComputers()
        {
            InitializeComponent();
            dataTable = CreateComputerTable();
            isNewRecord = true;
            LoadData();
        }

        public EditWindowComputers(DataTable editDataTable)
        {
            InitializeComponent();
            dataTable = editDataTable;
            isNewRecord = false;
            LoadData();
        }

        private DataTable CreateComputerTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("id_computer", typeof(int));
            table.Columns.Add("name_computer", typeof(string));
            table.Columns.Add("start_use_date", typeof(DateTime));
            table.Columns.Add("end_use_date", typeof(DateTime));
            table.Columns.Add("repairability", typeof(bool));
            table.Columns.Add("rating", typeof(double));
            return table;
        }

        private void LoadData()
        {
            if (!isNewRecord && dataTable != null && dataTable.Rows.Count > 0)
            {
                DataRow row = dataTable.Rows[0];
                IDtextBox.Text = row["id_computer"].ToString();
                nameTextBox.Text = row["name_computer"].ToString();
                startUseDateDTP.Value = Convert.ToDateTime(row["start_use_date"]);
                endUseDateDTP.Value = Convert.ToDateTime(row["end_use_date"]);
                trueRadioButton.Checked = Convert.ToBoolean(row["repairability"]);
                falseRadioButton.Checked = !trueRadioButton.Checked;
                ratingNumericUpDown.Value = Convert.ToDecimal(row["rating"]);
            }
        }

        private void SaveData()
        {
            DataRow row;
            if (isNewRecord)
            {
                row = dataTable.NewRow();
                dataTable.Rows.Add(row);
            }
            else
            {
                row = dataTable.Rows[0];
            }
            try
            {
                if (string.IsNullOrWhiteSpace(IDtextBox.Text)) throw new Exception("Введите ID!");
                else row["id_computer"] = int.Parse(IDtextBox.Text);
                if (string.IsNullOrWhiteSpace(nameTextBox.Text)) throw new Exception("Введите имя!");
                else row["name_computer"] = nameTextBox.Text;
                if (startUseDateDTP.Value.Date >= endUseDateDTP.Value.Date) throw new Exception("Дата начала аренды не может быть позже или равна дате конца аренды");
                else
                {
                    row["start_use_date"] = startUseDateDTP.Value.Date;
                    row["end_use_date"] = endUseDateDTP.Value.Date;
                }
                row["repairability"] = trueRadioButton.Checked;
                row["rating"] = double.Parse(ratingNumericUpDown.Value.ToString());

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}");
            }
        }


        private void OKButton_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}