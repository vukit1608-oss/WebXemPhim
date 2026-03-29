using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebXemPhim.Models;

namespace WebXemPhim.Controllers
{
    public class PhimController : Controller
    {
        // Khởi tạo kết nối CSDL (Giữ nguyên tên PhimModel như bạn muốn)
        WebXemPhimEntities PhimModel = new WebXemPhimEntities();

        // 1. HÀM CHUYỂN HƯỚNG
        public ActionResult ChiTiet(int id)
        {
            return RedirectToAction("XemPhim", new { id = id });
        }

        // 2. TRANG XEM PHIM (Đã cập nhật logic tự chọn tập)
        public ActionResult XemPhim(int id, int? tap)
        {
            // A. Lấy thông tin phim
            var phim = PhimModel.Phim.Find(id);
            if (phim == null) return HttpNotFound();

            // B. Lấy danh sách tập phim (Sắp xếp tăng dần theo số tập)
            var listTap = PhimModel.TapPhim.Where(t => t.PhimID == id).OrderBy(t => t.SoTap).ToList();
            ViewBag.ListTap = listTap;

            // C. XÁC ĐỊNH TẬP HIỆN TẠI (Logic mới)
            TapPhim tapHienTai = null;

            if (listTap.Count > 0)
            {
                if (tap.HasValue)
                {
                    // Nếu URL có ?tap=2 -> Lấy đúng tập đó
                    tapHienTai = listTap.FirstOrDefault(t => t.SoTap == tap.Value);
                }

                // Nếu không tìm thấy hoặc người dùng chưa chọn tập -> Lấy TẬP 1
                if (tapHienTai == null)
                {
                    tapHienTai = listTap.First();
                }
            }

            ViewBag.TapHienTai = tapHienTai;

            // D. Xử lý logic khi xem phim (Tăng view, Lưu lịch sử)
            if (tapHienTai != null)
            {
                // Tăng lượt xem
                phim.LuotXem = (phim.LuotXem ?? 0) + 1;
                PhimModel.SaveChanges();

                // Lưu lịch sử xem (Nếu đã đăng nhập)
                if (Session["TaiKhoan"] != null)
                {
                    var user = Session["TaiKhoan"] as WebXemPhim.Models.NguoiDung;
                    var lichSu = PhimModel.LichSuXem.FirstOrDefault(ls => ls.UserID == user.ID && ls.PhimID == id);

                    if (lichSu == null)
                    {
                        lichSu = new LichSuXem { UserID = user.ID, PhimID = id, TapPhimID = tapHienTai.ID, ThoiGianXem = DateTime.Now };
                        PhimModel.LichSuXem.Add(lichSu);
                    }
                    else
                    {
                        lichSu.TapPhimID = tapHienTai.ID;
                        lichSu.ThoiGianXem = DateTime.Now;
                    }
                    PhimModel.SaveChanges();
                }
            }

            // E. Lấy dữ liệu phụ (Thể loại, Bình luận)
            ViewBag.TheLoai = phim.TheLoai.ToList();
            ViewBag.BinhLuan = PhimModel.BinhLuan.Where(b => b.PhimID == id).OrderByDescending(b => b.NgayDang).ToList();

            return View(phim);
        }

        // 3. TÌM KIẾM
        public ActionResult TimKiem(string tuKhoa)
        {
            var ketQua = PhimModel.Phim.Where(p => p.TenPhim.Contains(tuKhoa) || p.TenGoc.Contains(tuKhoa)).ToList();
            ViewBag.TuKhoa = tuKhoa;
            return View("TimKiem", ketQua);
        }

        // 4. DANH SÁCH PHIM THEO THỂ LOẠI
        public ActionResult DanhSach(int? idTheLoai)
        {
            if (idTheLoai == null)
            {
                return View(PhimModel.Phim.OrderByDescending(p => p.ID).ToList());
            }
            else
            {
                var phimTheoTheLoai = PhimModel.Phim
                                        .Where(p => p.TheLoai.Any(tl => tl.ID == idTheLoai))
                                        .OrderByDescending(p => p.ID)
                                        .ToList();

                var theLoai = PhimModel.TheLoai.Find(idTheLoai);
                ViewBag.TieuDe = theLoai != null ? theLoai.TenTheLoai : "Danh sách phim";

                return View(phimTheoTheLoai);
            }
        }

