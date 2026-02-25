using Microsoft.EntityFrameworkCore;
using Quan_Ly_Lich_Lam_Viec.Data;
using System.Data;

namespace Quan_Ly_Lich_Lam_Viec.Forms
{
    public partial class frmLichLamViec : Form
    {
        public frmLichLamViec()
        {
            InitializeComponent();
            lichBindingSource.CurrentChanged += (s, e) => KiemTraVaHienThiThongTin();
            numSoLuongDuKien.ValueChanged += (s, e) => KiemTraVaHienThiThongTin();
            cboDiaDiem.SelectedIndexChanged += (s, e) => KiemTraVaHienThiThongTin();
        }

        Quan_Li_Lich_Lam_DbContext context = new Quan_Li_Lich_Lam_DbContext();
        bool xuLyThem = false;

        private void frmLichLamViec_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false); // Khóa các ô nhập khi mới mở
            LoadData(); // Tải dữ liệu lên
        }

        private void BatTatChucNang(bool bat)
        {
            // Nhóm nút lệnh
            btnLuu.Enabled = bat;
            btnHuyBo.Enabled = bat;
            btnThem.Enabled = !bat;
            btnSua.Enabled = !bat;
            btnXoa.Enabled = !bat;
            btnThemPhanCong.Enabled = !bat && dataGridView.CurrentRow != null;

            // Nhóm nhập liệu
            txtTieuDe.Enabled = bat;
            rtbNoiDung.Enabled = bat;
            dtpBatDau.Enabled = bat;
            dtpKetThuc.Enabled = bat;
            cboLoaiCongViec.Enabled = bat;
            cboDiaDiem.Enabled = bat;
            numSoLuongDuKien.Enabled = bat;
        }

        BindingSource lichBindingSource = new BindingSource();

        private void LoadData()
        {

            // Nó xóa bỏ mọi thay đổi lỗi/rác đang nằm trong bộ nhớ
            context = new Quan_Li_Lich_Lam_DbContext();

            // Tắt tự động sinh cột để không bị lặp cột "kỳ" như lúc nãy
            //dataGridView.AutoGenerateColumns = false;

            // Nạp dữ liệu cũ của bạn (Giữ nguyên logic Include)
            context.Lich_Lam_Viec
                   .Include(l => l.Loai_Cong_Viec)
                   .Include(l => l.Dia_Diem)
                   .Include(l => l.Chi_Tiet_Phan_Cong)
                   .Load();

            // Đổ vào BindingSource (Giữ nguyên)
            lichBindingSource.DataSource = context.Lich_Lam_Viec.Local.ToBindingList();
            dataGridView.DataSource = lichBindingSource;

            if (lichBindingSource.Count > 0)
            {
                lichBindingSource.Position = 0; // Đưa con trỏ BindingSource về vị trí đầu tiên
                                                // Đảm bảo Grid cũng chọn đúng dòng đó trên giao diện
                dataGridView.Rows[0].Selected = true;
            }

            // Nạp dữ liệu cho ComboBox (Giữ nguyên)
            cboLoaiCongViec.DataSource = context.Loai_Cong_Viec.ToList();
            cboDiaDiem.DataSource = context.Dia_Diem.ToList();

            // Load dữ liệu nguồn cho ComboBox
            cboDiaDiem.DataSource = context.Dia_Diem.ToList();
            cboDiaDiem.DisplayMember = "TenDiaDiem";
            cboDiaDiem.ValueMember = "MaDiaDiem";

            cboLoaiCongViec.DataSource = context.Loai_Cong_Viec.ToList();
            cboLoaiCongViec.DisplayMember = "TenLoai";
            cboLoaiCongViec.ValueMember = "MaLoaiCV";


            // 2. Lấy danh sách kèm theo bảng liên quan (Phải có Include thì cột ảo mới chạy được)
            var listLich = context.Lich_Lam_Viec
                                  .Include(l => l.Loai_Cong_Viec)
                                  .Include(l => l.Dia_Diem)
                                  .Include(l => l.Chi_Tiet_Phan_Cong) // Cần để check trạng thái
                                  .OrderByDescending(l => l.ThoiGianBatDau)
                                  .ToList();

            lichBindingSource.DataSource = listLich;
            dataGridView.DataSource = lichBindingSource;

            // 3. Binding lên các ô nhập liệu (Sử dụng lichBindingSource chung)
            txtTieuDe.DataBindings.Clear();
            txtTieuDe.DataBindings.Add("Text", lichBindingSource, "TieuDe", true, DataSourceUpdateMode.OnPropertyChanged);

            numSoLuongDuKien.DataBindings.Clear();
            numSoLuongDuKien.DataBindings.Add("Value", lichBindingSource, "SoLuongDuKien", true, DataSourceUpdateMode.OnPropertyChanged);

            rtbNoiDung.DataBindings.Clear();
            rtbNoiDung.DataBindings.Add("Text", lichBindingSource, "NoiDung", true, DataSourceUpdateMode.OnPropertyChanged);

            dtpBatDau.DataBindings.Clear();
            dtpBatDau.DataBindings.Add("Value", lichBindingSource, "ThoiGianBatDau", true, DataSourceUpdateMode.OnPropertyChanged);

            dtpKetThuc.DataBindings.Clear();
            dtpKetThuc.DataBindings.Add("Value", lichBindingSource, "ThoiGianKetThuc", true, DataSourceUpdateMode.OnPropertyChanged);

            numSoLuongDuKien.DataBindings.Clear();
            numSoLuongDuKien.DataBindings.Add("Value", lichBindingSource, "SoLuongDuKien", true, DataSourceUpdateMode.OnPropertyChanged);

            cboLoaiCongViec.DataBindings.Clear();
            cboLoaiCongViec.DataBindings.Add("SelectedValue", lichBindingSource, "MaLoaiCV", true, DataSourceUpdateMode.OnPropertyChanged);

            cboDiaDiem.DataBindings.Clear();
            cboDiaDiem.DataBindings.Add("SelectedValue", lichBindingSource, "MaDiaDiem", true, DataSourceUpdateMode.OnPropertyChanged);

            // 4. Cấu hình hiển thị Grid
            // Ẩn các cột ID và các List quan hệ
            string[] colToHide = { "MaLich", "MaLoaiCV", "MaDiaDiem", "Loai_Cong_Viec", "Dia_Diem",
                           "Chi_Tiet_Phan_Cong", "Tien_Do_Cong_Viec", /*"NoiDung"*/ };
            foreach (var colName in colToHide)
            {
                if (dataGridView.Columns[colName] != null) dataGridView.Columns[colName].Visible = false;
            }

            // Đặt tên lại cho các cột ảo để người dùng dễ xem
            if (dataGridView.Columns["TenDiaDiemHienThi"] != null)
                dataGridView.Columns["TenDiaDiemHienThi"].HeaderText = "Địa điểm";

            if (dataGridView.Columns["TrangThaiPhanCong"] != null)
                dataGridView.Columns["TrangThaiPhanCong"].HeaderText = "Tình trạng";
        }

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "MaLoaiCV" && e.Value != null)
            {
                // Thay vì hiện số ID, ta hiện tên loại
                var id = (int)e.Value;
                var item = context.Loai_Cong_Viec.Find(id);
                if (item != null) e.Value = item.TenLoai;
            }

            if (dataGridView.Columns[e.ColumnIndex].Name == "MaDiaDiem" && e.Value != null)
            {
                // Thay vì hiện số ID, ta hiện tên loại
                var id = (int)e.Value;
                var item = context.Dia_Diem.Find(id);
                if (item != null) e.Value = item.TenDiaDiem;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            // Xóa trắng để nhập mới
            lichBindingSource.AddNew();

            var lichMoi = (Lich_Lam_Viec)lichBindingSource.Current;

            dtpBatDau.Value = DateTime.Now;
            dtpKetThuc.Value = DateTime.Now.AddHours(1); // Mặc định họp 1 tiếng

            txtTieuDe.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;
            xuLyThem = false;
            BatTatChucNang(true);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra dữ liệu đầu vào (Input Validation)
                if (string.IsNullOrWhiteSpace(txtTieuDe.Text))
                {
                    MessageBox.Show("Tiêu đề lịch không được để trống!");
                    return;
                }

                DateTime batDau = dtpBatDau.Value;
                DateTime ketThuc = dtpKetThuc.Value;

                if (batDau >= ketThuc)
                {
                    MessageBox.Show("Thời gian kết thúc phải lớn hơn thời gian bắt đầu!");
                    return;
                }

                // 2. Kiểm tra trùng lịch (Business Validation)
                int? maDiaDiem = cboDiaDiem.SelectedValue as int?;
                int maLichHienTai = xuLyThem ? 0 : Convert.ToInt32(dataGridView.CurrentRow.Cells["MaLich"].Value);

                if (maDiaDiem != null)
                {
                    // Kiểm tra trùng phòng (Overlap logic)


                    if (!CheckDiaDiemHienTai())
                    {
                        MessageBox.Show("Địa điểm này đã có lịch khác sử dụng trong khoảng thời gian này!");
                        return;
                    }
                }

                if (maDiaDiem != null)
                {
                    var phong = context.Dia_Diem.Find(maDiaDiem);
                    if (phong != null && numSoLuongDuKien.Value > phong.SucChua)
                    {
                        MessageBox.Show($"Số lượng dự kiến vượt quá sức chứa của địa điểm này! (Sức chứa: {phong.SucChua})");
                        return;
                    }
                }

                // 3. Thực hiện lưu
                Lich_Lam_Viec lich;
                if (xuLyThem)
                {
                    lich = new Lich_Lam_Viec();
                    context.Lich_Lam_Viec.Add(lich);
                }
                else
                {
                    lich = context.Lich_Lam_Viec.Find(maLichHienTai);
                    if (lich == null) return;
                }

                // Gán dữ liệu
                lich.TieuDe = txtTieuDe.Text;
                lich.NoiDung = rtbNoiDung.Text;
                lich.ThoiGianBatDau = batDau;
                lich.ThoiGianKetThuc = ketThuc;
                lich.SoLuongDuKien = (int)numSoLuongDuKien.Value;
                lich.MaLoaiCV = (int)cboLoaiCongViec.SelectedValue;
                lich.MaDiaDiem = maDiaDiem;

                context.SaveChanges(); // ID sẽ tự sinh và nạp vào đối tượng 'lich'

                // 4. Hậu xử lý
                var dr = MessageBox.Show("Lưu lịch thành công! Bạn có muốn phân công nhân sự ngay không?",
                                         "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    frmPhanCong f = new frmPhanCong(lich.MaLich); // Lấy trực tiếp từ lich.MaLich
                    f.ShowDialog();
                }

                LoadData();
                BatTatChucNang(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa lịch này?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["MaLich"].Value);
                    Lich_Lam_Viec lich = context.Lich_Lam_Viec.Find(id);
                    if (lich != null)
                    {
                        context.Lich_Lam_Viec.Remove(lich);
                        context.SaveChanges();
                        LoadData();
                        MessageBox.Show("Đã xóa!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa (Có thể do lịch này đã có nhân viên hoặc báo cáo đi kèm).\nLỗi: " + ex.Message);
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            lichBindingSource.CancelEdit();

            BatTatChucNang(false);
            LoadData(); // Reset lại dữ liệu ban đầu
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool CheckDiaDiemHienTai()
        {
            if (cboDiaDiem.SelectedValue == null) return true;

            if (!(cboDiaDiem.SelectedValue is int maDD))
                return true;

            DateTime batDau = dtpBatDau.Value;
            DateTime ketThuc = dtpKetThuc.Value;

            // Giờ kết thúc phải lớn hơn giờ bắt đầu thì check mới có nghĩa
            if (batDau >= ketThuc) return false;

            int? maLichHienTai = null;
            if (!xuLyThem && dataGridView.CurrentRow != null)
            {
                maLichHienTai = Convert.ToInt32(dataGridView.CurrentRow.Cells["MaLich"].Value);
            }

            // Kiểm tra trùng: (S1 < E2) AND (S2 < E1)
            bool biTrung = context.Lich_Lam_Viec.Any(l =>
                l.MaDiaDiem == maDD &&
                (maLichHienTai == null || l.MaLich != maLichHienTai) &&
                batDau < l.ThoiGianKetThuc &&
                ketThuc > l.ThoiGianBatDau);

            return !biTrung;
        }


        private void CapNhatMauDiaDiem()
        {
            if (CheckDiaDiemHienTai())
            {
                cboDiaDiem.ForeColor = Color.Green; // Trống -> Màu xanh
            }
            else
            {
                cboDiaDiem.ForeColor = Color.Red;   // Trùng -> Màu đỏ
            }
        }

        private void cboDiaDiem_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatMauDiaDiem();
        }

        private void dtpBatDau_ValueChanged(object sender, EventArgs e)
        {
            CapNhatMauDiaDiem();
        }

        private void dtpKetThuc_ValueChanged(object sender, EventArgs e)
        {
            CapNhatMauDiaDiem();
        }

        private void KiemTraVaHienThiThongTin()
        {
            if (cboDiaDiem.SelectedValue is int maDD)
            {
                if (lichBindingSource.Current == null) return;
                // 1. Tìm thông tin phòng trong Database
                var phong = context.Dia_Diem.Find(maDD);
                if (phong != null)
                {
                    // Hiển thị thông tin nhanh
                    lblThongTinPhong.Text = $"Sức chứa: {phong.SucChua} | Thiết bị: {phong.ThietBi}";

                }
            }
            // Gọi lại hàm đổi màu Xanh/Đỏ báo trùng lịch đã viết ở bài trước
            CapNhatMauDiaDiem();
        }


        private void dataGridView_SelectionChanged(object sender, EventArgs e)
        {
            btnThemPhanCong.Enabled = dataGridView.CurrentRow != null && btnThem.Enabled == true;
        }


        private void btnThemPhanCong_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                int maLich = Convert.ToInt32(dataGridView.CurrentRow.Cells["MaLich"].Value);
                frmPhanCong f = new frmPhanCong(maLich);
                f.ShowDialog();
                LoadData();
            }
        }

        private void lblThemDiaDiem_Click(object sender, EventArgs e)
        {
            /*frmDiaDiem f = new frmDiaDiem();
            if (f.ShowDialog() == DialogResult.OK)
            {
                // Load lại danh sách địa điểm để cập nhật phòng mới thêm
                cboDiaDiem.DataSource = context.Dia_Diem.ToList();

                // Tự động chọn phòng vừa mới tạo cho tiện
                cboDiaDiem.SelectedValue = f.MaDiaDiemVuaTao;
            }*/
        }


    }
}
