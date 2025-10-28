using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;


namespace DBComputers
{
    public partial class MainWindow : Form
    {
        private string sqlConnection = "Строка подключения";
        private string selectedTable;
        private DataTable dataTable;
        public MainWindow()
        {
            InitializeComponent();
            dGVComputers.ContextMenuStrip = contextMenuStrip;
        }

        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (ChoiceMessageBox tableSelectionDialog = new ChoiceMessageBox())
            {
                if (tableSelectionDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedTable = tableSelectionDialog.SelectedTable;
                    LoadData(selectedTable);
                }
            }
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataTable newDataTable = new DataTable();
            if (selectedTable.CompareTo("Computer") == 0)
            {
                using (EditWindowComputers editWindow = new EditWindowComputers())
                {
                    if (editWindow.ShowDialog() == DialogResult.OK)
                    {
                        newDataTable = editWindow.dataTable;
                        InsertData(newDataTable, "Computer");
                        LoadData(selectedTable);
                    }
                }
            }
            else
            {
                using (EditWindowOrders editWindow = new EditWindowOrders())
                {
                    if (editWindow.ShowDialog() == DialogResult.OK)
                    {
                        newDataTable = editWindow.dataTable;
                        InsertData(newDataTable, "Orders");
                        LoadData(selectedTable);
                    }
                }
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int rowIndex = dGVComputers.SelectedRows[0].Index;
            DataRow selectedRow = dataTable.Rows[rowIndex];
            DataTable editDataTable = dataTable.Clone();
            editDataTable.ImportRow(selectedRow);

            if (selectedTable.CompareTo("Computer") == 0)
                using (EditWindowComputers editWindow = new EditWindowComputers(editDataTable))
                {
                    if (editWindow.ShowDialog() == DialogResult.OK)
                    {
                        UpdateData(editDataTable);
                        LoadData(selectedTable);
                    }
                }
            else
                using (EditWindowOrders editWindow = new EditWindowOrders(editDataTable))
                {
                    if (editWindow.ShowDialog() == DialogResult.OK)
                    {
                        UpdateData(editDataTable);
                        LoadData(selectedTable);
                    }
                }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int rowIndex = dGVComputers.SelectedRows[0].Index;
            int idValue;

            if (selectedTable.CompareTo("Computer") == 0)
            {
                idValue = (int)dGVComputers.Rows[rowIndex].Cells[0].Value;
            }
            else
            {
                idValue = (int)dGVComputers.Rows[rowIndex].Cells[1].Value;
            }

            string DeleteQuery;
            var parameters = new Dictionary<string, object>();

            if (selectedTable.CompareTo("Computer") == 0)
            {
                DeleteQuery = "DELETE FROM Computer_lease.dbo.Computer WHERE id_computer = @idValue";
                parameters = new Dictionary<string, object> { { "@idValue", idValue } };
            }
            else
            {
                DeleteQuery = "DELETE FROM Computer_lease.dbo.Orders WHERE id_computer = @idValue";
                parameters = new Dictionary<string, object> { { "@idValue", idValue } };
            }

            try
            {
                DataBaseManager.ExecuteNonQuery(sqlConnection, DeleteQuery, parameters);
                LoadData(selectedTable);
                MessageBox.Show("Данные успешно удалены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления данных: " + ex.Message);
            }
        }

        private void findWordTextBox_Click(object sender, EventArgs e)
        {
            string searchQuery = filterTextBox.Text;
            DataTable filteredData;

            if (selectedTable.CompareTo("Computer") == 0)
            {
                filteredData = DataBaseManager.ExecuteStoredProcedure(sqlConnection, "Computer_lease.dbo.FilterComputers", new Dictionary<string, object> { { "@searchQuery", searchQuery } });
            }
            else
            {
                filteredData = DataBaseManager.ExecuteStoredProcedure(sqlConnection, "Computer_lease.dbo.FilterOrders", new Dictionary<string, object> { { "@searchQuery", searchQuery } });
            }

            if (filteredData != null && filteredData.Rows.Count > 0)
            {
                dataTable = filteredData;
                RefreshTable();
                MessageBox.Show("Данные успешно загружены!");
            }
            else
            {
                MessageBox.Show("Нет данных, соответствующих запросу.");
            }
        }



