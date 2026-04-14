using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace WinFormsApp11
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            _con = Db.GetConnection();
        }

        private string _currentTable = "";
        private SQLiteConnection _con;
        private SQLiteDataAdapter _adapter;
        private DataTable _table;

        private string connectionString = "Data Source=store.db";

        private void LoadData(string sql)
        {
            _adapter = new SQLiteDataAdapter(sql, _con);
            _adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;   //  add this

            SQLiteCommandBuilder builder = new SQLiteCommandBuilder(_adapter);

            _table = new DataTable();
            _adapter.Fill(_table);

            if (_table.Columns.Count > 0)
                _table.PrimaryKey = new DataColumn[] { _table.Columns[0] };  //  keep this

            dataGridView1.DataSource = _table;
        }



        private void MakeIdColumnsReadOnly()
        {
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                if (col.Name.EndsWith("ID"))
                {
                    col.ReadOnly = true;
                }
            }
        }


        private void SaveChanges()
        {
            if (_adapter == null || _table == null) return;

            try
            {
                dataGridView1.EndEdit();
                _adapter.Update(_table);
                MessageBox.Show("Saved successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save error: " + ex.Message);
            }
        }

        //  this is a helper method ,used when we delete a user or product that is Used in another table so we can not delete it 
        private long CountRows(string sql, params (string name, object value)[] parameters)
        {
            using (var con = Db.GetConnection())
            using (var cmd = new SQLiteCommand(sql, con))
            {
                foreach (var p in parameters)
                    cmd.Parameters.AddWithValue(p.name, p.value);

                return (long)cmd.ExecuteScalar();
            }
        }



        private void button4_Click(object sender, EventArgs e)   // USERS
        {
            _currentTable = "ORDERS";
            dataGridView1.ReadOnly = true;
            LoadData("SELECT OrderID, UserID, OrderDate, TotalAmount FROM ORDERS");




        }

        private void button3_Click(object sender, EventArgs e)
        {
            _currentTable = "USERS";
            dataGridView1.ReadOnly = false;
            LoadData("SELECT UserID, FullName, Email, Phone, UserName FROM USERS");

            MakeIdColumnsReadOnly();
            dataGridView1.Columns["UserName"].ReadOnly = true; // to make the userName just read only for admin 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _currentTable = "PRODUCTS";
            dataGridView1.ReadOnly = false;
            LoadData("SELECT ProductID, ProductName, Price, Quantity, Category FROM PRODUCTS");

            MakeIdColumnsReadOnly();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Close();
        }

        private void dgvMain_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Market_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            _currentTable = "ORDERDETAILS";
            dataGridView1.ReadOnly = true;
            LoadData("SELECT DetailID, OrderID, ProductID, Quantity, UnitPrice FROM ORDERDETAILS");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (_table == null)
            {
                MessageBox.Show("Load a table first.");
                return;
            }
            if (_currentTable == "USERS")
            {
                MessageBox.Show("Users must register using the Sign Up form. Admin cannot add users here.");
                return;
            }


            if (_currentTable == "ORDERS" || _currentTable == "ORDERDETAILS")
            {
                MessageBox.Show("Orders tables are read-only.");
                return;
            }

            DataRow newRow = _table.NewRow();

            if (_currentTable == "PRODUCTS")
            {
                // Set required fields to safe defaults (NOT NULL columns)
                newRow["ProductName"] = "New Product";
                newRow["Price"] = 0;
                if (_table.Columns.Contains("Quantity")) newRow["Quantity"] = 0;
                if (_table.Columns.Contains("Category")) newRow["Category"] = "Vegetables";
            }

            _table.Rows.Add(newRow);

            // Move cursor to ProductName so user edits immediately
            if (_currentTable == "PRODUCTS" && dataGridView1.Columns.Contains("ProductName"))
            {
                int rowIndex = dataGridView1.Rows.Count - 1;
                int colIndex = dataGridView1.Columns["ProductName"].Index;
                dataGridView1.CurrentCell = dataGridView1.Rows[rowIndex].Cells[colIndex];
                dataGridView1.BeginEdit(true);
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_currentTable == "ORDERS" || _currentTable == "ORDERDETAILS")
            {
                MessageBox.Show("Orders tables are read-only.");
                return;
            }

            SaveChanges();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_table == null)
            {
                MessageBox.Show("Load a table first.");
                return;
            }

            if (_currentTable == "ORDERS" || _currentTable == "ORDERDETAILS")
            {
                MessageBox.Show("Orders tables are read-only.");
                return;
            }

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a row to delete.");
                return;
            }
            if (_currentTable == "USERS")
            {
                int userId = Convert.ToInt32(
                    dataGridView1.SelectedRows[0].Cells["UserID"].Value);

                DialogResult result = MessageBox.Show(
                    "Deleting this user will also delete all their orders. Continue?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                using (var con = Db.GetConnection())
                using (var tx = con.BeginTransaction())
                {
                    // 1) Delete order details
                    using (var cmd = new SQLiteCommand(
                        @"DELETE FROM ORDERDETAILS 
              WHERE OrderID IN 
              (SELECT OrderID FROM ORDERS WHERE UserID = @uid)", con, tx))
                    {
                        cmd.Parameters.AddWithValue("@uid", userId);
                        cmd.ExecuteNonQuery();
                    }

                    // 2) Delete orders
                    using (var cmd = new SQLiteCommand(
                        "DELETE FROM ORDERS WHERE UserID = @uid", con, tx))
                    {
                        cmd.Parameters.AddWithValue("@uid", userId);
                        cmd.ExecuteNonQuery();
                    }

                    // 3) Delete user
                    using (var cmd = new SQLiteCommand(
                        "DELETE FROM USERS WHERE UserID = @uid", con, tx))
                    {
                        cmd.Parameters.AddWithValue("@uid", userId);
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }

                // Remove from grid view
                dataGridView1.Rows.RemoveAt(
                    dataGridView1.SelectedRows[0].Index);

                MessageBox.Show("User and all related orders deleted successfully.");
                return;
            }

            if (_currentTable == "PRODUCTS")
            {
                int productId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ProductID"].Value);

                long usedCount = CountRows(
                    "SELECT COUNT(*) FROM ORDERDETAILS WHERE ProductID = @id",
                    ("@id", productId)
                );

                if (usedCount > 0)
                {
                    MessageBox.Show("Cannot delete this product because it exists in orders.");
                    return;
                }
            }

            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                if (!row.IsNewRow)
                    dataGridView1.Rows.Remove(row);
            }

            MessageBox.Show("Deleted from the table view. Click Save to commit.");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_currentTable == "ORDERS" || _currentTable == "ORDERDETAILS")
            {
                MessageBox.Show("Orders tables are read-only.");
                return;
            }

            SaveChanges();
        }

        private void button6_Click(object sender, EventArgs e)
        {
           FormReports formReports = new FormReports();
            formReports.Show();
            
        }
    }
}
