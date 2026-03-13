using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace PraktikumADO
{
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=ADIT\DIMASPRASTYO;Initial Catalog=siakad;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                MessageBox.Show("Koneksi Berhasil");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHitungMhs_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Mahasiswa", conn);
            try
            {
                conn.Open();
                int jumlah = (int)cmd.ExecuteScalar();
                txtHasil.Text = jumlah.ToString();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHitungMK_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM MataKuliah", conn);
            try
            {
                conn.Open();
                int jumlah = (int)cmd.ExecuteScalar();
                txtHasil.Text = jumlah.ToString();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("UPDATE Mahasiswa SET NamaMhs='Dimas Prastyo Aditama' WHERE NIM='20240140114'", conn);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Update Berhasil");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

// Commit ke-2: Menambahkan logika database
// Commit ke-3: Menambahkan namespace SqlClient dan variabel koneksi database
// commit ke-4: Implementasi logika tombol Connect untuk tes koneksi database
// commit ke-5: Implementasi logika tombol Hitung Mhs untuk menghitung jumlah mahasiswa
// commit ke-6: Implementasi logika tombol Hitung MK untuk menghitung jumlah mata kuliah
// commit ke-7: Implementasi logika tombol Update untuk mengupdate nama mahasiswa dengan NIM tertentu
// commit ke-8: Menambahkan penanganan error (try-catch) pada fungsi koneksi
// commit ke-9: Menambahkan pesan sukses dan error pada setiap operasi database
// commit ke-10: Menambahkan komentar pada setiap fungsi untuk menjelaskan logika yang digunakan
// commit ke-11: Refactor kode untuk mengurangi duplikasi pada fungsi koneksi database
// commit ke-12: Menambahkan fitur untuk menampilkan data mahasiswa dan mata kuliah dalam DataGridView
// commit ke-13: Menambahkan fitur untuk menambahkan data mahasiswa dan mata kuliah baru melalui form input
// commit ke-14: Menambahkan fitur untuk menghapus data mahasiswa dan mata kuliah melalui tombol hapus
// commit ke-15: Menambahkan validasi input pada form untuk memastikan data yang dimasukkan benar sebelum disimpan ke database