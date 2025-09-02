namespace Konversi_Waktu
{
    public partial class Form1 : Form
    {

        private readonly Dictionary<string, double> waktuDetik = new Dictionary<string, double>
        {
            {"Detik", 1},
            {"Menit", 60},
            {"Jam", 3600},
            {"Hari", 24 * 3600},
            {"Minggu", 7 * 24 * 3600},
            {"Bulan", 30 * 24 * 3600},
            {"Tahun", 365 * 24 * 3600}
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtinput_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbwaktu1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txthasil_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbwaktu2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnkonversi_Click(object sender, EventArgs e)
        {
            // Ambil nilai input dari TextBox
            double nilai = double.Parse(txtinput.Text);
            string dari = cmbwaktu1.SelectedItem.ToString();
            string ke = cmbwaktu2.SelectedItem.ToString();

            // Konversi ke detik, lalu ke satuan tujuan
            double nilaiDetik = nilai * waktuDetik[dari];
            double hasil = nilaiDetik / waktuDetik[ke];

            // Tampilkan hasil di TextBox hasil
            txthasil.Text = hasil.ToString("N2");
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