        private void LoadData(string table)
        {
            string selectQuery = $"SELECT * FROM Computer_lease.dbo.{table}";
            try
            {
                dataTable = DataBaseManager.ExecuteQuery(sqlConnection, selectQuery);
                RefreshTable();
                MessageBox.Show("Данные успешно загружены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }
        private void UpdateData(DataTable editDataTable)
        {
            if (editDataTable != null && editDataTable.Rows.Count > 0)
            {
                DataRow row = editDataTable.Rows[0];
                string updateQuery;
                var parameters = new Dictionary<string, object>();

                if (selectedTable.CompareTo("Computer") == 0)
                {
                    updateQuery = "UPDATE Computer_lease.dbo.Computer SET " +
                                  "name_computer = @nameComputer, " +
                                  "start_use_date = @startUseDate, " +
                                  "end_use_date = @endUseDate, " +
                                  "repairability = @repairability, " +
                                  "rating = @rating " +
                                  "WHERE id_computer = @idComputer";

                    parameters = new Dictionary<string, object>
                    {
                        { "@idComputer", row["id_computer"] },
                        { "@nameComputer", row["name_computer"] },
                        { "@startUseDate", row["start_use_date"] },
                        { "@endUseDate", row["end_use_date"] },
                        { "@repairability", row["repairability"] },
                        { "@rating", row["rating"] }
                    };
                }
                else
                {
                    updateQuery = "UPDATE Computer_lease.dbo.Orders SET " +
                                  "id_computer = @idComputer, " +
                                  "GPU = @GPU, " +
                                  "frequency_GPU = @frequencyGPU, " +
                                  "CPU = @CPU, " +
                                  "frequency_CPU = @frequencyCPU, " +
                                  "quarantee = @quarantee, " +
                                  "cost = @cost " +
                                  "WHERE id_order = @idOrder";

                    parameters = new Dictionary<string, object>
                    {
                        { "@idOrder", row["id_order"] },
                        { "@idComputer", row["id_computer"] },
                        { "@GPU", row["GPU"] },
                        { "@frequencyGPU", row["frequency_GPU"] },
                        { "@CPU", row["CPU"] },
                        { "@frequencyCPU", row["frequency_CPU"] },
                        { "@quarantee", row["quarantee"] },
                        { "@cost", row["cost"] }
                    };
                }

                try
                {
                    DataBaseManager.ExecuteNonQuery(sqlConnection, updateQuery, parameters);
                    MessageBox.Show("Данные успешно обновлены!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка обновления данных: " + ex.Message);
                }
            }
        }

        private void InsertData(DataTable newDataTable, string table)
        {
            if (newDataTable != null && newDataTable.Rows.Count > 0)
            {
                DataRow row = newDataTable.Rows[0];
                string insertQuery;
                var parameters = new Dictionary<string, object>();
                if (table.CompareTo("Computer") == 0)
                {
                    insertQuery = "INSERT INTO Computer_lease.dbo.Computer (id_computer, name_computer, start_use_date, end_use_date, repairability, rating) " +
                        "VALUES (@idComputer, @nameComputer, @startUseDate, @endUseDate, @repairability, @rating)";
                    parameters = new Dictionary<string, object>
                    {
                        { "@idComputer", row["id_computer"] },
                        { "@nameComputer", row["name_computer"] },
                        { "@startUseDate", row["start_use_date"] },
                        { "@endUseDate", row["end_use_date"] },
                        { "@repairability", row["repairability"] },
                        { "@rating", row["rating"] }
                    };
                }
                else
                {
                    insertQuery = "INSERT INTO Computer_lease.dbo.Orders (id_order, id_computer, GPU, frequency_GPU, CPU, frequency_CPU, quarantee, cost) " +
                        "VALUES (@idOrder, @idComputer, @GPU, @frequencyGPU, @CPU, @frequencyCPU, @quarantee, @cost)";
                    parameters = new Dictionary<string, object>
                    {
                        { "@idOrder", row["id_order"] },
                        { "@idComputer", row["id_computer"] },
                        { "@GPU", row["GPU"] },
                        { "@frequencyGPU", row["frequency_GPU"] },
                        { "@CPU", row["CPU"] },
                        { "@frequencyCPU", row["frequency_CPU"] },
                        { "@quarantee", row["quarantee"] },
                        { "@cost", row["cost"] }
                    };
                }
                try
                {
                    DataBaseManager.ExecuteNonQuery(sqlConnection, insertQuery, parameters);
                    MessageBox.Show("Данные успешно добавлены!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка добавления данных: " + ex.Message);
                }
            }
        }


        private void RefreshTable()
        {
            dGVComputers.DataSource = null;
            dGVComputers.DataSource = dataTable;
            if (selectedTable.CompareTo("Computer") == 0)
            {
                dGVComputers.Columns[0].HeaderText = "ID компьютера";
                dGVComputers.Columns[1].HeaderText = "Название компьютера";
                dGVComputers.Columns[2].HeaderText = "Дата начала аренды";
                dGVComputers.Columns[3].HeaderText = "Дата конца аренды";
                dGVComputers.Columns[4].HeaderText = "Ремонтопригодность";
                dGVComputers.Columns[5].HeaderText = "Рейтинг";
            }
            else
            {
                dGVComputers.Columns[0].HeaderText = "ID заказа";
                dGVComputers.Columns[1].HeaderText = "ID компьютера";
                dGVComputers.Columns[2].HeaderText = "Видеокарта";
                dGVComputers.Columns[3].HeaderText = "Частота видеокарты";
                dGVComputers.Columns[4].HeaderText = "Процессор";
                dGVComputers.Columns[5].HeaderText = "Частота процессора";
                dGVComputers.Columns[6].HeaderText = "Гарантия";
                dGVComputers.Columns[7].HeaderText = "Стоимость";
            }
        }


    }
}