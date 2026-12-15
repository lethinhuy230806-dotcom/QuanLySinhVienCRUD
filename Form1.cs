using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVienCRUD
{
    public partial class Form1 : Form
    {
        private int? _selectedId = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

      
        private void LoadStudents(List<Student>? customList = null)
        {
            using var db = new AppDbContext();
            var data = customList ?? db.Students.AsNoTracking().OrderBy(s => s.Id).ToList();

            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = data;
        }

       
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string hoTen, out double diem))
                return;

            using var db = new AppDbContext();
            var student = new Student
            {
                HoTen = hoTen,
                Diem = diem
            };

            db.Students.Add(student);
            db.SaveChanges();

            ClearInputs();
            LoadStudents();
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

       
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_selectedId == null)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên cần sửa.", "Nhắc nhở", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out string hoTen, out double diem))
                return;

            using var db = new AppDbContext();
            var student = db.Students.Find(_selectedId.Value);
            if (student == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên trong CSDL.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadStudents();
                return;
            }

            student.HoTen = hoTen;
            student.Diem = diem;
            db.SaveChanges();

            ClearInputs();
            LoadStudents();
            MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_selectedId == null)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên cần xóa.", "Nhắc nhở", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sinh viên này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            using var db = new AppDbContext();
            var student = db.Students.Find(_selectedId.Value);
            if (student != null)
            {
                db.Students.Remove(student);
                db.SaveChanges();
            }

            ClearInputs();
            LoadStudents();
            MessageBox.Show("Đã xóa sinh viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        
        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            ClearInputs();
            LoadStudents();
        }

        
        private void btnLocDat_Click(object sender, EventArgs e)
        {
            using var db = new AppDbContext();
            var danhSachDat = db.Students
                .AsNoTracking()
                .Where(s => s.Diem >= 5.0)
                .OrderByDescending(s => s.Diem)
                .ToList();

            LoadStudents(danhSachDat);
        }

        
        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is Student student)
            {
                _selectedId = student.Id;
                txtHoTen.Text = student.HoTen;
                txtDiem.Text = student.Diem.ToString();
            }
        }

        private bool ValidateInput(out string hoTen, out double diem)
        {
            hoTen = txtHoTen.Text.Trim();
            diem = 0;

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Họ tên không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            if (!double.TryParse(txtDiem.Text.Trim(), out diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải là số hợp lệ từ 0 đến 10.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiem.Focus();
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            _selectedId = null;
            txtHoTen.Clear();
            txtDiem.Clear();
            txtHoTen.Focus();
        }
    }
}