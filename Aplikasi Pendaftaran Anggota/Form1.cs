using System.Data.Odbc;

namespace Aplikasi_Pendaftaran_Anggota
{
    public partial class Form1 : Form
    {
        OdbcCommand dml;
        OdbcDataReader dr;
        public Form1()
        {
            InitializeComponent();
        }

        private void bersih();
        {
            txtNoAnggota.Text = "";
            txtNama.Text = "";
            txtTelepon.Text = "";
        }
        private void label1_Click(object sender, EventArgs e)
        {
            ClsKoneksi ambilKoneksi = new ClsKoneksi();
            ambilKoneksi.BukaKoneksi();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(txtNoAnggota.Text == "" || txtNama.Text == "" || txtTelepon.Text == "")
            {
                MessageBox.Show("Data tidak boleh kosong");
            }
        }
    }
}