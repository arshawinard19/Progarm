namespace program // << ต้องชื่อนี้
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblProductID = new System.Windows.Forms.Label();
            this.txtProductID = new System.Windows.Forms.TextBox();
            this.lblProductName = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.txtUnitPrice = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.txtSupplier = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // Setup Controls
            this.lblTitle.Text = "โปรแกรมบันทึกข้อมูลสินค้า";
            this.lblTitle.Location = new System.Drawing.Point(250, 20);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);

            this.lblProductID.Text = "รหัสสินค้า:";
            this.lblProductID.Location = new System.Drawing.Point(50, 90);
            this.txtProductID.Location = new System.Drawing.Point(150, 87);
            this.txtProductID.Size = new System.Drawing.Size(200, 23);

            this.lblProductName.Text = "ชื่อสินค้า:";
            this.lblProductName.Location = new System.Drawing.Point(50, 130);
            this.txtProductName.Location = new System.Drawing.Point(150, 127);
            this.txtProductName.Size = new System.Drawing.Size(200, 23);

            this.lblCategory.Text = "หมวดหมู่:";
            this.lblCategory.Location = new System.Drawing.Point(50, 170);
            this.cmbCategory.Location = new System.Drawing.Point(150, 167);
            this.cmbCategory.Size = new System.Drawing.Size(200, 23);
            this.cmbCategory.Items.AddRange(new object[] { "เครื่องใช้ไฟฟ้า", "เสื้อผ้า", "อาหาร" });

            this.lblUnitPrice.Text = "ราคา:";
            this.lblUnitPrice.Location = new System.Drawing.Point(400, 90);
            this.txtUnitPrice.Location = new System.Drawing.Point(500, 87);
            this.txtUnitPrice.Size = new System.Drawing.Size(200, 23);

            this.lblQuantity.Text = "จำนวน:";
            this.lblQuantity.Location = new System.Drawing.Point(400, 130);
            this.txtQuantity.Location = new System.Drawing.Point(500, 127);
            this.txtQuantity.Size = new System.Drawing.Size(200, 23);

            this.lblSupplier.Text = "ผู้จัดจำหน่าย:";
            this.lblSupplier.Location = new System.Drawing.Point(400, 170);
            this.txtSupplier.Location = new System.Drawing.Point(500, 167);
            this.txtSupplier.Size = new System.Drawing.Size(200, 23);

            this.lblStatus.Text = "สถานะ:";
            this.lblStatus.Location = new System.Drawing.Point(50, 210);
            this.cmbStatus.Location = new System.Drawing.Point(150, 207);
            this.cmbStatus.Size = new System.Drawing.Size(200, 23);
            this.cmbStatus.Items.AddRange(new object[] { "พร้อมขาย", "หมด" });

            this.btnSave.Text = "บันทึก";
            this.btnSave.Location = new System.Drawing.Point(400, 207);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnUpdate.Text = "แก้ไข";
            this.btnUpdate.Location = new System.Drawing.Point(500, 207);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Text = "ลบ";
            this.btnDelete.Location = new System.Drawing.Point(600, 207);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.dataGridView1.Location = new System.Drawing.Point(50, 260);
            this.dataGridView1.Size = new System.Drawing.Size(700, 280);
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);

            // Add Controls to Form
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblProductID); this.Controls.Add(this.txtProductID);
            this.Controls.Add(this.lblProductName); this.Controls.Add(this.txtProductName);
            this.Controls.Add(this.lblCategory); this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblUnitPrice); this.Controls.Add(this.txtUnitPrice);
            this.Controls.Add(this.lblQuantity); this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.lblSupplier); this.Controls.Add(this.txtSupplier);
            this.Controls.Add(this.lblStatus); this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dataGridView1);

            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Text = "โปรแกรมบันทึกข้อมูลสินค้า";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblProductID;
        private System.Windows.Forms.TextBox txtProductID;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.TextBox txtUnitPrice;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.TextBox txtSupplier;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}