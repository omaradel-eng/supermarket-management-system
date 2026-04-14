using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


namespace WinFormsApp11
{
    public partial class FormReports : Form
    {
        public FormReports()
        {
            InitializeComponent();
        }

        private Chart CreateChart()
        {
            Chart chart = new Chart();
            chart.Dock = DockStyle.Fill;

            ChartArea area = new ChartArea("MainArea");
            chart.ChartAreas.Add(area);

            Series series = new Series("Top Products");
            series.ChartType = SeriesChartType.Column;
            series.XValueType = ChartValueType.String;
            series.YValueType = ChartValueType.Int32;

            chart.Series.Add(series);

            return chart;
        }
        private void LoadChartData(Chart chart)
        {
            chart.Series[0].Points.Clear();

            using (var con = Db.GetConnection())
            using (var cmd = new SQLiteCommand(
                @"SELECT P.ProductName, SUM(OD.Quantity) AS TotalSold
          FROM ORDERDETAILS OD
          JOIN PRODUCTS P ON OD.ProductID = P.ProductID
          GROUP BY P.ProductName", con))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string name = reader["ProductName"].ToString();
                    int total = Convert.ToInt32(reader["TotalSold"]);

                    chart.Series[0].Points.AddXY(name, total);
                }
            }
        }
        private DataTable GetTopSellingProducts()
        {
            DataTable dt = new DataTable();

            using (var con = Db.GetConnection())
            using (var cmd = new SQLiteCommand(
                @"SELECT 
              P.ProductName AS Product,
              SUM(OD.Quantity) AS TotalSold
          FROM ORDERDETAILS OD
          JOIN PRODUCTS P ON OD.ProductID = P.ProductID
          GROUP BY P.ProductName
          ORDER BY TotalSold DESC;", con))
            using (var da = new SQLiteDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            return dt;
        }
        private void ShowTopSellingChart()
        {
            panelChart.Controls.Clear();

            Chart chart = new Chart();
            chart.Dock = DockStyle.Fill;

            ChartArea area = new ChartArea("MainArea");
            chart.ChartAreas.Add(area);

            Series s = new Series("Top Products");
            s.ChartType = SeriesChartType.Pie;
            s.XValueType = ChartValueType.String;
            s.YValueType = ChartValueType.Int32;

            chart.Series.Add(s);

            DataTable dt = GetTopSellingProducts();

            // Grid (optional)
            if (dgvReport != null)
                dgvReport.DataSource = dt;

            // Chart binding
            chart.DataSource = dt;
            chart.Series[0].XValueMember = "Product";
            chart.Series[0].YValueMembers = "TotalSold";
            chart.DataBind();

            chart.Titles.Clear();
            chart.Titles.Add("Products Sold ");

            panelChart.Controls.Add(chart);
        }
        
        private void ShowCategorySalesChart()
        {
            panelCategoryChart.Controls.Clear();

            Chart chart = new Chart();
            chart.Dock = DockStyle.Fill;

            ChartArea area = new ChartArea("CatArea");
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = true;
            area.AxisY.MajorGrid.Enabled = true;
            chart.ChartAreas.Add(area);

            Series s = new Series("Sold by Category");
            s.ChartType = SeriesChartType.Column;   // bar chart like the image
            s.XValueType = ChartValueType.String;
            s.YValueType = ChartValueType.Int32;
            chart.Series.Add(s);

            chart.Titles.Clear();
            chart.Titles.Add("Top Selling Category");

            using (var con = Db.GetConnection())
            using (var cmd = new SQLiteCommand(
                @"SELECT P.Category AS Category,
                 SUM(OD.Quantity) AS TotalSold
          FROM ORDERDETAILS OD
          JOIN PRODUCTS P ON OD.ProductID = P.ProductID
          GROUP BY P.Category
          ORDER BY TotalSold DESC;", con))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string cat = reader["Category"]?.ToString();
                    if (string.IsNullOrWhiteSpace(cat)) cat = "Unknown";

                    int total = Convert.ToInt32(reader["TotalSold"]);
                    s.Points.AddXY(cat, total);
                }
            }

            panelCategoryChart.Controls.Add(chart);
        }




        private void formproduct_Load(object sender, EventArgs e)
        {
            Chart chart = CreateChart();
            panelChart.Controls.Add(chart);

            LoadChartData(chart);
            ShowTopSellingChart();
            ShowCategorySalesChart();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
