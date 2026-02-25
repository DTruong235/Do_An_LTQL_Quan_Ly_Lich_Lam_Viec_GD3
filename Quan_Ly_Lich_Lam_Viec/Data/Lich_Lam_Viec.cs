using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Quan_Ly_Lich_Lam_Viec.Data
{
    [Table("Lich_Lam_Viec")]
    class Lich_Lam_Viec
    {
        [Key]
        public int MaLich { get; set; }

        [Required]
        [StringLength(200)]
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }

        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public int SoLuongDuKien { get; set; }

        public int MaLoaiCV { get; set; }

        [ForeignKey("MaLoaiCV")]
        public virtual Loai_Cong_Viec Loai_Cong_Viec { get; set; }

        public int? MaDiaDiem { get; set; }

        [ForeignKey("MaDiaDiem")]
        public virtual Dia_Diem Dia_Diem { get; set; }

        [NotMapped]
        public string TenDiaDiemHienThi => Dia_Diem?.TenDiaDiem ?? "Chưa chọn";

        [NotMapped]
        public string TrangThaiPhanCong => (Chi_Tiet_Phan_Cong != null && Chi_Tiet_Phan_Cong.Count > 0)
                                            ? "Đã phân công"
                                            : "Chưa phân công";

        public virtual ObservableCollection<Chi_Tiet_Phan_Cong> Chi_Tiet_Phan_Cong { get; set; }
        public virtual ObservableCollection<Tien_Do_Cong_Viec> Tien_Do_Cong_Viec { get; set; }


    }


}
