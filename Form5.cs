using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace WinFormsApp11
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void PlaceOrder(int productId, int quantity)
        {
            using (var con = Db.GetConnection())
            using (var tx = con.BeginTransaction())
            {
                // 1) Get product price
                double unitPrice;
                using (var cmdPrice = new SQLiteCommand(
                    "SELECT Price FROM PRODUCTS WHERE ProductID = @pid", con, tx))
                {
                    cmdPrice.Parameters.AddWithValue("@pid", productId);
                    object result = cmdPrice.ExecuteScalar();
                    if (result == null)
                    {
                        tx.Rollback();
                        MessageBox.Show("Product not found.");
                        return;
                    }
                    unitPrice = Convert.ToDouble(result);
                }

                double total = unitPrice * quantity;

                // 2) Insert into ORDERS
                long orderId;
                using (var cmdOrder = new SQLiteCommand(
                    @"INSERT INTO ORDERS (UserID, OrderDate, TotalAmount)
              VALUES (@uid, @date, @total);
              SELECT last_insert_rowid();", con, tx))
                {
                    cmdOrder.Parameters.AddWithValue("@uid", Session.UserId);
                    cmdOrder.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmdOrder.Parameters.AddWithValue("@total", total);

                    orderId = (long)cmdOrder.ExecuteScalar();
                }

                // 3) Insert into ORDERDETAILS
                using (var cmdDetail = new SQLiteCommand(
                    @"INSERT INTO ORDERDETAILS (OrderID, ProductID, Quantity, UnitPrice)
              VALUES (@oid, @pid, @qty, @price)", con, tx))
                {
                    cmdDetail.Parameters.AddWithValue("@oid", orderId);
                    cmdDetail.Parameters.AddWithValue("@pid", productId);
                    cmdDetail.Parameters.AddWithValue("@qty", quantity);
                    cmdDetail.Parameters.AddWithValue("@price", unitPrice);

                    cmdDetail.ExecuteNonQuery();
                }

                tx.Commit();
                MessageBox.Show("Your order has been placed successfully!");
            }
        }


        private void LoadProducts()
        {
            
            flowVegetables.Controls.Clear();
            flowDrinks.Controls.Clear();
            flowMeat.Controls.Clear();
            flowGrains.Controls.Clear();


            using (var con = Db.GetConnection())
            using (var cmd = new SQLiteCommand(
                "SELECT ProductID, ProductName, Price, Category FROM PRODUCTS", con))
            using (var adapter = new SQLiteDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No products available at the moment.");
                    return;
                }

                foreach (DataRow row in dt.Rows)
                {
                    int productId = Convert.ToInt32(row["ProductID"]);
                    string name = row["ProductName"].ToString();
                    double price = Convert.ToDouble(row["Price"]);
                    string category = row["Category"].ToString();

                    AddProductToPanel(productId, name, price, category);
                }
            }
        }


        private void AddProductToPanel(int productId, string name, double price, string category)
        {
            // Container panel for one product
            Panel productPanel = new Panel
            {
                Width = 180,
                Height = 120,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(5)
            };

            Label lblName = new Label
            {
                Text = name,
                Top = 10,
                Left = 10,
                AutoSize = true
            };

            Label lblPrice = new Label
            {
                Text = $"Price: {price}",
                Top = 35,
                Left = 10,
                AutoSize = true
            };

            Button btnBuy = new Button
            {
                Text = "Buy",
                Top = 65,
                Left = 10,
                Width = 60,
                Tag = productId // VERY IMPORTANT
            };
            btnBuy.Click += BuyButton_Click;

            productPanel.Controls.Add(lblName);
            productPanel.Controls.Add(lblPrice);
            productPanel.Controls.Add(btnBuy);

            // Add to correct category panel
            switch (category)
            {
                case "Vegetables":
                    flowVegetables.Controls.Add(productPanel);
                    break;

                case "Drinks":
                    flowDrinks.Controls.Add(productPanel);
                    break;

                case "Meat":
                    flowMeat.Controls.Add(productPanel);
                    break;

                case "Grains":
                    flowGrains.Controls.Add(productPanel);
                    break;
            }
            
        }

        private void BuyButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int productId = Convert.ToInt32(btn.Tag);

            PlaceOrder(productId, 1);
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
