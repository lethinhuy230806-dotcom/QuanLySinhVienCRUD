namespace QuanLySinhVienCRUD
{
    partial class Form1
    {
       
        private System.ComponentModel.IContainer components = null;

       
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblHoTen = new Label();
            lblDiem = new Label();
            txtHoTen = new TextBox();
            txtDiem = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnTaiLai = new Button();
            btnLocDat = new Button();
            dgvSinhVien = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
           
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(184, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(324, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ SINH VIÊN - EF CORE (CRUD ĐẦY ĐỦ)";
          
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(41, 80);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(57, 20);
            lblHoTen.TabIndex = 1;
            lblHoTen.Text = "Họ tên:";
            
            lblDiem.AutoSize = true;
            lblDiem.Location = new Point(448, 84);
            lblDiem.Name = "lblDiem";
            lblDiem.Size = new Size(48, 20);
            lblDiem.TabIndex = 2;
            lblDiem.Text = "Điểm:";
            
            txtHoTen.Location = new Point(124, 77);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(290, 27);
            txtHoTen.TabIndex = 3;
            
           
            txtDiem.Location = new Point(521, 80);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(125, 27);
            txtDiem.TabIndex = 4;
            
            btnThem.Location = new Point(29, 156);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 5;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            
            btnSua.Location = new Point(143, 156);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            
            btnXoa.Location = new Point(260, 156);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
             
            btnTaiLai.Location = new Point(378, 156);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(118, 29);
            btnTaiLai.TabIndex = 8;
            btnTaiLai.Text = "Tải lại danh";
            btnTaiLai.UseVisualStyleBackColor = true;
            btnTaiLai.Click += btnTaiLai_Click;
            
            btnLocDat.Location = new Point(521, 156);
            btnLocDat.Name = "btnLocDat";
            btnLocDat.Size = new Size(169, 29);
            btnLocDat.TabIndex = 9;
            btnLocDat.Text = "Lọc SV đạt (LINQ)";
            btnLocDat.UseVisualStyleBackColor = true;
          
             
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(41, 213);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.Size = new Size(611, 188);
            dgvSinhVien.TabIndex = 10;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
             
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(702, 413);
            Controls.Add(dgvSinhVien);
            Controls.Add(btnLocDat);
            Controls.Add(btnTaiLai);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtDiem);
            Controls.Add(txtHoTen);
            Controls.Add(lblDiem);
            Controls.Add(lblHoTen);
            Controls.Add(lblTitle);
            Name = "Form1";
            Text = "Quản lý Sinh viên - EF Core CRUD";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblHoTen;
        private Label lblDiem;
        private TextBox txtHoTen;
        private TextBox txtDiem;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnTaiLai;
        private Button btnLocDat;
        private DataGridView dgvSinhVien;
    }
}
