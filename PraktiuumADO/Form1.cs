// Project setup and database connectivity
using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PraktiuumADO
{
    public partial class btnHitungDosen : Form
    {
        SqlConnection conn;
        SqlCommand cmd;
        public btnHitungDosen()
        {
            InitializeComponent();
        }
        //datbase
        private void Koneksi()
        {
            
            string connString = @"Data Source=DESKTOP-DT7CEOV\ILYAS;Initial Catalog=DBAkademikADO;Integrated Security=True";
            conn = new SqlConnection(connString);
        }
        // Connection method
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Koneksi();
                conn.Open();
                MessageBox.Show("Koneksi ke database berhasil");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // btnHitungMhs_Click
        private void btnHitungMhs_Click(object sender, EventArgs e)
        {
            try
            {
                Koneksi();
                conn.Open();
                string query = "SELECT COUNT(*) FROM Mahasiswa";
                cmd = new SqlCommand(query, conn);

                int jumlah = (int)cmd.ExecuteScalar(); 
                txtHasil.Text = jumlah.ToString();

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        //btnHitungMK_Click
        private void btnHitungMK_Click(object sender, EventArgs e)
        {
            try
            {
                Koneksi();
                conn.Open();
                string query = "SELECT COUNT(*) FROM MataKuliah";
                cmd = new SqlCommand(query, conn);

                int jumlah = (int)cmd.ExecuteScalar();
                txtHasil.Text = jumlah.ToString();

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        //btnUpdate_Click
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                Koneksi();
                conn.Open();
                // This updates the address for a specific student ID
                string query = "UPDATE Mahasiswa SET Alamat = 'Yogyakarta' WHERE NIM = '23110100001'";
                cmd = new SqlCommand(query, conn);

                int hasil = cmd.ExecuteNonQuery(); // Used for Update/Insert/Delete
                MessageBox.Show("Jumlah baris terpengaruh: " + hasil);

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        //btnHitungDosen_Click
        private void button2_Click(object sender, EventArgs e)
        {

        }
        //btnUpdateSKS_Click
        private void button3_Click(object sender, EventArgs e)
        {
            Koneksi();
            conn.Open();
            string query = "UPDATE MataKuliah SET SKS = 4 WHERE KodeMK = 'IF210101'";
            cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            MessageBox.Show("SKS Updated!");
            conn.Close();
        }
        //adding dosen
        private void Dosen_Click(object sender, EventArgs e)
        {
            Koneksi();
            conn.Open();
            cmd = new SqlCommand("SELECT COUNT(*) FROM Dosen", conn);
            txtHasil.Text = cmd.ExecuteScalar().ToString();
            conn.Close();
        }
        //btnUpdateSKS_Click
        private void btnUpdateSKS_Click(object sender, EventArgs e)
        {
            // Error handling logic
            Koneksi();
            conn.Open();
            string query = "UPDATE MataKuliah SET SKS = 4 WHERE KodeMK = 'IF210101'";
            cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            MessageBox.Show("SKS Updated!");
            conn.Close();
        }
    }
}
// Final code cleanup