        // 5. LỊCH SỬ XEM
        public ActionResult LichSu()
        {
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap", "Auth");

            var user = Session["TaiKhoan"] as WebXemPhim.Models.NguoiDung;
            var ls = PhimModel.LichSuXem
                        .Where(l => l.UserID == user.ID)
                        .OrderByDescending(l => l.ThoiGianXem)
                        .ToList();
            return View(ls);
        }

        // 6. XEM TỦ PHIM YÊU THÍCH
        public ActionResult PhimYeuThich()
        {
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap", "Auth");

            var user = Session["TaiKhoan"] as WebXemPhim.Models.NguoiDung;
            var listPhim = PhimModel.Phim_YeuThich
                             .Where(x => x.UserID == user.ID)
                             .Select(x => x.Phim)
                             .OrderByDescending(p => p.ID)
                             .ToList();

            return View(listPhim);
        }

        // 7. THÊM VÀO YÊU THÍCH (Ajax)
        [HttpPost]
        public ActionResult ThemYeuThich(int idPhim)
        {
            if (Session["TaiKhoan"] == null)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để sử dụng tính năng này!" });
            }

            var user = Session["TaiKhoan"] as WebXemPhim.Models.NguoiDung;
            var checkExist = PhimModel.Phim_YeuThich.FirstOrDefault(x => x.UserID == user.ID && x.PhimID == idPhim);

            if (checkExist != null)
            {
                return Json(new { success = false, message = "Phim này đã có trong tủ phim của bạn rồi!" });
            }

            try
            {
                var newItem = new Phim_YeuThich();
                newItem.UserID = user.ID;
                newItem.PhimID = idPhim;
                newItem.NgayThem = DateTime.Now;

                PhimModel.Phim_YeuThich.Add(newItem);
                PhimModel.SaveChanges();

                return Json(new { success = true, message = "Đã thêm vào danh sách yêu thích!" });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Lỗi hệ thống, không thể lưu lúc này." });
            }
        }

        // 8. XÓA KHỎI YÊU THÍCH (Ajax)
        [HttpPost]
        public ActionResult XoaYeuThich(int idPhim)
        {
            if (Session["TaiKhoan"] == null) return Json(new { success = false });

            var user = Session["TaiKhoan"] as WebXemPhim.Models.NguoiDung;
            var item = PhimModel.Phim_YeuThich.FirstOrDefault(x => x.UserID == user.ID && x.PhimID == idPhim);

            if (item != null)
            {
                PhimModel.Phim_YeuThich.Remove(item);
                PhimModel.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        // 9. BÌNH LUẬN (Form Post)
        [HttpPost]
        public ActionResult GuiBinhLuan(int PhimID, string NoiDung, int DiemVote)
        {
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap", "Auth");

            var user = Session["TaiKhoan"] as WebXemPhim.Models.NguoiDung;
            var bl = new BinhLuan
            {
                PhimID = PhimID,
                UserID = user.ID,
                NoiDung = NoiDung,
                DiemVote = DiemVote,
                NgayDang = DateTime.Now
            };

            PhimModel.BinhLuan.Add(bl);

            // Tính lại điểm đánh giá trung bình
            var phim = PhimModel.Phim.Find(PhimID);
            if (phim != null)
            {
                double diemCu = phim.DiemDanhGia ?? 0;
                // Công thức đơn giản: (Điểm cũ + Điểm mới) / 2
                // Nếu muốn chính xác hơn: Tính trung bình cộng tất cả bình luận
                phim.DiemDanhGia = (diemCu + DiemVote) / 2;
            }

            PhimModel.SaveChanges();

            return RedirectToAction("XemPhim", new { id = PhimID });
        }
    }
}