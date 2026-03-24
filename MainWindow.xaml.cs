using NGUYENTHITUYETNHU.DATA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace NGUYENTHITUYETNHU
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Entities db = new Entities();
        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            dgvNV.ItemsSource = db.SINHVIENs.ToList();
            cbKhoa.ItemsSource = db.KHOAs.ToList();
            cbKhoa.DisplayMemberPath = "TenKhoa";
            cbKhoa.SelectedValuePath = "MaKhoa";

        }
        private void DgvNV_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var s = dgvNV.SelectedItem as SINHVIEN;
            if (s == null) return;

            txtMaSV.Text = s.MaSV;
            txtHoTen.Text = s.HoTen;
            //Phần code giơi tính
            if (s.GioiTinh == "Nam")
                radNam.IsChecked = true;
            else if (s.GioiTinh == "Nữ")
                radNu.IsChecked = true;
            else
                radKhac.IsChecked = true;

            dtNH.SelectedDate = s.NgayNhapHoc;
            cbKhoa.SelectedValue = s.MaKhoa;//s.MaKhoa chổ đó cần gắn khóa ngoại

        }
        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            //Khai báo giới tính 
            string GioiTinh = "";

            if (radNam.IsChecked == true)
                GioiTinh = "Nam";
            else if (radNu.IsChecked == true)
                GioiTinh = "Nữ";
            else
                GioiTinh = "Khác";
            var vt = new SINHVIEN()
            {
                MaSV = txtMaSV.Text,
                HoTen = txtHoTen.Text,
                GioiTinh = GioiTinh,
               
                NgayNhapHoc  = dtNH.SelectedDate,
                MaKhoa = cbKhoa.SelectedValue.ToString(),

            };

            db.SINHVIENs.Add(vt);
            db.SaveChanges();
            LoadData();
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            //Khai báo giới tính 
            string GioiTinh = "";

            if (radNam.IsChecked == true)
                GioiTinh = "Nam";
            else if (radNu.IsChecked == true)
                GioiTinh = "Nữ";
            else
                GioiTinh = "Khác";

            {
                var vt = db.SINHVIENs.Find(txtMaSV.Text);

                if (vt == null) return;

                vt.MaSV = txtMaSV.Text;
                vt.HoTen = txtHoTen.Text;
                vt.GioiTinh = GioiTinh;
                
                vt.NgayNhapHoc= dtNH.SelectedDate;
                vt.MaKhoa = cbKhoa.SelectedValue.ToString();

                db.SaveChanges();
                LoadData();
            }
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            var vt = db.SINHVIENs.Find(txtMaSV.Text);

            if (vt == null) return;

            db.SINHVIENs.Remove(vt);
            db.SaveChanges();
            LoadData();
        }
    }
}
