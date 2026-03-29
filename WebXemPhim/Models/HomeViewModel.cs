using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebXemPhim.Models
{
    public class HomeViewModel
    {
        public List<Phim> PhimDeCu { get; set; }
        public List<Phim> PhimMoiCapNhat { get; set; }
        public List<Phim> PhimHay { get; set; }
        public List<Phim> PhimLeHot { get; set; }
        public List<Phim> PhimBoHot { get; set; }


    }
}