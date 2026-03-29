using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebXemPhim.Models;

namespace WebXemPhim.Areas.Admin.Controllers
{
    public class Phim2Controller : BaseController
    {
        private WebXemPhimEntities PhimModel = new WebXemPhimEntities();

        // GET: Admin/Phim2
        public ActionResult Index()
        {
            var phim = PhimModel.Phim.Include(p => p.QuocGia);
            return View(phim.ToList());
        }

        // GET: Admin/Phim2/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Phim phim = PhimModel.Phim.Find(id);
            if (phim == null)
            {
                return HttpNotFound();
            }
            return View(phim);
        }

        // GET: Admin/Phim2/Create
        public ActionResult Create()
        {
            ViewBag.QuocGiaID = new SelectList(PhimModel.QuocGia, "ID", "TenQuocGia"); // Sửa MaQuocGia thành TenQuocGia cho dễ nhìn
            return View();
        }

        // POST: Admin/Phim2/Create
        // [CẬP NHẬT]: Thêm tham số int[] selectedGenres để nhận danh sách thể loại từ Checkbox
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)] // Cho phép nhập HTML trong mô tả nếu cần
        public ActionResult Create(Phim phim, int[] selectedGenres)
        {
            if (ModelState.IsValid)
            {
                // 1. Lưu thông tin phim cơ bản trước
                PhimModel.Phim.Add(phim);
                PhimModel.SaveChanges(); // Lưu để sinh ra ID Phim

                // 2. Lưu danh sách Thể loại vào bảng trung gian (Phim_TheLoai)
                if (selectedGenres != null)
                {
                    foreach (var genreId in selectedGenres)
                    {
                        var genre = PhimModel.TheLoai.Find(genreId);
                        if (genre != null)
                        {
                            phim.TheLoai.Add(genre); // EF tự động thêm vào bảng Phim_TheLoai
                        }
                    }
                    PhimModel.SaveChanges(); // Lưu lần 2 để cập nhật quan hệ
                }

                return RedirectToAction("Index");
            }

            ViewBag.QuocGiaID = new SelectList(PhimModel.QuocGia, "ID", "TenQuocGia", phim.QuocGiaID);
            return View(phim);
        }

        // GET: Admin/Phim2/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            // [QUAN TRỌNG]: Include("TheLoai") để khi load form sửa, nó biết phim này đang thuộc thể loại nào
            Phim phim = PhimModel.Phim.Include("TheLoai").FirstOrDefault(p => p.ID == id);

            if (phim == null)
            {
                return HttpNotFound();
            }
            ViewBag.QuocGiaID = new SelectList(PhimModel.QuocGia, "ID", "TenQuocGia", phim.QuocGiaID);
            return View(phim);
        }

        // POST: Admin/Phim2/Edit/5
        // [CẬP NHẬT]: Xử lý cập nhật Thể loại phức tạp hơn Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Edit(Phim phim, int[] selectedGenres)
        {
            if (ModelState.IsValid)
            {
                // 1. Lấy phim gốc từ CSDL ra (bao gồm cả thể loại cũ)
                var phimInDb = PhimModel.Phim.Include("TheLoai").FirstOrDefault(p => p.ID == phim.ID);

                if (phimInDb != null)
                {
                    // 2. Cập nhật thủ công các thông tin cơ bản
                    phimInDb.TenPhim = phim.TenPhim;
                    phimInDb.TenGoc = phim.TenGoc;
                    phimInDb.MoTa = phim.MoTa;
                    phimInDb.DaoDien = phim.DaoDien;
                    phimInDb.DienVien = phim.DienVien;
                    phimInDb.NamSanXuat = phim.NamSanXuat;
                    phimInDb.ThoiLuong = phim.ThoiLuong;
                    phimInDb.LuotXem = phim.LuotXem;
                    phimInDb.DiemDanhGia = phim.DiemDanhGia;
                    phimInDb.AnhPoster = phim.AnhPoster;
                    phimInDb.AnhSlider = phim.AnhSlider; // Đừng quên cột này
                    phimInDb.TrailerURL = phim.TrailerURL;
                    phimInDb.TrangThai = phim.TrangThai;
                    phimInDb.LaPhimDeCu = phim.LaPhimDeCu;
                    phimInDb.QuocGiaID = phim.QuocGiaID;

                    // 3. Xử lý cập nhật Thể loại (Xóa cũ -> Thêm mới)
                    phimInDb.TheLoai.Clear(); // Xóa hết các liên kết thể loại cũ

                    if (selectedGenres != null)
                    {
                        foreach (var genreId in selectedGenres)
                        {
                            var genre = PhimModel.TheLoai.Find(genreId);
                            if (genre != null)
                            {
                                phimInDb.TheLoai.Add(genre); // Thêm thể loại mới chọn
                            }
                        }
                    }

                    PhimModel.SaveChanges(); // Lưu tất cả thay đổi
                    return RedirectToAction("Index");
                }
            }
            ViewBag.QuocGiaID = new SelectList(PhimModel.QuocGia, "ID", "TenQuocGia", phim.QuocGiaID);
            return View(phim);
        }

        // GET: Admin/Phim2/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Phim phim = PhimModel.Phim.Find(id);
            if (phim == null)
            {
                return HttpNotFound();
            }
            return View(phim);
        }

        // POST: Admin/Phim2/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Phim phim = PhimModel.Phim.Include("TheLoai").FirstOrDefault(p => p.ID == id);

            // Xóa các liên kết thể loại trước khi xóa phim để tránh lỗi khóa ngoại
            phim.TheLoai.Clear();

            PhimModel.Phim.Remove(phim);
            PhimModel.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                PhimModel.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}