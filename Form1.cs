using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite; 
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace program
{
    public partial class Form1 : Form
    {
        private string dbFile = "Product.db";
        private string connectionString;

        public Form1()
        {
            InitializeComponent();
            connectionString = $"Data Source={dbFile};Version=3;";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            if (!File.Exists(dbFile))
            {
                SQLiteConnection.CreateFile(dbFile);
            }

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Products (
                                ProductID TEXT PRIMARY KEY,
                                ProductName TEXT,
                                Category TEXT,
                                UnitPrice REAL,
                                Quantity INTEGER,
                                Supplier TEXT,
                                Status TEXT)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void LoadDataToGrid()
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT * FROM Products";
                    using (var da = new SQLiteDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDataToGrid();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Products (ProductID, ProductName, Category, UnitPrice, Quantity, Supplier, Status) VALUES (@id, @name, @cat, @price, @qty, @sup, @stat)";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtProductID.Text);
                        cmd.Parameters.AddWithValue("@name", txtProductName.Text);
                        cmd.Parameters.AddWithValue("@cat", cmbCategory.Text);
                        cmd.Parameters.AddWithValue("@price", decimal.Parse(txtUnitPrice.Text));
                        cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text));
                        cmd.Parameters.AddWithValue("@sup", txtSupplier.Text);
                        cmd.Parameters.AddWithValue("@stat", cmbStatus.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("บันทึกสำเร็จ");
                LoadDataToGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE Products SET ProductName=@name, Category=@cat, UnitPrice=@price, Quantity=@qty, Supplier=@sup, Status=@stat WHERE ProductID=@id";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtProductID.Text);
                        cmd.Parameters.AddWithValue("@name", txtProductName.Text);
                        cmd.Parameters.AddWithValue("@cat", cmbCategory.Text);
                        cmd.Parameters.AddWithValue("@price", decimal.Parse(txtUnitPrice.Text));
                        cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text));
                        cmd.Parameters.AddWithValue("@sup", txtSupplier.Text);
                        cmd.Parameters.AddWithValue("@stat", cmbStatus.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("แก้ไขสำเร็จ");
                LoadDataToGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("ยืนยันลบ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new SQLiteConnection(connectionString))
                    {
                        conn.Open();
                        string sql = "DELETE FROM Products WHERE ProductID=@id";
                        using (var cmd = new SQLiteCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", txtProductID.Text);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("ลบสำเร็จ");
                    LoadDataToGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtProductID.Text = row.Cells["ProductID"].Value.ToString();
                txtProductName.Text = row.Cells["ProductName"].Value.ToString();
                cmbCategory.Text = row.Cells["Category"].Value.ToString();
                txtUnitPrice.Text = row.Cells["UnitPrice"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                txtSupplier.Text = row.Cells["Supplier"].Value.ToString();
                cmbStatus.Text = row.Cells["Status"].Value.ToString();
            }
        }
    }
}