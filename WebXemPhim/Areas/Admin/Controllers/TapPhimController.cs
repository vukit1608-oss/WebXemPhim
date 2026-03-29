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
    public class TapPhimController : BaseController
    {
        private WebXemPhimEntities PhimModel = new WebXemPhimEntities();

        // GET: Admin/TapPhim
        public ActionResult Index()
        {
            var tapPhim = PhimModel.TapPhim.Include(t => t.Phim);
            return View(tapPhim.ToList());
        }

        // GET: Admin/TapPhim/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TapPhim tapPhim = PhimModel.TapPhim.Find(id);
            if (tapPhim == null)
            {
                return HttpNotFound();
            }
            return View(tapPhim);
        }

        // GET: Admin/TapPhim/Create
        public ActionResult Create()
        {
            ViewBag.PhimID = new SelectList(PhimModel.Phim, "ID", "TenPhim");
            return View();
        }

        // POST: Admin/TapPhim/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TapPhim tapPhim, HttpPostedFileBase fileVideo)
        {
            if (ModelState.IsValid)
            {
                if (fileVideo != null && fileVideo.ContentLength > 0)
                {
                    string fileName = System.IO.Path.GetFileName(fileVideo.FileName);
                    string uniqueName = DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + fileName;

                    // [SỬA LẠI ĐƯỜNG DẪN Ở ĐÂY]
                    // Đổi "Videos" thành "Videos1"
                    string path = System.IO.Path.Combine(Server.MapPath("~/Video1/"), uniqueName);

                    fileVideo.SaveAs(path);

                    // Cập nhật đường dẫn lưu vào DB
                    tapPhim.LinkServer1 = "/Video1/" + uniqueName;
                }

                tapPhim.NgayCapNhat = DateTime.Now;
                PhimModel.TapPhim.Add(tapPhim);
                PhimModel.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.PhimID = new SelectList(PhimModel.Phim, "ID", "TenPhim", tapPhim.PhimID);
            return View(tapPhim);
        }

        // GET: Admin/TapPhim/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TapPhim tapPhim = PhimModel.TapPhim.Find(id);
            if (tapPhim == null)
            {
                return HttpNotFound();
            }
            ViewBag.PhimID = new SelectList(PhimModel.Phim, "ID", "TenPhim", tapPhim.PhimID);
            return View(tapPhim);
        }

        // POST: Admin/TapPhim/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TapPhim tapPhim, HttpPostedFileBase fileVideo)
        {
            if (ModelState.IsValid)
            {
                if (fileVideo != null && fileVideo.ContentLength > 0)
                {
                    string fileName = System.IO.Path.GetFileName(fileVideo.FileName);
                    string uniqueName = DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + fileName;

                    // [SỬA LẠI ĐƯỜNG DẪN Ở ĐÂY]
                    string path = System.IO.Path.Combine(Server.MapPath("~/Video1/"), uniqueName);

                    fileVideo.SaveAs(path);

                    // Cập nhật đường dẫn lưu vào DB
                    tapPhim.LinkServer1 = "/Video1/" + uniqueName;
                }

                tapPhim.NgayCapNhat = DateTime.Now;
                PhimModel.Entry(tapPhim).State = EntityState.Modified;
                PhimModel.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.PhimID = new SelectList(PhimModel.Phim, "ID", "TenPhim", tapPhim.PhimID);
            return View(tapPhim);
        }

        // GET: Admin/TapPhim/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TapPhim tapPhim = PhimModel.TapPhim.Find(id);
            if (tapPhim == null)
            {
                return HttpNotFound();
            }
            return View(tapPhim);
        }

        // POST: Admin/TapPhim/Delete/5
        // POST: Admin/TapPhim/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            TapPhim tapPhim = PhimModel.TapPhim.Find(id);

            // --- BƯỚC 1: XÓA DỮ LIỆU LIÊN QUAN TRONG BẢNG LỊCH SỬ XEM ---
            // Tìm xem có ai đã xem tập này chưa
            var lichSuLienQuan = PhimModel.LichSuXem.Where(ls => ls.TapPhimID == id).ToList();

            // Nếu có, xóa hết lịch sử xem của tập này đi
            if (lichSuLienQuan.Count > 0)
            {
                PhimModel.LichSuXem.RemoveRange(lichSuLienQuan);
            }

            // --- BƯỚC 2: XÓA FILE VIDEO VẬT LÝ (NẾU CÓ) ---
            // Đoạn này giúp dọn dẹp ổ cứng, xóa file video trong thư mục Video1
            if (!string.IsNullOrEmpty(tapPhim.LinkServer1) && tapPhim.LinkServer1.StartsWith("/Video1/"))
            {
                string filePath = Server.MapPath("~" + tapPhim.LinkServer1);
                if (System.IO.File.Exists(filePath))
                {
                    try
                    {
                        System.IO.File.Delete(filePath);
                    }
                    catch
                    {
                        // Nếu file đang được dùng thì bỏ qua, không gây lỗi web
                    }
                }
            }

            // --- BƯỚC 3: XÓA TẬP PHIM ---
            PhimModel.TapPhim.Remove(tapPhim);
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
