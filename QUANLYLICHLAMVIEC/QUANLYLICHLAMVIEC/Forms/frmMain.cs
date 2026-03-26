using DocumentFormat.OpenXml.InkML;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static QUANLYLICHLAMVIEC.Data.QUANLYLICHLAMVIECConnection;

namespace QUANLYLICHLAMVIEC.Forms
{
    public partial class frmMain : Form
    {   // Khai báo DbContext
        private QLLichDbContext context = new QLLichDbContext();
        frmNhanVien nhanVien = null;
        frmCaLam caLam = null;
        frmLichLamViec lichLam = null;
        //frmThongKeBaoCao thongKe = null;
        frmDangNhap dangNhap = null;


        string hoVaTenNhanVien = "";
        public frmMain()
        {
            InitializeComponent();
        }

        private void quảnLýToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void mnuThongKeLuong_Click(object sender, EventArgs e)
        {

        }

        private void lblLienKet_Click(object sender, EventArgs e)
        {
            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = "explorer.exe";
            info.Arguments = "https://fit.agu.edu.vn";
            Process.Start(info);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {

            if (nhanVien == null || nhanVien.IsDisposed)
            {
                nhanVien = new frmNhanVien();
                nhanVien.MdiParent = this;
                nhanVien.Show();
            }
            else
                nhanVien.Activate();
        }

        private void mnuCaLam_Click(object sender, EventArgs e)
        {

            if (caLam == null || caLam.IsDisposed)
            {
                caLam = new frmCaLam();
                caLam.MdiParent = this;
                caLam.Show();
            }
            else
                caLam.Activate();
        }

        private void mnuLichLam_Click(object sender, EventArgs e)
        {

            if (lichLam == null || lichLam.IsDisposed)
            {
                lichLam = new frmLichLamViec();
                lichLam.MdiParent = this;
                lichLam.Show();
            }
            else
                lichLam.Activate();
        }

        private void mnuThongKeLich_Click(object sender, EventArgs e)
        {
            //  if (thongKe == null || thongKe.IsDisposed)
            //   {
            //     thongKe = new frmThongKeBaoCao();
            //    thongKe.MdiParent = this;
            //      thongKe.Show();
            //  }
            //  else
            //   thongKe.Activate();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void lblTrangThai_Click(object sender, EventArgs e)
        {
            lblTrangThai.Text = "Xin chào: " + hoVaTenNhanVien;
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }
        private void DangNhap()
        {
        LamLai:
            if (dangNhap == null || dangNhap.IsDisposed)
                dangNhap = new frmDangNhap();

            if (dangNhap.ShowDialog() == DialogResult.OK)
            {
                string tenDangNhap = dangNhap.txtTenDangNhap.Text;
                string matKhau = dangNhap.txtMatKhau.Text;

                if (tenDangNhap.Trim() == "")
                {
                    MessageBox.Show("Tên đăng nhập không được bỏ trống!");
                    dangNhap.txtTenDangNhap.Focus();
                    goto LamLai;
                }
                else if (matKhau.Trim() == "")
                {
                    MessageBox.Show("Mật khẩu không được bỏ trống!");
                    dangNhap.txtMatKhau.Focus();
                    goto LamLai;
                }
                else
                {
                    var nv = context.NhanViens
                        .Where(x => x.TenDangNhap == tenDangNhap)
                        .SingleOrDefault();

                    if (nv == null)
                    {
                        MessageBox.Show("Sai tên đăng nhập!");
                        goto LamLai;
                    }
                    else
                    {
                        // Nếu bạn có mã hóa BCrypt
                        if (BCrypt.Net.BCrypt.Verify(matKhau, nv.MatKhau))
                        {
                            hoVaTenNhanVien = nv.HoVaTen;

                            if (nv.QuyenHan == true)
                                QuyenQuanLy();
                            else
                                QuyenNhanVien();
                        }
                        else
                        {
                            MessageBox.Show("Sai mật khẩu!");
                            goto LamLai;
                        }
                    }
                }
            }
        }
        public void ChuaDangNhap()
        {
            mnuDangNhap.Enabled = true;

            mnuDangXuat.Enabled = false;

            mnuNhanVien.Enabled = false;
            mnuLichLam.Enabled = false;
            mnuBaoCaoThongKe.Enabled = false;

            lblTrangThai.Text = "Chưa đăng nhập";
        }
        public void QuyenQuanLy()
        {
            mnuDangNhap.Enabled = false;

            mnuDangXuat.Enabled = true;

            mnuNhanVien.Enabled = true;
            mnuLichLam.Enabled = true;
            mnuBaoCaoThongKe.Enabled = true;

            lblTrangThai.Text = "Quản lý: " + hoVaTenNhanVien;
        }
        public void QuyenNhanVien()
        {
            mnuDangNhap.Enabled = false;

            mnuDangXuat.Enabled = true;

            // Nhân viên không được quản lý nhân viên
            mnuNhanVien.Enabled = false;

            mnuLichLam.Enabled = true;
            mnuBaoCaoThongKe.Enabled = true;

            lblTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
                f.Close();

            ChuaDangNhap();
        }
    }
}
