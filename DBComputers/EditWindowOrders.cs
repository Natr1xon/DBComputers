using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DBComputers
{
    public partial class EditWindowOrders : Form
    {
        public DataTable dataTable;
        private bool isNewRecord;
        public EditWindowOrders()
        {
            InitializeComponent();
            dataTable = CreateOrdersTable();
            isNewRecord = true;
        }

        public EditWindowOrders(DataTable editDataTable)
        {
            InitializeComponent();
            dataTable = editDataTable;
            isNewRecord = false;
            LoadData();
        }

        private DataTable CreateOrdersTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("id_order", typeof(int));
            table.Columns.Add("id_computer", typeof(int));
            table.Columns.Add("GPU", typeof(string));
            table.Columns.Add("frequency_GPU", typeof(double));
            table.Columns.Add("CPU", typeof(string));
            table.Columns.Add("frequency_CPU", typeof(double));
            table.Columns.Add("quarantee", typeof(DateTime));
            table.Columns.Add("cost", typeof(decimal));
            return table;
        }

        private void LoadData()
        {
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                DataRow row = dataTable.Rows[0];
                orderTextBox.Text = row["id_order"].ToString();
                IDtextBox.Text = row["id_computer"].ToString();
                GPUTextBox.Text = row["GPU"].ToString();
                freqGPUTextBox.Text = row["frequency_GPU"].ToString();
                CPUTextBox.Text = row["CPU"].ToString();
                freqCPUTextBox.Text = row["frequency_CPU"].ToString();
                quaranteeDTP.Value = Convert.ToDateTime(row["quarantee"]);
                costTextBox.Text = row["cost"].ToString();
            }
        }

        string sqlConnection = "Data Source=LAPTOP;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";
        private bool IsComputerIdExists(int computerId)
        {
            string query = "SELECT COUNT(*) FROM Computer_lease.dbo.Computer WHERE id_computer = @idComputer";
            var parameters = new Dictionary<string, object> { { "@idComputer", computerId } };
            DataTable result = DataBaseManager.ExecuteQuery(sqlConnection, query, parameters);
            return Convert.ToInt32(result.Rows[0][0]) > 0;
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
                if (string.IsNullOrWhiteSpace(orderTextBox.Text)) throw new Exception("Введите ID заказа!");
                else row["id_order"] = int.Parse(orderTextBox.Text);
                if (string.IsNullOrWhiteSpace(IDtextBox.Text)) throw new Exception("Введите ID компьютера!");
                else
                {
                    int computerId = int.Parse(IDtextBox.Text);
                    if (!IsComputerIdExists(computerId)) throw new Exception("ID компьютера не существует!");
                    row["id_computer"] = computerId;
                }
                if (string.IsNullOrWhiteSpace(GPUTextBox.Text)) throw new Exception("Введите модель GPU!");
                else row["GPU"] = GPUTextBox.Text;
                if (string.IsNullOrWhiteSpace(freqGPUTextBox.Text)) throw new Exception("Введите частоту GPU!");
                else row["frequency_GPU"] = double.Parse(freqGPUTextBox.Text);
                if (string.IsNullOrWhiteSpace(CPUTextBox.Text)) throw new Exception("Введите модель CPU!");
                else row["CPU"] = CPUTextBox.Text;
                if (string.IsNullOrWhiteSpace(freqCPUTextBox.Text)) throw new Exception("Введите частоту CPU!");
                else row["frequency_CPU"] = double.Parse(freqCPUTextBox.Text);
                row["quarantee"] = quaranteeDTP.Value.Date;
                if (string.IsNullOrWhiteSpace(costTextBox.Text)) throw new Exception("Введите стоимость!");
                else row["cost"] = decimal.Parse(costTextBox.Text);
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